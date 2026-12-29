
namespace HttpResponseHandler.Exceptions;

public class MovedPermanentlyException : RedirectionException
{
    public MovedPermanentlyException(string requestUrl, string redirectUrl)
        : base(301, "Moved Permanently", requestUrl, redirectUrl,
    "Resource has moved to a new location.")
    {
    }
}
