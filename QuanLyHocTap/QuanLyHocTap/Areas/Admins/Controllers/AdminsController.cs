using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyHocTap.Models;

namespace QuanLyHocTap.Areas.Admins.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminsController : BaseController
    {
        private readonly QuanLyHocTapContext _context;

        public AdminsController(QuanLyHocTapContext context)
        {
            _context = context;
        }

        // GET: Admins/Admins
        public async Task<IActionResult> Index()
        {
            var admins = await _context.Admins
                .Include(a => a.AdminRoleMappings)
                .ThenInclude(arm => arm.AdminRole)
                .ToListAsync();
            return View(admins);
        }

        // GET: Admins/Admins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["ToastrError"] = "Admin không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var admin = await _context.Admins
                .Include(a => a.AdminRoleMappings)
                .ThenInclude(arm => arm.AdminRole)
                .FirstOrDefaultAsync(m => m.AdminId == id);

            if (admin == null)
            {
                TempData["ToastrError"] = "Admin không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            return View(admin);
        }

        // GET: Admins/Admins/Create
        public IActionResult Create()
        {
            ViewBag.Roles = _context.AdminRoles.ToList();
            return View();
        }

        // POST: Admins/Admins/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Admin admin, List<int> selectedRoles)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _context.AdminRoles.ToList();
                TempData["ToastrError"] = "Thông tin admin không hợp lệ.";
                return View(admin);
            }

            admin.CreatedAt = DateTime.Now;
            admin.IsActive = true;
            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(admin.PasswordHash); // Mã hóa mật khẩu
            _context.Add(admin);
            await _context.SaveChangesAsync();

            // Gán vai trò được chọn
            if (selectedRoles != null && selectedRoles.Any())
            {
                foreach (var roleId in selectedRoles)
                {
                    var roleMapping = new AdminRoleMapping
                    {
                        AdminId = admin.AdminId,
                        AdminRoleId = roleId
                    };
                    _context.AdminRoleMappings.Add(roleMapping);
                }
                await _context.SaveChangesAsync();
            }

            TempData["ToastrSuccess"] = "Thêm admin thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admins/Admins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["ToastrError"] = "Admin không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var admin = await _context.Admins
                .Include(a => a.AdminRoleMappings)
                .FirstOrDefaultAsync(a => a.AdminId == id);

            if (admin == null)
            {
                TempData["ToastrError"] = "Admin không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = _context.AdminRoles.ToList();
            ViewBag.SelectedRoles = admin.AdminRoleMappings.Select(arm => arm.AdminRoleId).ToList();
            return View(admin);
        }

        // POST: Admins/Admins/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Admin admin, List<int> selectedRoles)
        {
            if (id != admin.AdminId)
            {
                TempData["ToastrError"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _context.AdminRoles.ToList();
                ViewBag.SelectedRoles = selectedRoles ?? new List<int>();
                TempData["ToastrError"] = "Thông tin admin không hợp lệ.";
                return View(admin);
            }

            try
            {
                var existingAdmin = await _context.Admins
                    .Include(a => a.AdminRoleMappings)
                    .FirstOrDefaultAsync(a => a.AdminId == id);

                if (existingAdmin == null)
                {
                    TempData["ToastrError"] = "Admin không tồn tại.";
                    return RedirectToAction(nameof(Index));
                }

                // Cập nhật thông tin admin
                existingAdmin.UserName = admin.UserName;
                existingAdmin.Email = admin.Email;
                existingAdmin.FullName = admin.FullName;
                existingAdmin.Avatar = admin.Avatar;
                existingAdmin.IsActive = admin.IsActive ?? false;
                existingAdmin.UpdatedAt = DateTime.Now;

                // Cập nhật mật khẩu nếu có
                if (!string.IsNullOrEmpty(admin.PasswordHash))
                {
                    existingAdmin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(admin.PasswordHash); // Mã hóa mật khẩu
                }

                // Xóa các vai trò cũ
                _context.AdminRoleMappings.RemoveRange(existingAdmin.AdminRoleMappings);

                // Thêm các vai trò mới
                if (selectedRoles != null && selectedRoles.Any())
                {
                    foreach (var roleId in selectedRoles)
                    {
                        _context.AdminRoleMappings.Add(new AdminRoleMapping
                        {
                            AdminId = existingAdmin.AdminId,
                            AdminRoleId = roleId
                        });
                    }
                }

                await _context.SaveChangesAsync();
                TempData["ToastrSuccess"] = "Cập nhật admin thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ToastrError"] = "Có lỗi xảy ra khi cập nhật admin.";
                ViewBag.Roles = _context.AdminRoles.ToList();
                ViewBag.SelectedRoles = selectedRoles ?? new List<int>();
                return View(admin);
            }
        }

        // POST: Admins/Admins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var admin = await _context.Admins
                .Include(a => a.AdminRoleMappings)
                .Include(a => a.AdminLogs)
                .FirstOrDefaultAsync(a => a.AdminId == id);

            if (admin == null)
            {
                TempData["ToastrError"] = "Admin không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Xóa các bản ghi liên quan
                _context.AdminRoleMappings.RemoveRange(admin.AdminRoleMappings);
                _context.AdminLogs.RemoveRange(admin.AdminLogs);
                _context.Admins.Remove(admin);

                await _context.SaveChangesAsync();
                TempData["ToastrSuccess"] = "Xóa admin thành công!";
            }
            catch
            {
                TempData["ToastrError"] = "Có lỗi xảy ra khi xóa admin.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AdminExists(int id)
        {
            return _context.Admins.Any(e => e.AdminId == id);
        }
    }
}