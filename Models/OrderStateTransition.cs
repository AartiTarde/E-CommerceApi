using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models
{
    public class OrderStateTransition
    {
        [Key]
        public long TransitionId { get; set; }

        public string FromStatus { get; set; }

        public string ToStatus { get; set; }

        public string Description { get; set; }
    }
}