using System.ComponentModel.DataAnnotations.Schema;
namespace E_CommerceApi.Models
{
    

    [Table("order_items")]
    public class OrderItem
    {
        public long Id { get; set; }

        public long OrderId { get; set; }
        public long ProductId { get; set; }
        public long VariantId { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }

        [NotMapped]
        public decimal TotalPrice => Quantity * Price;
    }
}
