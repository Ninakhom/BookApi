namespace BookApi.Data.Models
{
    public class AuthorityView
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}