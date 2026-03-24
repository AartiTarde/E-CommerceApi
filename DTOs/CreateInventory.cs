namespace E_CommerceApi.DTOs
{
    public class CreateInventory
    {
        public long VariantId { get; set; }
        public long WarehouseId { get; set; }
        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }
    }
}
