using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Publishers", Schema = "dbo")]
    public class Publisher
    {
        [Key]
        [Column("PublisherId")]
        public int PublisherId { get; set; }

        [Required, MaxLength(200)]
        [Column("Name", TypeName = "nvarchar(200)")]
        public string Name { get; set; } = default!;

        [MaxLength(300)]
        [Column("Website", TypeName = "nvarchar(300)")]
        public string? Website { get; set; }

        [Column("CreatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime CreatedAtUtc { get; set; }

        // nav
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
