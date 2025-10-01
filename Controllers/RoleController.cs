using Microsoft.AspNetCore.Mvc;
using net.Services;
using net.Models;

namespace net.Controllers
{
    public class RoleController : Controller
    {
        private readonly IRoleService _service;
        public RoleController(IRoleService service)
        {
            _service = service;
        }

        // Trang roleModel cho admin chỉnh sửa
        [HttpGet]
        public IActionResult RoleModelAdmin()
        {
            var permissions = _service.GetAllPermissions();
            var actions = _service.GetAllActions();
            // Truyền dữ liệu sang View
            ViewBag.Permissions = permissions;
            ViewBag.Actions = actions;
            return View();
        }

        // Trang roleModel cho user chỉ xem
        [HttpGet]
        public IActionResult RoleModelUser(int userId)
        {
            var userPermissions = _service.GetUserPermissions(userId);
            ViewBag.UserPermissions = userPermissions;
            return View();
        }

        // Xử lý cập nhật quyền (admin)
        [HttpPost]
        public IActionResult UpdateUserPermission(UserPer userPer)
        {
            _service.UpdateUserPermission(userPer);
            return RedirectToAction("AdminRole");
        }
    }
}