using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Notes.Api.Filters
{
    public class ValidationEndpointFilter<T> : IEndpointFilter where T : class
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var model = context.Arguments.OfType<T>().FirstOrDefault();

            if (model == null)
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]>
                    {
                        ["body"] = ["Тело запроса обязательно"]
                    },
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ошибка валидации",
                    extensions: new Dictionary<string, object?>
                    {
                        ["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier,
                        ["errorCode"] = "validation_error"
                    });
            }

            var validationContext = new ValidationContext(model);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(model, validationContext, results, validateAllProperties: true))
            {
                var errors = results
                    .SelectMany(
                    r => r.MemberNames.DefaultIfEmpty(string.Empty),
                    (r, member) => new
                    {
                        member,
                        message = r.ErrorMessage ?? "Некорректное значение"
                    })
                    .GroupBy(x => x.member)
                    .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.message).ToArray());

                return Results.ValidationProblem(
                    errors,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ошибка валидации",
                    extensions: new Dictionary<string, object?>()
                    {
                        ["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier,
                        ["errorCode"] = "validation_error"
                    });
            }

            return await next(context);
        }
    }
}
