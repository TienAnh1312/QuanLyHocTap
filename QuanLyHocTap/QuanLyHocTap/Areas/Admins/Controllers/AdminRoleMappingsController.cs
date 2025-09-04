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
    public class AdminRoleMappingsController : BaseController
    {
        private readonly QuanLyHocTapContext _context;

        public AdminRoleMappingsController(QuanLyHocTapContext context)
        {
            _context = context;
        }

        // GET: Admins/AdminRoleMappings
        public async Task<IActionResult> Index()
        {
            var quanLyHocTapContext = _context.AdminRoleMappings.Include(a => a.Admin).Include(a => a.AdminRole);
            return View(await quanLyHocTapContext.ToListAsync());
        }

        // GET: Admins/AdminRoleMappings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminRoleMapping = await _context.AdminRoleMappings
                .Include(a => a.Admin)
                .Include(a => a.AdminRole)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adminRoleMapping == null)
            {
                return NotFound();
            }

            return View(adminRoleMapping);
        }

        // GET: Admins/AdminRoleMappings/Create
        public IActionResult Create()
        {
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId");
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId");
            return View();
        }

        // POST: Admins/AdminRoleMappings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AdminId,AdminRoleId")] AdminRoleMapping adminRoleMapping)
        {
            if (ModelState.IsValid)
            {
                _context.Add(adminRoleMapping);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId", adminRoleMapping.AdminId);
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId", adminRoleMapping.AdminRoleId);
            return View(adminRoleMapping);
        }

        // GET: Admins/AdminRoleMappings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminRoleMapping = await _context.AdminRoleMappings.FindAsync(id);
            if (adminRoleMapping == null)
            {
                return NotFound();
            }
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId", adminRoleMapping.AdminId);
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId", adminRoleMapping.AdminRoleId);
            return View(adminRoleMapping);
        }

        // POST: Admins/AdminRoleMappings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdminId,AdminRoleId")] AdminRoleMapping adminRoleMapping)
        {
            if (id != adminRoleMapping.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(adminRoleMapping);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminRoleMappingExists(adminRoleMapping.Id))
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
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId", adminRoleMapping.AdminId);
            ViewData["AdminRoleId"] = new SelectList(_context.AdminRoles, "AdminRoleId", "AdminRoleId", adminRoleMapping.AdminRoleId);
            return View(adminRoleMapping);
        }

        // GET: Admins/AdminRoleMappings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminRoleMapping = await _context.AdminRoleMappings
                .Include(a => a.Admin)
                .Include(a => a.AdminRole)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adminRoleMapping == null)
            {
                return NotFound();
            }

            return View(adminRoleMapping);
        }

        // POST: Admins/AdminRoleMappings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var adminRoleMapping = await _context.AdminRoleMappings.FindAsync(id);
            if (adminRoleMapping != null)
            {
                _context.AdminRoleMappings.Remove(adminRoleMapping);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminRoleMappingExists(int id)
        {
            return _context.AdminRoleMappings.Any(e => e.Id == id);
        }
    }
}
