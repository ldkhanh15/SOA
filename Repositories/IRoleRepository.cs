using net.Models;
using System.Collections.Generic;

namespace net.Repositories
{
    public interface IRoleRepository
    {
        IEnumerable<Permission> GetAllPermissions();
        IEnumerable<Actions> GetAllActions();
        IEnumerable<UserPer> GetUserPermissions(int userId);
        IEnumerable<PerAction> GetPermissionActions(int permissionId);
        void UpdateUserPermission(UserPer userPer);
        void UpdatePermissionAction(PerAction perAction);
    }
}