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
    /// <summary>
    /// Repository<Auto>: La clase hereda de un repositorio generico
    /// </summary>
    public class AutoRepository : Repository<Auto>, IAutoRepository
    {
        private readonly ApplicationDbContext _db;

        /// <summary>
        /// base(db): llama al constructor de la clase padre Repository<Auto>, asi mismo se llama al constructor padre porque debe inicializar su estado interno
        /// (como el DbContext y el DbSet<T>).Si no se hace, el repositorio base quedaría mal construido. El constructor padre de Repository hace lo siguiente
        /// Guarda el DbContext, Inicializa el DbSet<T> y Deja el repositorio listo para usarse
        /// </summary>
        public AutoRepository(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }

        public void Update(Auto automovil)
        {
            var objDesdeDb = _db.Auto.FirstOrDefault(s => s.IdAuto == automovil.IdAuto);
            objDesdeDb.Marca = automovil.Marca;
            objDesdeDb.Modelo = automovil.Modelo;
            objDesdeDb.Anio = automovil.Anio;
            objDesdeDb.PrecioBase = automovil.PrecioBase;
            objDesdeDb.Tipo = automovil.Tipo;
            objDesdeDb.Stock = automovil.Stock;


        }
    }
}
