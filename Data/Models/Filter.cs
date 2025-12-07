namespace BookApi.Data.Models
{
    public class Filter
    {
        public DateOnly? DateStart { get; set; }
        public DateOnly? DateEnd { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 200;
        public string Search { get; set; } = "";
        public string OrderBy { get; set; } = "id";
        public string OrderDirection { get; set; } = "desc";
        public int MaxVisiblePages { get; set; } = 5;

    }
}
