using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoShop.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoShop.DAL.Data.Repository.IRepository
{
    public interface IAutoRepository: IRepository<Auto>
    {
        void Update(Auto automovil);
    }
}
