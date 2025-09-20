using Microsoft.AspNetCore.Mvc;

namespace CarolABoutique.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            var rol = HttpContext.Session.GetString("rol");
            if (rol != "admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Nombre = HttpContext.Session.GetString("nombre");
            return View();
        }
    }
}