namespace BookApi.Data.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public List<User> Users { get; set; } = [];
        public List<RoleAuthority> RoleAuthorities { get; set; } = new();
    }
}
