using System.ComponentModel.DataAnnotations;

namespace BookApi.Data.Dtos
{
    public class AuthorityDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Key { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = null!;
    }
}
