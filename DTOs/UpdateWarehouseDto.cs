using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs
{
    public class UpdateWarehouseDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(250)]
        public string Location { get; set; }

        public bool IsActive { get; set; }
    }
}