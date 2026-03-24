public class UpdateOrderStatusDto
{
    public long OrderId { get; set; }
    public string NewStatus { get; set; }
    public long AdminId { get; set; }
}