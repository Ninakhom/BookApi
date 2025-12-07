using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("BookCategories", Schema = "dbo")]
    public class BookCategory
    {
        [Column("BookId")]
        public int BookId { get; set; }

        [Column("CategoryId")]
        public int CategoryId { get; set; }

        // nav
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = default!;

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = default!;
    }
}
