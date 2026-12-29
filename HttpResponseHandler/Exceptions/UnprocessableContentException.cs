namespace HttpResponseHandler.Exceptions;

public class UnprocessableContentException : ClientErrorException
{
    public UnprocessableContentException(string requestUrl)
        : base(422, "Unprocessable Content", requestUrl,
            "The request contains invalid data.")
    {
    }
}