using EcommerceAdmin.Models;

namespace EcommerceAdminAPI.Models
{
    public class AdminUserRole
    {
        public long AdminId { get; set; }
        public AdminUser AdminUser { get; set; }

        public long RoleId { get; set; }
        public Role Role { get; set; }
    }
}