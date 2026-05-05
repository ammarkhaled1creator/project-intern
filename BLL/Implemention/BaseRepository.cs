using BLL.Helper;
using BLL.Repository;
using DAL;
using DAL.BaseEntity;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Implemention
{
    public class BaseRepository<Entity, Sc, IdType> : IBaseRepository<Entity, Sc, IdType>
        where Entity : BaseEntity<IdType>
        where Sc : Search

    {
        private readonly AppDbcontext _context;
       

        public BaseRepository(AppDbcontext context)
        {
            _context = context;
          
        }

        public virtual async Task<Entity> AddAsync(Entity entity)
        {
            try
            {
                entity.CreatedOn = DateTime.Now;
                await _context.Set<Entity>().AddAsync(entity);
                return entity;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message ,ex);
            }

        }

        public virtual async Task<Entity> DeleteAsync(IdType id)
        {
            try
            {
               
                Entity? entity = await _context.Set<Entity>()
                    .FirstOrDefaultAsync(a => a.Id!.ToString() == id.ToString());

                if (entity is not null)
                { 

                    entity.IsDeleted = true;
                    entity.DeletedOn = DateTime.Now;

                   _context.Set<Entity>().Update(entity);
                   

                    return entity;
                }

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while deleting {typeof(Entity).Name}: {ex.Message}", ex);
            }
        }


        public virtual async Task<Pagination<Entity>> GetAll(Sc sC)
        {
            var data = new Pagination<Entity>();
            IQueryable<Entity> qry = _context.Set<Entity>()
                                            .AsNoTracking()
                                            .AsQueryable();

            qry = Search(qry, sC);
            data.TotalRows = await qry.CountAsync();
            data.TotalPages = (int)Math.Ceiling((double)data.TotalRows / sC.pageSize);
            data.PageIndex = sC.PageIndex;
            data.PageSize = sC.pageSize;
            qry = qry.Skip(sC.pageSize * (sC.PageIndex - 1))
                     .Take(sC.pageSize);

            data.List = await qry.ToListAsync();

            return data;
        }


        public virtual async Task<Entity?> GetById(IdType id)
        {
            return await _context.Set<Entity>()
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(a => a.Id.Equals(id));
        }


        public virtual async Task<Entity> Save(Entity entity)
        {
           try
           {
                if (Convert.ToInt32(entity.Id) != 0)
                {
                    _context.Set<Entity>().Update(entity);
                }
                else
                {
                    entity.CreatedOn = DateTime.Now;
                    await _context.Set<Entity>().AddAsync(entity);
                }
                return entity;
           }
           catch (Exception ex)
           {
                throw new Exception(ex.InnerException?.Message ?? ex.Message, ex);
           }
        }

        public virtual IQueryable<Entity?> Search(IQueryable<Entity> qry, Sc sC)
        {
            qry = qry.Where(a => (!sC.companyId.HasValue || a.companyId == sC.companyId) &&

                                a.IsDeleted == sC.IsDelete);
            return qry;
        }

        public async Task<Entity> UpdateAsync(Entity entity)
        {
            try 
            {
                await Task.Delay(1);
                _context.Set<Entity>().Update(entity);
                return entity;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message, ex);
            }

        }
    }
}



