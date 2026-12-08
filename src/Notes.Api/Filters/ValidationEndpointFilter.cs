using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Notes.Api.Contracts.Errors;
using Notes.Api.Extensions;

namespace Notes.Api.Filters
{
    public class ValidationEndpointFilter<T> : IEndpointFilter where T : class
    {
        public async ValueTask<object?> InvokeAsync(
            EndpointFilterInvocationContext context,
            EndpointFilterDelegate next)
        {
            var message = context.HttpContext.GetEndpoint()?.Metadata
                .GetMetadata<ValidationMessageAttribute>()?.Message
                ?? "не удалось обработать запрос";

            var model = context.Arguments.OfType<T>().FirstOrDefault();

            if (model == null)
            {
                return ErrorResults.Validation(
                    message,
                    new[]
                    {
                        new ValidationErrorDetail("body", "Тело запроса обязательно")
                    });
            }

            var validationContext = new ValidationContext(model);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(
                model,
                validationContext,
                results,
                validateAllProperties: true))
            {
                var details = results
                    .SelectMany(
                        r => r.MemberNames.DefaultIfEmpty(string.Empty),
                        (r, member) => new ValidationErrorDetail(
                            !string.IsNullOrEmpty(member)
                                ? JsonNamingPolicy.CamelCase.ConvertName(member)
                                : "Поле отсутствует",
                            r.ErrorMessage ?? "Некорректное значение"))
                    .ToArray();

                return ErrorResults.Validation(message, details);
            }

            return await next(context);
        }
    }
}
