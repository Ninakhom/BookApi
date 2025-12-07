using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Authors", Schema = "dbo")]
    public class Author
    {
        [Key]
        [Column("AuthorId")]
        public int AuthorId { get; set; }

        [Required, MaxLength(100)]
        [Column("FirstName", TypeName = "nvarchar(100)")]
        public string FirstName { get; set; } = default!;

        [Required, MaxLength(100)]
        [Column("LastName", TypeName = "nvarchar(100)")]
        public string LastName { get; set; } = default!;

        [Column("Bio", TypeName = "nvarchar(max)")]
        public string? Bio { get; set; }

        [Column("CreatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime CreatedAtUtc { get; set; }

        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}
