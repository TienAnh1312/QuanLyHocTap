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
    public class AdminPermissionsController : BaseController
    {
        private readonly QuanLyHocTapContext _context;

        public AdminPermissionsController(QuanLyHocTapContext context)
        {
            _context = context;
        }

        // GET: Admins/AdminPermissions
        public async Task<IActionResult> Index()
        {
            return View(await _context.AdminPermissions.ToListAsync());
        }

        // GET: Admins/AdminPermissions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminPermission = await _context.AdminPermissions
                .FirstOrDefaultAsync(m => m.PermissionId == id);
            if (adminPermission == null)
            {
                return NotFound();
            }

            return View(adminPermission);
        }

        // GET: Admins/AdminPermissions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admins/AdminPermissions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PermissionId,PermissionName,Description")] AdminPermission adminPermission)
        {
            if (ModelState.IsValid)
            {
                _context.Add(adminPermission);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(adminPermission);
        }

        // GET: Admins/AdminPermissions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminPermission = await _context.AdminPermissions.FindAsync(id);
            if (adminPermission == null)
            {
                return NotFound();
            }
            return View(adminPermission);
        }

        // POST: Admins/AdminPermissions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PermissionId,PermissionName,Description")] AdminPermission adminPermission)
        {
            if (id != adminPermission.PermissionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(adminPermission);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminPermissionExists(adminPermission.PermissionId))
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
            return View(adminPermission);
        }

        // GET: Admins/AdminPermissions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminPermission = await _context.AdminPermissions
                .FirstOrDefaultAsync(m => m.PermissionId == id);
            if (adminPermission == null)
            {
                return NotFound();
            }

            return View(adminPermission);
        }

        // POST: Admins/AdminPermissions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var adminPermission = await _context.AdminPermissions.FindAsync(id);
            if (adminPermission != null)
            {
                _context.AdminPermissions.Remove(adminPermission);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminPermissionExists(int id)
        {
            return _context.AdminPermissions.Any(e => e.PermissionId == id);
        }
    }
}
