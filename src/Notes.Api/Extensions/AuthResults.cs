using System.Diagnostics;

namespace Notes.Api.Extensions
{
    public static class AuthResults
    {
        public static IResult Problem(
            HttpContext context,
            int status,
            string title,
            string detail,
            string errorCode)
        {
            return Results.Problem(
                detail: detail,
                statusCode: status,
                title: title,
                extensions: new Dictionary<string, object?>()
                {
                    ["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier,
                    ["errorCode"] = errorCode
                });
        }
    }
}
