using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Reviews", Schema = "dbo")]
    public class Review
    {
        [Key]
        [Column("ReviewId")]
        public int ReviewId { get; set; }

        [Column("BookId")]
        public int BookId { get; set; }

        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Column("Rating")]
        public byte Rating { get; set; }  // 1..5

        [MaxLength(1000)]
        [Column("Comment", TypeName = "nvarchar(1000)")]
        public string? Comment { get; set; }

        [Column("CreatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime CreatedAtUtc { get; set; }

        // nav
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = default!;

        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; } = default!;
    }
}
