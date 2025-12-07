using System.ComponentModel.DataAnnotations;

namespace BookApi.Data.Dtos
{
    public class RoleDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = null!;
    }
}
