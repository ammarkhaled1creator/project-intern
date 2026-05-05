using BLL.Interface;
using DAL;
using DAL.Models;
using DTO.DTOs.Genre;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BLL.Interface.IMovieBl;

namespace BLL.Implemention
{
    public class GenreBl : BaseRepository<Genre, GenreSC, int>, IGenreBl
    {
        private readonly AppDbcontext _context;
        public GenreBl(AppDbcontext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsValidGenre(int genreId)
        {
            return await _context.Genres.AnyAsync(g => g.Id == genreId);
        }

        public async Task update(Genre genre)
        {
            _context.Genres.Update(genre);
            await Task.CompletedTask;
        }
        public override IQueryable<Genre> Search(IQueryable<Genre> qry, GenreSC sc)
        {
            qry = qry.Where(op =>
            (!sc.Id.HasValue || op.Id == sc.Id) &&
            (!sc.IsDelete.HasValue || op.IsDeleted == sc.IsDelete) &&
            (string.IsNullOrEmpty(sc.Name) || op.Name.ToLower().Contains(sc.Name.ToLower())));
            return qry;

        }
        public async Task<Genre> AddAsync(Genre genre)
        {
            await _context.Genres.AddAsync(genre);
            return genre;
        }
        public async Task<Genre?> Get(int id)
        {
            return await _context.Genres.FirstOrDefaultAsync(g => g.Id == id);
        }
        public async Task<Genre?> Delete(int id)
        {
            var entity = await _context.Set<Genre?>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<Genre?>().Remove(entity);
            }
            return entity; 
        }

    }
}
