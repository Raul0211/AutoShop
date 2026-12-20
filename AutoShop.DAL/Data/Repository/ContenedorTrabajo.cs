using AutoShop.DAL.Data.Repository.IRepository;
using AutoShop.Data;
using AutoShop.Models;
using BlogCore.AccesoDatos.Data.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoShop.DAL.Data.Repository
{
    public class ContenedorTrabajo : IContenedorTrabajo
    {
        private readonly ApplicationDbContext _db;


        public ContenedorTrabajo(ApplicationDbContext db)
        {
            _db = db;
            Auto = new AutoRepository(_db);
            Cliente = new ClienteRepository(_db);
            TipoAuto = new TipoAutoRepository(_db);
        }

        public IAutoRepository Auto { get; private set; }
        public IClienteRepository Cliente { get; private set; }
        public ITipoAutoRepository TipoAuto { get; private set; }


        public void Dispose()
        {
            _db.Dispose();
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
