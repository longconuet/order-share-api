namespace BuildingBlocks.ResultHandling.Common
{
    public enum ErrorCode
    {
        None = 0,
        NotFound = 1,
        Validation = 2,
        Unauthorized = 3,
        Forbidden = 4,
        Conflict = 5,
        Internal = 99
    }
}
