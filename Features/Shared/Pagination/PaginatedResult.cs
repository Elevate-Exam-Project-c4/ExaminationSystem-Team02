namespace exam_system.Features.Shared.Pagination;

    public class PaginatedResult<T>
    {
        public IReadOnlyList<T> Items { get; init; } = [];

        public int PageIndex { get; init; }

        public int PageSize { get; init; }

        public int TotalCount { get; init; }

        public int TotalPages =>
            (int)Math.Ceiling(TotalCount / (double)PageSize);

        public bool HasPreviousPage => PageIndex > 1;

        public bool HasNextPage => PageIndex < TotalPages;
    }
}
