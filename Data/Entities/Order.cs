using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookApi.Data.Entities
{
    [Table("Orders", Schema = "dbo")]
    public class Order
    {
        [Key]
        [Column("OrderId")]
        public int OrderId { get; set; }

        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Column("OrderDateUtc", TypeName = "datetime2(0)")]
        public DateTime OrderDateUtc { get; set; }

        [Required, MaxLength(30)]
        [Column("Status", TypeName = "nvarchar(30)")]
        public string Status { get; set; } = "Pending";

        [Precision(12, 2)]
        [Column("Subtotal", TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }

        [Precision(12, 2)]
        [Column("Discount", TypeName = "decimal(12,2)")]
        public decimal Discount { get; set; }

        [Precision(12, 2)]
        [Column("ShippingFee", TypeName = "decimal(12,2)")]
        public decimal ShippingFee { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("GrandTotal", TypeName = "decimal(38,2)")]
        public decimal GrandTotal { get; private set; } // computed column

        [MaxLength(200)]
        [Column("ShipToName", TypeName = "nvarchar(200)")]
        public string? ShipToName { get; set; }

        [MaxLength(400)]
        [Column("ShipToAddress", TypeName = "nvarchar(400)")]
        public string? ShipToAddress { get; set; }

        [MaxLength(120)]
        [Column("ShipToCity", TypeName = "nvarchar(120)")]
        public string? ShipToCity { get; set; }

        [MaxLength(20)]
        [Column("ShipToZip", TypeName = "nvarchar(20)")]
        public string? ShipToZip { get; set; }

        // nav
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; } = default!;
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
