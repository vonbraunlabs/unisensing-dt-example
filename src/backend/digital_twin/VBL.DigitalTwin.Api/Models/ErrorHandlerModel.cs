namespace VBL.DigitalTwin.Api.Models;

public class ApiErrorResponse
{
    public string Type { get; set; } = null!;
    public string Title { get; set; } = null!;
    public int Status { get; set; }
    public string Detail { get; set; } = null!;
}

public class EventApiBadRequestException(string message, string detail, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Detail { get; } = detail;
}