using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("OrderStatusHistory")]
public class OrderStatusHistory
{
    [Key]
    public long HistoryId { get; set; }

    public long OrderId { get; set; }

    public string OldStatus { get; set; }

    public string NewStatus { get; set; }

    public long? ChangedByAdminId { get; set; }

    public DateTime ChangedAt { get; set; }
}