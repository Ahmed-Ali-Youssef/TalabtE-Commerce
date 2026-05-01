
namespace Talabat.APIs.Errors;

public class APIResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; }

    private static string GetDefaultMessageForStatusCode(int statusCode)
        => statusCode switch
        {
            400=>"Bad Request",
            401 => "Unauthorized",
            404 => "Not Found",
            _=> string.Empty,
        };

    public APIResponse(int statusCode, string? message)
    {
        StatusCode = statusCode;
        Message = message??GetDefaultMessageForStatusCode(statusCode);
    }

    public APIResponse() {}
}
