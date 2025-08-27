using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookManagementSystem.Controllers
{
    public class BaseController : Controller
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string layout = "_LayoutAuth";

            // Get role from session
            var userRole = HttpContext.Session.GetString("userRole");

            if(!string.IsNullOrEmpty(userRole) )
            {
                //set layout based on user role
                layout = userRole switch
                {
                    "Admin" => "_LayoutAdmin",
                    "User" => "_LayoutUser",
                    _ => "_AuthLayout"
                };
            }
            ViewData["Layout"] = layout;
            base.OnActionExecuting(context);
        }
        public IActionResult SessionExpired()
        {
            HttpContext.Session.Clear();
            ViewData["Message"] = "Your Session is expired, Please log in again.";
            return View("SessionExpired");
        }
    }
}
