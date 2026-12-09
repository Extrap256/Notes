namespace Notes.Api.Filters
{
    [AttributeUsage(AttributeTargets.Method)]
    public class ValidationMessageAttribute (string message) : Attribute
    {
        public string Message { get; } = message;
    }
}
