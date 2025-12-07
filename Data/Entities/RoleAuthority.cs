namespace BookApi.Data.Entities
{
    public class RoleAuthority
    {
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public Guid AuthorityId { get; set; }
        public Authority Authority { get; set; } = null!;
    }
}
