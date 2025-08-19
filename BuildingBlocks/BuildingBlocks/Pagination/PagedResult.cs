namespace BuildingBlocks.Pagination
{
    public class PagedResult<TEntity>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public long TotalCount { get; set; }
        public IEnumerable<TEntity> Data { get; set; } = [];
    }
}
