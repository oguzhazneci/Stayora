namespace Stayora.Dtos;

public enum AiFailure { NotConfigured, Paused, Timeout, RateLimited, Unavailable, InvalidResponse }

public record AiResult<T>(T? Value, AiFailure? Failure) where T : class
{
    public bool Succeeded => Value is not null;

    public static AiResult<T> Ok(T value) => new(value, null);
    public static AiResult<T> Fail(AiFailure failure) => new(null, failure);
}

// Counters kept in memory since the application started; they reset on every restart.
public record AiHealth(int Succeeded, int Failed, DateTimeOffset? LastSuccess, AiFailure? LastFailure, DateTimeOffset? LastFailureAt, DateTimeOffset? PausedUntil);
