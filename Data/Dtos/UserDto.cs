using System.ComponentModel.DataAnnotations;

namespace BookApi.Data.Dtos
{
    public class UserDto
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = null!;
        public Guid? RoleId { get; set; }
    }
}
