namespace HttpResponseHandler.Exceptions;

public class BadGatewayException : ServerErrorException
{
    public BadGatewayException(string requestUrl)
        : base(502, "Bad Gateway", requestUrl,
            "The server received an invalid response from an upstream server.")
    {
    }
}