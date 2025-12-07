using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("BookAuthors", Schema = "dbo")]
    public class BookAuthor
    {
        [Column("BookId")]
        public int BookId { get; set; }

        [Column("AuthorId")]
        public int AuthorId { get; set; }

        [Column("AuthorOrder")]
        public byte? AuthorOrder { get; set; }

        // nav
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = default!;

        [ForeignKey(nameof(AuthorId))]
        public Author Author { get; set; } = default!;

    }
}
