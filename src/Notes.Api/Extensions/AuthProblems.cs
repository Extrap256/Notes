using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Notes.Api.Extensions
{
    public static class AuthProblems
    {
        public static async Task Write(
            HttpContext context,
            int status,
            string title,
            string detail,
            string errorCode)
        {
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
            problem.Extensions["errorCode"] = errorCode;


            var service = context.RequestServices.GetRequiredService<IProblemDetailsService>();

            await service.TryWriteAsync(new ProblemDetailsContext()
            {
                HttpContext = context,
                ProblemDetails = problem
            });
        }
    }
}
