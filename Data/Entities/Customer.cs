using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Customers", Schema = "dbo")]
    public class Customer
    {
        [Key]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required, MaxLength(200)]
        [Column("FullName", TypeName = "nvarchar(200)")]
        public string FullName { get; set; } = default!;

        [Required, MaxLength(256)]
        [Column("Email", TypeName = "nvarchar(256)")]
        public string Email { get; set; } = default!;

        [MaxLength(50)]
        [Column("Phone", TypeName = "nvarchar(50)")]
        public string? Phone { get; set; }

        [Column("CreatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime CreatedAtUtc { get; set; }

        // nav
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Review> Reviews { get; set; } = new List<Review>();
    }
}
