namespace EnterpriseHub.Application.Common
{
    public enum ErrorType
    {
        NotFound,
        Conflict
    }
    public sealed record Error(string Code, string Description, ErrorType Type)
    {
        public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);

        public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
    }
}
