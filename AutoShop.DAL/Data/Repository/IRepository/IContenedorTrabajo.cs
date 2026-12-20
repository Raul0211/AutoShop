using AutoShop.DAL.Data.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogCore.AccesoDatos.Data.Repository.IRepository
{
    public interface IContenedorTrabajo : IDisposable
    {
        // Aqui se deben de ir agregando los diferentes repositorios
        IAutoRepository Auto { get; }
        IClienteRepository Cliente { get; }
        ITipoAutoRepository TipoAuto { get; }


        void Save();
    }
}