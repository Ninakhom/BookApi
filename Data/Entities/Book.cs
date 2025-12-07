using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Books", Schema = "dbo")]
    public class Book
    {
        [Key]
        [Column("BookId")]
        public int BookId { get; set; }

        [Required, MaxLength(300)]
        [Column("Title", TypeName = "nvarchar(300)")]
        public string Title { get; set; } = default!

;
        [Required, MaxLength(20)]
        [Column("ISBN", TypeName = "varchar(20)")]
        public string ISBN { get; set; } = default!;

        [Column("PublisherId")]
        public int? PublisherId { get; set; }

        [Column("PublishedDate", TypeName = "date")]
        public DateTime? PublishedDate { get; set; }

        [Precision(12, 2)]
        [Column("Price", TypeName = "decimal(12,2)")]
        public decimal Price { get; set; }

        [Column("Pages")]
        public int? Pages { get; set; }

        [Column("Summary", TypeName = "nvarchar(max)")]
        public string? Summary { get; set; }

        [Column("CreatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime CreatedAtUtc { get; set; }

        // nav
        [ForeignKey(nameof(PublisherId))]
        public Publisher? Publisher { get; set; }

        public Stock? Stock { get; set; }
        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public List<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public List<Review> Reviews { get; set; } = new List<Review>();
    }
}
