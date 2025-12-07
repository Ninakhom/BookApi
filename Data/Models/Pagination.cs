using Microsoft.EntityFrameworkCore;

namespace BookApi.Data.Models
{
    public class Pagination<T>(List<T> items, int page, int pageSize, int totalCount, int count)
    {
        public int Page { get; } = page;
        public int PageSize { get; } = pageSize;
        public int TotalCount { get; } = totalCount;
        public int Count { get; } = count;
        public int TotalPage => (int)Math.Ceiling((double)TotalCount / (double)PageSize);
        public bool HasNextPage => Page * PageSize < TotalCount;
        public bool HasPreviousPage => Page > 1;
        public List<T> Items { get; private set; } = items;
        public int MaxVisiblePages { get; set; } = 5;

        public List<int> Pages => GeneratePageNumbers();
        public static async Task<Pagination<T>> CreateAsync(IQueryable<T> query, int page, int pageSize)
        {
            if (pageSize == 0) pageSize = 20;
            if (page == 0) page = 1;

            var totalCount = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var count = items.Count;
            return new Pagination<T>(items, page, pageSize, totalCount, count);
        }

        private List<int> GeneratePageNumbers()
        {
            var pages = new List<int>();
            if (TotalPage == 0)
            {
                return pages;
            }
            if (MaxVisiblePages % 2 == 0) MaxVisiblePages += 1;

            int halfRange = MaxVisiblePages / 2;
            int startPage = Math.Max(1, Page - halfRange);
            int endPage = Math.Min(TotalPage, Page + halfRange);

            // Adjust if the range is less than MaxVisiblePages
            if (endPage - startPage + 1 < MaxVisiblePages)
            {
                if (startPage == 1)
                {
                    endPage = Math.Min(TotalPage, startPage + MaxVisiblePages - 1);
                }
                else if (endPage == TotalPage)
                {
                    startPage = Math.Max(1, endPage - MaxVisiblePages + 1);
                }
            }

            for (int i = startPage; i <= endPage; i++) pages.Add(i);

            return pages;
        }
    }

}
