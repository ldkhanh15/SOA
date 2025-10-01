using net.Models;
using System.Collections.Generic;

namespace net.Services
{
    public interface IRoleService
    {
        IEnumerable<Permission> GetAllPermissions();
        IEnumerable<Actions> GetAllActions();
        IEnumerable<UserPer> GetUserPermissions(int userId);
        IEnumerable<PerAction> GetPermissionActions(int permissionId);
        void UpdateUserPermission(UserPer userPer);
        void UpdatePermissionAction(PerAction perAction);
    }
}