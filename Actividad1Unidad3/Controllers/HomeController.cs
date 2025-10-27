using Microsoft.AspNetCore.Mvc;
using Actividad1Unidad3.Models.Entities;
using Actividad1Unidad3.Models.ViewModels;
using Actividad1Unidad3.Services;

namespace Actividad1Unidad3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClasesService clasesService;
        private readonly EspeciesServices especiesService;

        public HomeController(ClasesService clasesService, EspeciesServices especiesServices)
        {
            this.clasesService = clasesService;
            this.especiesService = especiesServices;
        }

        public IActionResult Index()
        {
            ClasesListaModel vm = clasesService.GetClasesDescripcion();
            return View(vm);
        }

        public IActionResult Clase(string? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }
            var vm = especiesService.GetEspeciesByClase(id);

            return View(vm);
        }

        public IActionResult Detalle(string? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }
            var vm = especiesService.GetEspecie(id);

            return View(vm);
        }
    }
}
