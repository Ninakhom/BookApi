using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Stocks", Schema = "dbo")]
    public class Stock
    {
        [Key]
        [Column("BookId")]
        public int BookId { get; set; }

        [Column("Quantity")]
        public int Quantity { get; set; }

        [Column("ReorderLevel")]
        public int ReorderLevel { get; set; }

        [Column("UpdatedAtUtc", TypeName = "datetime2(0)")]
        public DateTime UpdatedAtUtc { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = default!;
    }
}
