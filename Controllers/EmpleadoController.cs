using Microsoft.AspNetCore.Mvc;

namespace CarolABoutique.Controllers
{
    public class EmpleadoController : Controller
    {
        public IActionResult Panel()
        {
            var rol = HttpContext.Session.GetString("rol");
            if (rol != "empleado")
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Nombre = HttpContext.Session.GetString("nombre");
            return View();
        }
    }
}