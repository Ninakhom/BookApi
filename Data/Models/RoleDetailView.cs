namespace BookApi.Data.Models
{

    public class RoleDetailView
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public List<AuthorityView> Authorities { get; set; } = [];
    }
}
