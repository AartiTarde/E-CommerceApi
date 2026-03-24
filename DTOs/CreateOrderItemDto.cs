namespace E_CommerceApi.DTOs
{
    public class CreateOrderItemDto
    {
        public long OrderId { get; set; }
        public long ProductId { get; set; }
        public long VariantId { get; set; }
        public int Quantity { get; set; }
    }
}
