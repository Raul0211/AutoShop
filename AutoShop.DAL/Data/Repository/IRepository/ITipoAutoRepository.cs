using AutoShop.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoShop.DAL.Data.Repository.IRepository
{
    /// <summary>
    /// TipoAuto es un catálogo fijo (Id 1-5 sembrados por 001_mejoras_esquema.sql), por eso no tiene Update.
    /// </summary>
    public interface ITipoAutoRepository : IRepository<TipoAuto>
    {
        /// <summary>
        /// Lista de tipos para llenar un dropdown (Value = IdTipoAuto, Text = Nombre).
        /// </summary>
        IEnumerable<SelectListItem> GetListaTipos();
    }
}
