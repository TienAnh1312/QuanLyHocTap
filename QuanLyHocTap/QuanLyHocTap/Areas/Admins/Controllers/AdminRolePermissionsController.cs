using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyHocTap.Models;

namespace QuanLyHocTap.Areas.Admins.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminRolePermissionsController : BaseController
    {
        private readonly QuanLyHocTapContext _context;

        public AdminRolePermissionsController(QuanLyHocTapContext context)
        {
            _context = context;
        }

        // GET: Admins/AdminRolePermissions
        public async Task<IActionResult> Index()
        {
            var quanLyHocTapContext = _context.AdminRolePermissions.Include(a => a.AdminRole).Include(a => a.Permission);
            return View(await quanLyHocTapContext.ToListAsync());
        }

        // GET: Admins/AdminRolePermissions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminRolePermission = await _context.AdminRolePermissions
                .Include(a => a.AdminRole)
                .Include(a => a.Permission)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adminRolePermission == null)
            {
                return NotFound();
            }

            return View(adminRolePermission);
        }

        // GET: Admins/AdminRolePermissions/Create
        public IActionResult Create()
        {
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "RoleName");
            ViewData["PermissionId"] = new SelectList(_context.AdminPermissions, "PermissionId", "PermissionName");
            return View();
        }

        // POST: Admins/AdminRolePermissions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AdminRoleId,PermissionId")] AdminRolePermission adminRolePermission)
        {
            if (ModelState.IsValid)
            {
                _context.Add(adminRolePermission);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId", adminRolePermission.AdminRoleId);
            ViewData["PermissionId"] = new SelectList(_context.AdminPermissions, "PermissionId", "PermissionId", adminRolePermission.PermissionId);
            return View(adminRolePermission);
        }

        // GET: Admins/AdminRolePermissions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminRolePermission = await _context.AdminRolePermissions.FindAsync(id);
            if (adminRolePermission == null)
            {
                return NotFound();
            }
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId", adminRolePermission.AdminRoleId);
            ViewData["PermissionId"] = new SelectList(_context.AdminPermissions, "PermissionId", "PermissionId", adminRolePermission.PermissionId);
            return View(adminRolePermission);
        }

        // POST: Admins/AdminRolePermissions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdminRoleId,PermissionId")] AdminRolePermission adminRolePermission)
        {
            if (id != adminRolePermission.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(adminRolePermission);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminRolePermissionExists(adminRolePermission.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId", adminRolePermission.AdminRoleId);
            ViewData["PermissionId"] = new SelectList(_context.AdminPermissions, "PermissionId", "PermissionId", adminRolePermission.PermissionId);
            return View(adminRolePermission);
        }

        // GET: Admins/AdminRolePermissions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminRolePermission = await _context.AdminRolePermissions
                .Include(a => a.AdminRole)
                .Include(a => a.Permission)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adminRolePermission == null)
            {
                return NotFound();
            }

            return View(adminRolePermission);
        }

        // POST: Admins/AdminRolePermissions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var adminRolePermission = await _context.AdminRolePermissions.FindAsync(id);
            if (adminRolePermission != null)
            {
                _context.AdminRolePermissions.Remove(adminRolePermission);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminRolePermissionExists(int id)
        {
            return _context.AdminRolePermissions.Any(e => e.Id == id);
        }
    }
}
