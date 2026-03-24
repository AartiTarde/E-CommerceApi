public class CreateOrderDto
{
    public long? UserId { get; set; }
    public long? ProductId { get; set; }
    public decimal TotalAmount { get; set; }

    public string PaymentStatus { get; set; }

    public string ShippingStatus { get; set; }
}