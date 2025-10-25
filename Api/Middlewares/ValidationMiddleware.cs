using FluentValidation;
using FluentValidation.Results;
using System.Text.Json;

namespace Api.Middlewares
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        // Campo estático readonly para el mensaje de error
        private static readonly string[] InvalidRequestBodyMessage = new[] { "Invalid request body." };


        public ValidationMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint == null)
            {
                await _next(context);
                return;
            }

            var requestBodyType = endpoint.Metadata
                .OfType<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>()
                .FirstOrDefault()?.Parameters
                .FirstOrDefault()?.ParameterType;

            if (requestBodyType != null)
            {
                var validatorType = typeof(IValidator<>).MakeGenericType(requestBodyType);
                var validator = context.RequestServices.GetService(validatorType) as IValidator;
                if (validator != null)
                {
                    context.Request.EnableBuffering();
                    using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                    var body = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;

                    var model = JsonSerializer.Deserialize(body, requestBodyType, _jsonOptions);

                    if (model == null)
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsJsonAsync(InvalidRequestBodyMessage);
                        return;
                    }

                    ValidationResult validation = await validator.ValidateAsync(new ValidationContext<object>(model));
                    if (!validation.IsValid)
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsJsonAsync(validation.Errors.Select(e => e.ErrorMessage));
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}
