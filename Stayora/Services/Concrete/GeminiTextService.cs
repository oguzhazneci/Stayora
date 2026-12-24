using System.Diagnostics;
using System.Text.Json;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.Options;
using Stayora.Dtos;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public sealed class GeminiTextService : IAiTextService, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly GeminiSettings _settings;
    private readonly ILogger<GeminiTextService> _logger;
    private readonly Client? _client;
    private readonly Lock _gate = new();

    private int _succeeded;
    private int _failed;
    private DateTimeOffset? _lastSuccess;
    private DateTimeOffset? _lastFailureAt;
    private DateTimeOffset? _pausedUntil;
    private AiFailure? _lastFailure;

    public GeminiTextService(IOptions<GeminiSettings> options, ILogger<GeminiTextService> logger)
    {
        _settings = options.Value;
        _logger = logger;
        if (_settings.IsConfigured) _client = new Client(apiKey: _settings.ApiKey);
        else _logger.LogInformation("Gemini is not configured; AI features are disabled.");
    }

    public bool IsAvailable => _client is not null;

    public AiHealth Health
    {
        get
        {
            lock (_gate) return new AiHealth(_succeeded, _failed, _lastSuccess, _lastFailure, _lastFailureAt, _pausedUntil > DateTimeOffset.UtcNow ? _pausedUntil : null);
        }
    }

    public async Task<AiResult<T>> GenerateJsonAsync<T>(string instruction, string prompt, object schema, TimeSpan? timeout = null, CancellationToken cancellationToken = default) where T : class
    {
        if (_client is null) return AiResult<T>.Fail(AiFailure.NotConfigured);
        if (Health.PausedUntil is { } pausedUntil)
        {
            _logger.LogInformation("Gemini call skipped: paused until {PausedUntil:u}.", pausedUntil);
            return AiResult<T>.Fail(AiFailure.Paused);
        }

        var config = new GenerateContentConfig
        {
            SystemInstruction = new Content { Parts = [new Part { Text = instruction }] },
            ResponseMimeType = "application/json",
            ResponseSchema = Schema.FromJson(JsonSerializer.Serialize(schema)) ?? throw new ArgumentException("The response schema is not valid.", nameof(schema))
        };

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(timeout ?? TimeSpan.FromSeconds(_settings.TimeoutSeconds));
        var started = Stopwatch.GetTimestamp();

        try
        {
            var response = await _client.Models.GenerateContentAsync(_settings.Model, prompt, config, deadline.Token);
            var value = string.IsNullOrWhiteSpace(response.Text) ? null : JsonSerializer.Deserialize<T>(response.Text, JsonOptions);
            if (value is null) return Failed<T>(AiFailure.InvalidResponse, started);

            lock (_gate)
            {
                _succeeded++;
                _lastSuccess = DateTimeOffset.UtcNow;
                _pausedUntil = null;
            }
            _logger.LogInformation("Gemini call to {Model} succeeded in {Elapsed} ms.", _settings.Model, ElapsedMs(started));
            return AiResult<T>.Ok(value);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failed<T>(AiFailure.Timeout, started);
        }
        catch (ApiException e) when (e.StatusCode == StatusCodes.Status429TooManyRequests)
        {
            return Failed<T>(AiFailure.RateLimited, started, e.StatusCode, e.Status);
        }
        catch (ApiException e)
        {
            return Failed<T>(AiFailure.Unavailable, started, e.StatusCode, e.Status);
        }
        catch (HttpRequestException)
        {
            return Failed<T>(AiFailure.Unavailable, started);
        }
        catch (JsonException)
        {
            return Failed<T>(AiFailure.InvalidResponse, started);
        }
    }

    public void Resume()
    {
        lock (_gate) _pausedUntil = null;
    }

    public void Dispose() => _client?.Dispose();

    // Only the failure kind, status and duration are logged: prompts and answers can contain user text.
    private AiResult<T> Failed<T>(AiFailure failure, long started, int? statusCode = null, string? status = null) where T : class
    {
        // Timeouts, quota errors and outages tend to repeat; a short pause answers the next visitors at once instead of making each one wait.
        var pause = _settings.PauseSeconds > 0 && failure is AiFailure.Timeout or AiFailure.RateLimited or AiFailure.Unavailable;
        lock (_gate)
        {
            _failed++;
            _lastFailure = failure;
            _lastFailureAt = DateTimeOffset.UtcNow;
            if (pause) _pausedUntil = _lastFailureAt.Value.AddSeconds(_settings.PauseSeconds);
        }

        _logger.LogWarning("Gemini call to {Model} failed: {Failure} (status {StatusCode} {Status}) after {Elapsed} ms.", _settings.Model, failure, statusCode, status, ElapsedMs(started));
        return AiResult<T>.Fail(failure);
    }

    private static long ElapsedMs(long started) => (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
}
