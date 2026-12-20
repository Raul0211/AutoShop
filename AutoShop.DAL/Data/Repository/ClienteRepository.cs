using AutoShop.DAL.Data.Repository.IRepository;
using AutoShop.Data;
using AutoShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoShop.DAL.Data.Repository
{
    public class ClienteRepository : Repository<Cliente>, IClienteRepository
    {
        private readonly ApplicationDbContext _db;

        /// <summary>
        /// base(db): llama al constructor de la clase padre Repository<Auto>, asi mismo se llama al constructor padre porque debe inicializar su estado interno
        /// (como el DbContext y el DbSet<T>).Si no se hace, el repositorio base quedaría mal construido. El constructor padre de Repository hace lo siguiente
        /// Guarda el DbContext, Inicializa el DbSet<T> y Deja el repositorio listo para usarse
        /// </summary>
        public ClienteRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Cliente cliente)
        {
            var objDesdeDb = _db.Cliente.FirstOrDefault(s => s.IdCliente == cliente.IdCliente);
            objDesdeDb.Nombre = cliente.Nombre;
            objDesdeDb.Apellido = cliente.Apellido;
            objDesdeDb.Email = cliente.Email;
            objDesdeDb.Telefono = cliente.Telefono;
            objDesdeDb.Direccion = cliente.Direccion;
            objDesdeDb.RFC = cliente.RFC;
        }
    }
}
