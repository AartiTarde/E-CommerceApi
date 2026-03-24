namespace EcommerceAdminAPI.Models
{
    public class Permission
    {
        public long PermissionId { get; set; }

        public string PermissionKey { get; set; }

        public string Description { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}