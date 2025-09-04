using Azure.Core;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QuanLyHocTap.Models;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace QuanLyHocTap
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("AppConnection");

            builder.Services.AddDbContext<QuanLyHocTapContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddHttpContextAccessor();

            // Thêm HttpClient
            builder.Services.AddHttpClient();

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // C?u hình s? d?ng session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.Name = "TADev";
            });

            // Thêm dịch vụ xác thực
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Admins/Login/Index"; // Trang đăng nhập
                    options.AccessDeniedPath = "/Admins/Login/AccessDenied"; // Trang khi bị từ chối truy cập
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Thời gian hết hạn cookie
                });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("ManageUsers", policy => policy.RequireClaim("Permission", "ManageUsers"));
                options.AddPolicy("ManageClasses", policy => policy.RequireClaim("Permission", "ManageClasses"));
                options.AddPolicy("ViewReports", policy => policy.RequireClaim("Permission", "ViewReports"));
                options.AddPolicy("ManageAssignments", policy => policy.RequireClaim("Permission", "ManageAssignments"));
                options.AddPolicy("ManageAdmins", policy => policy.RequireClaim("Permission", "ManageAdmins"));
                options.AddPolicy("ManageRoles", policy => policy.RequireClaim("Permission", "ManageRoles"));
                options.AddPolicy("ManageDiscussions", policy => policy.RequireClaim("Permission", "ManageDiscussions"));
                options.AddPolicy("ManageNotifications", policy => policy.RequireClaim("Permission", "ManageNotifications"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // Bật xác thực trước phân quyền
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();


            app.UseAuthorization();

            app.MapControllerRoute(
             name: "areas",
             pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
