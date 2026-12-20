using AutoShop.DAL.Data.Repository.IRepository;
using AutoShop.Data;
using AutoShop.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoShop.DAL.Data.Repository
{
    public class TipoAutoRepository : Repository<TipoAuto>, ITipoAutoRepository
    {
        private readonly ApplicationDbContext _db;

        public TipoAutoRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public IEnumerable<SelectListItem> GetListaTipos()
        {
            return _db.TipoAuto
                .OrderBy(t => t.IdTipoAuto)
                .Select(t => new SelectListItem
                {
                    Value = t.IdTipoAuto.ToString(),
                    Text = t.Nombre
                })
                .ToList();
        }
    }
}
