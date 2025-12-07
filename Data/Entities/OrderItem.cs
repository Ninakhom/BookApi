using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("OrderItems", Schema = "dbo")]
    public class OrderItem
    {
        [Key]
        [Column("OrderItemId")]
        public int OrderItemId { get; set; }

        [Column("OrderId")]
        public int OrderId { get; set; }

        [Column("BookId")]
        public int BookId { get; set; }

        [Column("Quantity")]
        public int Quantity { get; set; }

        [Precision(12, 2)]
        [Column("UnitPrice", TypeName = "decimal(12,2)")]
        public decimal UnitPrice { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("LineTotal", TypeName = "decimal(38,2)")]
        public decimal LineTotal { get; private set; } // computed


        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = default!;

        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = default!;
    }
}
