using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QuanLyHocTap.Areas.Admins.Controllers
{
    [Area("Admins")]
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!User.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToRouteResult(
                    new { Controller = "Login", Action = "Index", Area = "Admins" });
            }
            base.OnActionExecuting(context);
        }
    }
}