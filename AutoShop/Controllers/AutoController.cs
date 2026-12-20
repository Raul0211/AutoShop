using AutoShop.Models;
using BlogCore.AccesoDatos.Data.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace AutoShop.Controllers
{
    public class AutoController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;

        public AutoController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        public IActionResult Index()
        {
            return View(_contenedorTrabajo.Auto.GetAll(includeProperties: "TipoAuto"));
        }

        [HttpGet]
        public IActionResult Create()
        {
            CargarListaTipos();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Auto automovil)
        {
            if (ModelState.IsValid)
            {
                //Logica para guardar en BD
                _contenedorTrabajo.Auto.Add(automovil);
                _contenedorTrabajo.Save();
                return RedirectToAction(nameof(Index));
            }

            // Si la validación falla, se vuelve a cargar el dropdown para no perderlo
            CargarListaTipos();
            return View(automovil);
        }

        [HttpGet]
        public IActionResult Edit(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }
            var automovil = _contenedorTrabajo.Auto.Get(Id);
            if (automovil == null)
            {
                return NotFound();
            }

            CargarListaTipos();
            return View(automovil);
        }

        [HttpPost]
        //Este sirve para ataques XSS
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Auto auto)
        {
            if (ModelState.IsValid)
            {
                _contenedorTrabajo.Auto.Update(auto);
                _contenedorTrabajo.Save();

                return RedirectToAction("Index");
            }

            // Se regresa el modelo para conservar lo capturado
            CargarListaTipos();
            return View(auto);
        }

        [HttpGet]
        public IActionResult Details(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }
            var automovil = _contenedorTrabajo.Auto.GetFirstOrDefault(a => a.IdAuto == Id, includeProperties: "TipoAuto");
            if (automovil == null)
            {
                return NotFound();
            }
            return View(automovil);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var objFromDb = _contenedorTrabajo.Auto.Get(id);
            if (objFromDb == null)
            {
                return Json(new { success = false, message = "Error borrando categoría" });
            }

            _contenedorTrabajo.Auto.Remove(objFromDb);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Categoría Borrada Correctamente" });
        }

        /// <summary>
        /// Carga en ViewBag.ListaTipos los tipos de auto para el dropdown de Create/Edit.
        /// </summary>
        private void CargarListaTipos()
        {
            ViewBag.ListaTipos = _contenedorTrabajo.TipoAuto.GetListaTipos();
        }
    }
}
