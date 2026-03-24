using System.ComponentModel.DataAnnotations.Schema;

namespace E_CommerceApi.Models
{

    [Table("inventory")]
    public class Inventory
    {
        public long InventoryId { get; set; }
        public int StockQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public long VariantId { get; set; }
        public long WarehouseId { get; set; }
    }
}