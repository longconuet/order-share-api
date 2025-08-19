namespace BuildingBlocks.ResultHandling.Common
{
    public class Error
    {
        public ErrorCode Code { get; }
        public string Message { get; }

        public Error(ErrorCode code, string message)
        {
            Code = code;
            Message = message;
        }

        public static Error NotFound(string message) => new(ErrorCode.NotFound, message);
        public static Error Validation(string message) => new(ErrorCode.Validation, message);
        public static Error Unauthorized(string message) => new(ErrorCode.Unauthorized, message);
        public static Error Forbidden(string message) => new(ErrorCode.Forbidden, message);
        public static Error Conflict(string message) => new(ErrorCode.Conflict, message);
        public static Error Internal(string message) => new(ErrorCode.Internal, message);
    }
}
