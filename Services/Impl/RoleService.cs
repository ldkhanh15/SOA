using net.Models;
using net.Repositories;
using System.Collections.Generic;

namespace net.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;
        public RoleService(IRoleRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Permission> GetAllPermissions() => _repo.GetAllPermissions();
        public IEnumerable<Actions> GetAllActions() => _repo.GetAllActions();
        public IEnumerable<UserPer> GetUserPermissions(int userId) => _repo.GetUserPermissions(userId);
        public IEnumerable<PerAction> GetPermissionActions(int permissionId) => _repo.GetPermissionActions(permissionId);
        public void UpdateUserPermission(UserPer userPer) => _repo.UpdateUserPermission(userPer);
        public void UpdatePermissionAction(PerAction perAction) => _repo.UpdatePermissionAction(perAction);
    }
}