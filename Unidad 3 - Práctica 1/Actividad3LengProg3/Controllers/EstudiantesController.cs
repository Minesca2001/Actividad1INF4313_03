using Actividad3LengProg3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Actividad3LengProg3.Controllers
{
    public class EstudiantesController : Controller
    {
        private static List<EstudianteViewModel> estudiantes = new List<EstudianteViewModel>();

        public IActionResult Index()
        {
            return View(new EstudianteViewModel());
        }

        [HttpPost]
        public IActionResult Registrar(EstudianteViewModel estudiante)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Mensaje = $"El estudiante {estudiante.Nombre} ha sido registrado correctamente en la carrera {estudiante.Carrera}.";
                return View();
            }
            return View("Index", estudiante);
        }
    }
}
