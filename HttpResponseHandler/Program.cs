using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;
using HttpResponseHandler.Services;

namespace HttpResponseHandler;

internal class Program
{
    static HttpResponseService service = new();

    static void Main()
    {
        while (true)
        {
            DisplayMenu();

            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    RunCategory("SUCCESSFUL RESPONSES",
                        new[] { 200, 201, 202, 204 });
                    break;

                case 2:
                    RunCategory("REDIRECTION RESPONSES",
                        new[] { 301, 302, 303, 304, 307, 308 });
                    break;

                case 3:
                    RunCategory("CLIENT-SIDE ERRORS",
                        new[] { 400, 401, 403, 404, 405, 408, 409, 422, 429 });
                    break;

                case 4:
                    RunCategory("SERVER-SIDE ERRORS",
                        new[] { 500, 501, 502, 503, 504 });
                    break;

                case 5:
                    Console.Write("Enter custom HTTP status code: ");

                    if (int.TryParse(Console.ReadLine(), out int code))
                        ExecuteRequest(code);
                    else
                        Console.WriteLine("Invalid status code.");
                    break;

                case 6:
                    service.DisplayRequestHistory();
                    break;

                case 7:
                    service.DisplayResponseStatistics();
                    break;

                case 8:
                    Console.WriteLine("Thank you for using HTTP Response Handler.");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("     HTTP RESPONSE HANDLING SYSTEM");
        Console.WriteLine("========================================");

        Console.WriteLine("1. Simulate Successful Response");
        Console.WriteLine("2. Simulate Redirection Response");
        Console.WriteLine("3. Simulate Client-Side Error");
        Console.WriteLine("4. Simulate Server-Side Error");
        Console.WriteLine("5. Enter Custom HTTP Status Code");
        Console.WriteLine("6. Display Request History");
        Console.WriteLine("7. Display Response Statistics");
        Console.WriteLine("8. Exit");

        Console.WriteLine("========================================");
    }

    static void RunCategory(string heading, int[] codes)
    {
        Console.WriteLine($"\n===== {heading} =====");

        foreach (int code in codes)
        {
            Console.WriteLine(
                $"{code} - {HttpResponseService.StatusCodes[code]}");
        }

        Console.Write("Enter status code: ");

        if (int.TryParse(Console.ReadLine(), out int selectedCode))
        {
            if (!codes.Contains(selectedCode))
            {
                Console.WriteLine("Invalid code for this category.");
                return;
            }

            ExecuteRequest(selectedCode);
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }

    static string GetRequestUrl(int code)
    {
        return code switch
        {
            200 or 201 or 202 or 204 or 304 => "/api/profile",
            301 or 307 or 308 => "/api/v1/profile",
            302 => "/api/account",
            303 => "/api/submit",
            400 or 422 => "/api/register",
            401 => "/api/login",
            403 => "/api/admin/dashboard",
            404 => "/api/resources/invalid-id",
            405 => "/api/profile",
            408 => "/api/slow-request",
            409 => "/api/register",
            429 => "/api/search",
            500 => "/api/reports",
            501 => "/api/unsupported-feature",
            502 => "/api/payment",
            503 => "/api/reports",
            504 => "/api/external-service",
            _ => "/api/custom-request"
        };
    }

    static void ExecuteRequest(int statusCode)
    {
        string requestUrl = GetRequestUrl(statusCode);

        try
        {
            ApiResponse? response =
                ProcessWithRethrow(statusCode, requestUrl);

            if (response != null)
                service.DisplayResponse(response, requestUrl);
        }

        // Exception filters
        catch (UnauthorizedException ex) when (ex.StatusCode == 401)
        {
            DisplayException("AUTHENTICATION ERROR", ex);
        }

        catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
        {
            DisplayException("RATE LIMIT ERROR", ex);
        }

        catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
        {
            DisplayException("SERVER-SIDE ERROR", ex);
        }

        catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
        {
            DisplayException("GATEWAY TIMEOUT ERROR", ex);
        }

        // Redirection exceptions
        catch (MovedPermanentlyException ex)
        {
            DisplayRedirect(ex);
        }

        catch (FoundRedirectException ex)
        {
            DisplayRedirect(ex);
        }

        catch (SeeOtherException ex)
        {
            DisplayRedirect(ex);
        }

        catch (TemporaryRedirectException ex)
        {
            DisplayRedirect(ex);
        }

        catch (PermanentRedirectException ex)
        {
            DisplayRedirect(ex);
        }

        // Client exceptions
        catch (BadRequestException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (ForbiddenException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (NotFoundException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (MethodNotAllowedException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (RequestTimeoutException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (ConflictException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (UnprocessableContentException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        // Server exceptions
        catch (InternalServerErrorException ex)
        {
            DisplayException("SERVER-SIDE ERROR", ex);
        }

        catch (HttpResponseHandler.Exceptions.NotImplementedException ex)
        {
            DisplayException("SERVER-SIDE ERROR", ex);
        }

        catch (BadGatewayException ex)
        {
            DisplayException("SERVER-SIDE ERROR", ex);
        }

        // Parent exception classes
        catch (RedirectionException ex)
        {
            DisplayRedirect(ex);
        }

        catch (ClientErrorException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }

        catch (ServerErrorException ex)
        {
            DisplayException("SERVER-SIDE ERROR", ex);
        }

        catch (HttpResponseException ex)
        {
            DisplayException("HTTP RESPONSE ERROR", ex);
        }

        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"\nUnsupported status code: {ex.ActualValue}");
            Console.WriteLine(ex.Message);
        }

        catch (Exception ex)
        {
            Console.WriteLine($"\nUnexpected error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nRequest execution completed.");
            Console.WriteLine($"Request execution timestamp: {DateTime.Now}");
            Console.WriteLine($"Total number of processed requests: {service.GetResponseStatistics().TotalRequests}");
        }
    }

    // Demonstrating exception rethrowing
    static ApiResponse? ProcessWithRethrow(
        int statusCode,
        string requestUrl)
    {
        try
        {
            return service.ProcessRequest(statusCode, requestUrl);
        }
        catch (HttpResponseException)
        {
            Console.WriteLine(
                "Rethrowing custom HTTP exception to the main handler...");

            throw;
        }
    }

    static void DisplayException(
        string heading,
        HttpResponseException ex)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine(heading);
        Console.WriteLine("========================================");

        Console.WriteLine($"Request URL : {ex.RequestUrl}");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Exception   : {ex.GetType().Name}");
        Console.WriteLine($"Message     : {ex.Message}");
        Console.WriteLine($"Timestamp   : {ex.Timestamp}");
    }

    static void DisplayRedirect(RedirectionException ex)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("REDIRECTION RESPONSE");
        Console.WriteLine("========================================");

        Console.WriteLine($"Request URL  : {ex.RequestUrl}");
        Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
        Console.WriteLine($"Status Code  : {ex.StatusCode}");
        Console.WriteLine($"Status Name  : {ex.StatusName}");
        Console.WriteLine($"Message      : {ex.Message}");

        if (ex.StatusCode == 307 || ex.StatusCode == 308)
        {
            Console.WriteLine(service.RedirectRequest(
                ex.StatusCode, ex.RequestUrl, ex.RedirectUrl));
        }
    }
}