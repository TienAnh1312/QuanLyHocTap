using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyHocTap.Areas.Admins.Models;
using QuanLyHocTap.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Text;
using QuanLyHocTap.Areas.Admins.Models;
using QuanLyHocTap.Models;

namespace WebTAManga.Areas.Admins.Controllers
{
    [Area("Admins")]
    public class LoginController : Controller
    {
        private readonly QuanLyHocTapContext _context;

        public LoginController(QuanLyHocTapContext context)
        {
            _context = context;
        }

        // GET: Admins/Login
        public IActionResult Index()
        {
            return View();
        }

        // POST: Admins/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginAdmins model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ToastrError"] = "Thông tin đăng nhập không hợp lệ.";
                return View(model);
            }

            if (string.IsNullOrEmpty(model.Email))
            {
                TempData["ToastrError"] = "Email không được để trống.";
                return View(model);
            }

            var dataLogin = await _context.Admins
                .Include(a => a.AdminRoleMappings)
                .ThenInclude(arm => arm.AdminRole)
                .ThenInclude(ar => ar.AdminRolePermissions)
                .ThenInclude(arp => arp.Permission)
                .FirstOrDefaultAsync(x => x.Email.Equals(model.Email));

            if (dataLogin != null && VerifyPassword(model.Password, dataLogin.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, dataLogin.Email),
                    new Claim(ClaimTypes.NameIdentifier, dataLogin.AdminId.ToString())
                };

                // Thêm vai trò từ AdminRoleMappings
                var roles = dataLogin.AdminRoleMappings.Select(arm => arm.AdminRole.RoleName).ToList();
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                // Thêm quyền từ AdminRolePermissions
                var permissions = dataLogin.AdminRoleMappings
                    .SelectMany(arm => arm.AdminRole.AdminRolePermissions)
                    .Select(arp => arp.Permission.PermissionName)
                    .Distinct()
                    .ToList();
                foreach (var permission in permissions)
                {
                    claims.Add(new Claim("Permission", permission));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                // Lưu thông tin vào session
                HttpContext.Session.Set("AdminLogin", Encoding.UTF8.GetBytes(dataLogin.Email ?? ""));
                HttpContext.Session.Set("AdminRole", Encoding.UTF8.GetBytes(string.Join(",", roles)));
                HttpContext.Session.SetInt32("AdminId", dataLogin.AdminId);

                var adminLog = new AdminLog
                {
                    AdminId = dataLogin.AdminId,
                    Action = "Login",
                    Description = $"Admin {dataLogin.Email} đăng nhập",
                    CreatedAt = DateTime.Now
                };
                _context.AdminLogs.Add(adminLog);
                await _context.SaveChangesAsync();

                TempData["ToastrSuccess"] = "Đăng nhập thành công!";
                return RedirectToAction("Index", "Dashboard");
            }

            TempData["ToastrError"] = "Email hoặc mật khẩu không chính xác.";
            return View(model);
        }

        // GET: Admins/Login/Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            HttpContext.Session.Remove("AdminLogin");
            HttpContext.Session.Remove("AdminRole");
            HttpContext.Session.Remove("AdminId");

            TempData["ToastrSuccess"] = "Đăng xuất thành công!";
            return RedirectToAction("Index");
        }

        // GET: Admins/Login/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            TempData["ToastrError"] = "Bạn không có quyền truy cập vào trang này.";
            string referrer = HttpContext.Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referrer))
            {
                return Redirect(referrer);
            }
            return RedirectToAction("Index");
        }

        // Hàm kiểm tra mật khẩu
        private bool VerifyPassword(string inputPassword, string storedPasswordHash)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, storedPasswordHash);
        }
    }
}