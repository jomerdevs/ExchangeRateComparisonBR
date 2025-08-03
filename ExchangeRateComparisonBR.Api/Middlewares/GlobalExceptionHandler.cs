using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace ExchangeRateComparisonBR.Api.Middlewares
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
        {
            this._next = next;
            this._logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                _logger.LogError("{@DateTimeNow} {@exception} An Exception has been thrown: {@mensaje}, Http Status Code: {@StatusCode}",
                        DateTime.Now.ToString(),
                        exception,
                        exception.Message,
                        HttpStatusCode.InternalServerError);

                if (!context.Response.HasStarted)
                {
                    var problemDetails = new
                    {
                        message = "Information can't be processed. try again"
                    };

                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        code = StatusCodes.Status500InternalServerError,
                        message = problemDetails.message
                    });
                }
                else
                {
                    _logger.LogWarning("The StatusCode could not be set or the JSON response sent because the response was already initiated.");
                }
            }
        }
    }
}
