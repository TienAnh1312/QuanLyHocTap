using Microsoft.AspNetCore.Mvc;
using QuanLyHocTap.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace QuanLyHocTap.Areas.Admins.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminRolesController : BaseController
    {
        private readonly QuanLyHocTapContext _context;

        public AdminRolesController(QuanLyHocTapContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var roles = _context.AdminRoles
                .Include(r => r.AdminRolePermissions)
                .ThenInclude(rp => rp.Permission)
                .ToList();
            return View(roles);
        }

        public IActionResult Create()
        {
            ViewBag.Permissions = _context.AdminPermissions.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminRole model, List<int> selectedPermissions)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Permissions = _context.AdminPermissions.ToList();
                TempData["ToastrError"] = "Thông tin vai trò không hợp lệ.";
                return View(model);
            }

            _context.Add(model);
            await _context.SaveChangesAsync();

            if (selectedPermissions != null && selectedPermissions.Any())
            {
                foreach (var permissionId in selectedPermissions)
                {
                    var rolePermission = new AdminRolePermission
                    {
                        AdminRoleId = model.AdminRoleId,
                        PermissionId = permissionId
                    };
                    _context.AdminRolePermissions.Add(rolePermission);
                }
                await _context.SaveChangesAsync();
            }

            // Ghi log
            var currentAdminId = HttpContext.Session.GetInt32("AdminId") ?? 0;
            _context.AdminLogs.Add(new AdminLog
            {
                AdminId = currentAdminId,
                Action = "Thêm vai trò",
                Description = $"Thêm vai trò {model.RoleName}",
                CreatedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["ToastrSuccess"] = "Thêm vai trò thành công!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                TempData["ToastrError"] = "Vai trò không tồn tại.";
                return RedirectToAction("Index");
            }

            var role = _context.AdminRoles
                .Include(r => r.AdminRolePermissions)
                .FirstOrDefault(r => r.AdminRoleId == id);

            if (role == null)
            {
                TempData["ToastrError"] = "Vai trò không tồn tại.";
                return RedirectToAction("Index");
            }

            ViewBag.Permissions = _context.AdminPermissions.ToList();
            ViewBag.SelectedPermissions = role.AdminRolePermissions.Select(rp => rp.PermissionId).ToList();
            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminRole model, List<int> selectedPermissions)
        {
            if (id != model.AdminRoleId)
            {
                TempData["ToastrError"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Permissions = _context.AdminPermissions.ToList();
                ViewBag.SelectedPermissions = selectedPermissions ?? new List<int>();
                TempData["ToastrError"] = "Thông tin vai trò không hợp lệ.";
                return View(model);
            }

            try
            {
                var role = _context.AdminRoles
                    .Include(r => r.AdminRolePermissions)
                    .FirstOrDefault(r => r.AdminRoleId == id);

                if (role == null)
                {
                    TempData["ToastrError"] = "Vai trò không tồn tại.";
                    return RedirectToAction("Index");
                }

                role.RoleName = model.RoleName;
                role.Description = model.Description;

                _context.AdminRolePermissions.RemoveRange(role.AdminRolePermissions);

                if (selectedPermissions != null && selectedPermissions.Any())
                {
                    foreach (var permissionId in selectedPermissions)
                    {
                        _context.AdminRolePermissions.Add(new AdminRolePermission
                        {
                            AdminRoleId = role.AdminRoleId,
                            PermissionId = permissionId
                        });
                    }
                }

                await _context.SaveChangesAsync();

                // Ghi log
                var currentAdminId = HttpContext.Session.GetInt32("AdminId") ?? 0;
                _context.AdminLogs.Add(new AdminLog
                {
                    AdminId = currentAdminId,
                    Action = "Sửa vai trò",
                    Description = $"Sửa vai trò {role.RoleName}",
                    CreatedAt = DateTime.Now
                });
                await _context.SaveChangesAsync();

                TempData["ToastrSuccess"] = "Cập nhật vai trò thành công!";
                return RedirectToAction("Index");
            }
            catch
            {
                TempData["ToastrError"] = "Có lỗi xảy ra khi cập nhật vai trò.";
                ViewBag.Permissions = _context.AdminPermissions.ToList();
                ViewBag.SelectedPermissions = selectedPermissions ?? new List<int>();
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var role = _context.AdminRoles
                .Include(r => r.AdminRolePermissions)
                .Include(r => r.AdminRoleMappings)
                .FirstOrDefault(r => r.AdminRoleId == id);

            if (role == null)
            {
                TempData["ToastrError"] = "Vai trò không tồn tại.";
                return RedirectToAction("Index");
            }

            try
            {
                _context.AdminRolePermissions.RemoveRange(role.AdminRolePermissions);
                _context.AdminRoleMappings.RemoveRange(role.AdminRoleMappings);
                _context.AdminRoles.Remove(role);

                // Ghi log
                var currentAdminId = HttpContext.Session.GetInt32("AdminId") ?? 0;
                _context.AdminLogs.Add(new AdminLog
                {
                    AdminId = currentAdminId,
                    Action = "Xóa vai trò",
                    Description = $"Xóa vai trò {role.RoleName}",
                    CreatedAt = DateTime.Now
                });
                await _context.SaveChangesAsync();

                TempData["ToastrSuccess"] = "Xóa vai trò thành công!";
            }
            catch
            {
                TempData["ToastrError"] = "Có lỗi xảy ra khi xóa vai trò.";
            }

            return RedirectToAction("Index");
        }
    }
}