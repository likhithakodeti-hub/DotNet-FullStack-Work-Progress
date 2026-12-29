using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    private static int totalRequests;
    private static int successfulResponses;
    private static int redirectionResponses;
    private static int clientSideErrors;
    private static int serverSideErrors;

    private readonly List<string> requestHistory = new();

    private ApiResponse? cachedResponse;
    private string currentRequestUrl = "";

    public static readonly Dictionary<int, string> StatusCodes = new()
    {
        { 200, "OK" },
        { 201, "Created" },
        { 202, "Accepted" },
        { 204, "No Content" },

        { 301, "Moved Permanently" },
        { 302, "Found" },
        { 303, "See Other" },
        { 304, "Not Modified" },
        { 307, "Temporary Redirect" },
        { 308, "Permanent Redirect" },

        { 400, "Bad Request" },
        { 401, "Unauthorized" },
        { 403, "Forbidden" },
        { 404, "Not Found" },
        { 405, "Method Not Allowed" },
        { 408, "Request Timeout" },
        { 409, "Conflict" },
        { 422, "Unprocessable Content" },
        { 429, "Too Many Requests" },

        { 500, "Internal Server Error" },
        { 501, "Not Implemented" },
        { 502, "Bad Gateway" },
        { 503, "Service Unavailable" },
        { 504, "Gateway Timeout" }
    };

    // Main request processing method
    public ApiResponse? ProcessRequest(int statusCode, string requestUrl)
    {
        if (!StatusCodes.ContainsKey(statusCode))
            throw new ArgumentOutOfRangeException(
                nameof(statusCode), statusCode, "Unsupported HTTP status code.");

        try
        {
            currentRequestUrl = requestUrl;
            return HandleResponse(statusCode);
        }
        finally
        {
            totalRequests++;

            if (statusCode >= 200 && statusCode <= 299)
                successfulResponses++;
            else if (statusCode >= 300 && statusCode <= 399)
                redirectionResponses++;
            else if (statusCode >= 400 && statusCode <= 499)
                clientSideErrors++;
            else if (statusCode >= 500 && statusCode <= 599)
                serverSideErrors++;

            requestHistory.Add(
                $"{DateTime.Now:G} | {requestUrl} | HTTP {statusCode}");
        }
    }

    // Handle HTTP response using switch
    public ApiResponse? HandleResponse(int statusCode)
    {
        string requestUrl = currentRequestUrl;

        switch (statusCode)
        {
            // Successful responses
            case 200:
                return CreateResponse(200, "OK",
                    "Request processed successfully.",
                    new { Message = "Profile details loaded." });

            case 201:
                return CreateResponse(201, "Created",
                    "Resource created successfully.",
                    new { Id = 101, Name = "Sample Resource" });

            case 202:
                return CreateResponse(202, "Accepted",
                    "Request accepted for processing.",
                    new { State = "Queued" });

            case 204:
                return CreateResponse(204, "No Content",
                    "Request processed successfully. No content returned.",
                    null);

            // Redirection responses
            case 301:
                throw new MovedPermanentlyException(
                    requestUrl, "/api/v2/profile");

            case 302:
                throw new FoundRedirectException(
                    requestUrl, "/login");

            case 303:
                throw new SeeOtherException(
                    requestUrl, "/api/result/101");

            case 304:
                if (cachedResponse == null)
                {
                    cachedResponse = new ApiResponse(
                        200, "OK", "Initial resource cached.",
                        new { Name = "Cached Profile" },
                        DateTime.Now);
                }

                return new ApiResponse(
                    304, "Not Modified",
                    "Resource has not changed. Cached response reused.",
                    cachedResponse.Data,
                    DateTime.Now);

            case 307:
                throw new TemporaryRedirectException(
                    requestUrl, "/api/v2/profile");

            case 308:
                throw new PermanentRedirectException(
                    requestUrl, "/api/v2/profile");

            // Client-side errors
            case 400:
                bool isValidData = false;
                ValidateRequest(isValidData, requestUrl);
                return null;

            case 401:
                bool hasValidToken = false;
                AuthenticateUser(hasValidToken, requestUrl);
                return null;

            case 403:
                bool isAdmin = false;
                AuthorizeUser(isAdmin, requestUrl);
                return null;

            case 404:
                FindResource("abc", requestUrl);
                return null;

            case 405:
                string method = "PATCH";
                if (method != "GET" && method != "POST")
                    throw new MethodNotAllowedException(requestUrl);
                return null;

            case 408:
                int secondsTaken = 35;
                if (secondsTaken > 30)
                    throw new RequestTimeoutException(requestUrl);
                return null;

            case 409:
                bool emailExists = true;
                if (emailExists)
                    throw new ConflictException(requestUrl);
                return null;

            case 422:
                int age = -5;
                if (age < 0)
                    throw new UnprocessableContentException(requestUrl);
                return null;

            case 429:
                int requestCount = 101;
                if (requestCount > 100)
                    throw new TooManyRequestsException(requestUrl);
                return null;

            // Server-side errors
            case 500:
                bool databaseFailed = true;
                if (databaseFailed)
                    throw new InternalServerErrorException(requestUrl);
                return null;

            case 501:
                bool featureSupported = false;
                if (!featureSupported)
                    throw new HttpResponseHandler.Exceptions.NotImplementedException(requestUrl);
                return null;

            case 502:
                bool upstreamResponseValid = false;
                if (!upstreamResponseValid)
                    throw new BadGatewayException(requestUrl);
                return null;

            case 503:
                bool underMaintenance = true;
                if (underMaintenance)
                    throw new ServiceUnavailableException(requestUrl);
                return null;

            case 504:
                bool upstreamTimedOut = true;
                if (upstreamTimedOut)
                    throw new GatewayTimeoutException(requestUrl);
                return null;

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(statusCode),
                    statusCode,
                    "Unsupported HTTP status code.");
        }
    }

    private ApiResponse CreateResponse(
        int code,
        string name,
        string message,
        object? data)
    {
        ApiResponse response = new(
            code, name, message, data, DateTime.Now);

        if (data != null)
            cachedResponse = response;

        return response;
    }

    // Request validation
    public void ValidateRequest(bool isValid, string url)
    {
        if (!isValid)
            throw new BadRequestException(url);
    }

    // Authentication
    public void AuthenticateUser(bool hasValidToken, string url)
    {
        if (!hasValidToken)
            throw new UnauthorizedException(url);
    }

    // Authorization
    public void AuthorizeUser(bool isAdmin, string url)
    {
        if (!isAdmin)
            throw new ForbiddenException(url);
    }

    // Resource search
    public object FindResource(string resourceId, string url)
    {
        if (!int.TryParse(resourceId, out int id) || id <= 0)
            throw new NotFoundException(url);

        return new { Id = id, Name = "Sample Resource" };
    }

    // Redirection simulation
    public string RedirectRequest(
        int statusCode,
        string originalUrl,
        string redirectUrl)
    {
        if (statusCode == 307 || statusCode == 308)
        {
            return $"POST {originalUrl} -> POST {redirectUrl} (method preserved)";
        }

        return $"{originalUrl} -> {redirectUrl}";
    }

    // Display response
    public void DisplayResponse(ApiResponse response, string requestUrl)
    {
        bool isRedirect = response.StatusCode == 304;

        Console.WriteLine("\n========================================");
        Console.WriteLine(isRedirect ? "REDIRECTION RESPONSE" : "HTTP RESPONSE");
        Console.WriteLine("========================================");

        Console.WriteLine($"Request URL : {requestUrl}");
        Console.WriteLine($"Status Code : {response.StatusCode}");
        Console.WriteLine($"Status Name : {response.StatusName}");
        Console.WriteLine($"Category    : {(isRedirect ? "Redirection" : "Success")}");
        Console.WriteLine($"Message     : {response.Message}");
        Console.WriteLine($"Timestamp   : {response.Timestamp}");

        Console.WriteLine("\nResponse Record:");
        Console.WriteLine(response.ToString());
    }

    // Request history
    public void DisplayRequestHistory()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("REQUEST HISTORY");
        Console.WriteLine("========================================");

        if (requestHistory.Count == 0)
        {
            Console.WriteLine("No requests found.");
            return;
        }

        foreach (string request in requestHistory)
            Console.WriteLine(request);
    }

    // Named tuple statistics
    public (
        int TotalRequests,
        int SuccessfulResponses,
        int RedirectionResponses,
        int ClientSideErrors,
        int ServerSideErrors
    ) GetResponseStatistics()
    {
        return (
            totalRequests,
            successfulResponses,
            redirectionResponses,
            clientSideErrors,
            serverSideErrors
        );
    }

    public void DisplayResponseStatistics()
    {
        var stats = GetResponseStatistics();

        Console.WriteLine("\n========================================");
        Console.WriteLine("RESPONSE STATISTICS");
        Console.WriteLine("========================================");

        Console.WriteLine($"Total Requests          : {stats.TotalRequests}");
        Console.WriteLine($"Successful Responses    : {stats.SuccessfulResponses}");
        Console.WriteLine($"Redirection Responses   : {stats.RedirectionResponses}");
        Console.WriteLine($"Client-Side Errors      : {stats.ClientSideErrors}");
        Console.WriteLine($"Server-Side Errors      : {stats.ServerSideErrors}");
    }
}