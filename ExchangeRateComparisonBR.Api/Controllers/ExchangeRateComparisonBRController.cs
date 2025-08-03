using ExchangeRateComparisonBR.Api.Validations;
using ExchangeRateComparisonBR.Application.DTOs;
using ExchangeRateComparisonBR.Application.Services.Contracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Net;

namespace ExchangeRateComparisonBR.Api.Controllers
{
    [ApiController]
    [Route("api/remittance")]
    public class ExchangeRateComparisonBRController : ControllerBase
    {
        private readonly IExchangeComparisonService _service;
        private readonly ILogger<ExchangeRateComparisonBRController> _logger;
        private readonly IValidator<ExchangeRequestDto> _validator;

        public ExchangeRateComparisonBRController(IExchangeComparisonService service, ILogger<ExchangeRateComparisonBRController> logger,
            IValidator<ExchangeRequestDto> validator)
        {
            _service = service;
            _logger = logger;
            _validator = validator;
        }

        [HttpPost("compare")]
        public async Task<ActionResult> CompareRatesAsync([FromBody] ExchangeRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors(ModelState);

                return BadRequest(new { code = StatusCodes.Status400BadRequest, message = "Request validation failded", modelState = ModelState });
            }

            var validatedModel = _validator.Validate(request);
            if (!validatedModel.IsValid)
            {
                _logger.LogError("{@DateTimeNow} Location: {@Location}, Validator: {@validator} Errors: {@message}, " +
                        "Http Status Code: {@StatusCode}",
                            DateTime.Now.ToString(),
                            nameof(Controller),
                            nameof(ExchangeRequestDtoValidator),
                            validatedModel.Errors,
                            HttpStatusCode.BadRequest);

                return BadRequest(new
                {
                    code = StatusCodes.Status400BadRequest,
                    message = "Request validation failded",
                    validatedModel = validatedModel.ToDictionary()
                });
            }
            if (request == null)
            {
                return BadRequest("Invalid request data.");
            }
            var result = await _service.CompareRatesAsync(request);
            
            return result is not null ? Ok(result) : Problem("No valid exchange rates retrieved.");
        }

        /**
       * Registra los errores de validación del modelo en el log.
       *
       * @param modelState Diccionario de estado del modelo.
       * @param sessionId ID de sesión de la transacción.
       */
        private void LogModelStateErrors(ModelStateDictionary modelState)
        {
            // Itera sobre los errores y los registra
            foreach (var state in ModelState)
            {
                if (state.Value.Errors.Count > 0)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        _logger.LogError("{@DateTimeNow} Validation error in {Field}: {ErrorMessage}, " +
                            "Http Status Code: {@StatusCode}",
                               DateTime.Now.ToString(),
                               state.Key,
                               error.ErrorMessage,
                               HttpStatusCode.BadRequest);
                    }
                }
            }
        }
    }
}
