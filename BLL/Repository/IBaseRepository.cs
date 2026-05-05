using BLL.Helper;
using DAL.BaseEntity;
using DAL.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Repository
{
   public interface IBaseRepository<Entity,SC,IdType>
        where Entity : class
        where SC : Search
   {
        Task<Pagination<Entity>> GetAll(SC sC);
        Task<Entity?> GetById(IdType id);
        IQueryable<Entity?> Search(IQueryable<Entity> qry,SC sC);
        Task<Entity> Save(Entity entity);
        Task<Entity> AddAsync(Entity entity);
        Task<Entity> UpdateAsync(Entity entity);
        Task<Entity> DeleteAsync(IdType id);
        
     
   }


}
