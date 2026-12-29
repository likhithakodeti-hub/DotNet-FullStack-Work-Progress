namespace HttpResponseHandler.Exceptions;

public class TooManyRequestsException : ClientErrorException
{
    public TooManyRequestsException(string requestUrl)
        : base(429, "Too Many Requests", requestUrl,
            "Request limit exceeded. Try again later.")
    {
    }
}