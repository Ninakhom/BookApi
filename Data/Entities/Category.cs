using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Categories", Schema = "dbo")]
    public class Category
    {
        [Key]
        [Column("CategoryId")]
        public int CategoryId { get; set; }

        [Required, MaxLength(150)]
        [Column("Name", TypeName = "nvarchar(150)")]
        public string Name { get; set; } = default!;

        [MaxLength(500)]
        [Column("Description", TypeName = "nvarchar(500)")]
        public string? Description { get; set; }

        [Column("CreatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime CreatedAtUtc { get; set; }

        // nav
        public List<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}
