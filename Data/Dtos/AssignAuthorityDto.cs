using System.ComponentModel.DataAnnotations;

namespace BookApi.Data.Dtos
{
    public class AssignAuthorityDto
    {
        [Required]
        public Guid RoleId { get; set; }

        [Required]
        public Guid AuthorityId { get; set; }
    }
}
