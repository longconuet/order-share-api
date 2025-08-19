namespace BuildingBlocks.Pagination
{
    public record PagedRequest(int PageNumber = 1, int PageSize = 10);
}
