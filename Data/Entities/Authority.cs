namespace BookApi.Data.Entities
{
    public class Authority
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public string Description { get; set; } = null!;
        public List<RoleAuthority> RoleAuthorities { get; set; } = new();
    }
}
