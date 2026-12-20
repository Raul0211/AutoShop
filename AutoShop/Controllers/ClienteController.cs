using BlogCore.AccesoDatos.Data.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace AutoShop.Controllers
{
    public class ClienteController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        public ClienteController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        public IActionResult Index()
        {
            var test = _contenedorTrabajo.Cliente.GetAll();
            return View(_contenedorTrabajo.Cliente.GetAll());
        }
    }
}
