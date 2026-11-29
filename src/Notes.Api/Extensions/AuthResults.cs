using System.Diagnostics;
using static System.Net.WebRequestMethods;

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
                    ["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier,
                    ["errorCode"] = errorCode
                });
        }
    }
}
