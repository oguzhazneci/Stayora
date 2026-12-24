namespace Stayora.Models;

public class ErrorViewModel
{
    public int StatusCode { get; set; }
    public string? RequestId { get; set; }

    public bool IsNotFound => StatusCode == 404;
    public bool ShowRequestId => !IsNotFound && !string.IsNullOrEmpty(RequestId);
}
