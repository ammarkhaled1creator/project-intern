using AutoMapper;
using BLL.Interface;
using DAL;
using DAL.Models;
using DTO.DTOs.CreateMovie;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BLL.Interface.IMovieBl;

namespace BLL.Implemention
{
    public class MovieBl : BaseRepository<Movie, MovieSC , int > , IMovieBl
    {
        private readonly AppDbcontext _context;
        private readonly IMapper _mapper;
        public MovieBl(AppDbcontext context) : base(context)
        {
            _context = context;
          
        }

        public async Task<bool> IsValidGenre(int genreId)
        {
            return await _context.Genres.AnyAsync(g => g.Id == genreId);
        }

        public override IQueryable<Movie> Search(IQueryable<Movie> qry, MovieSC sc)
        {
            qry = qry.Where(op =>
                (!sc.Id.HasValue || op.Id == sc.Id) &&
                (!sc.IsDelete.HasValue || op.IsDeleted == sc.IsDelete) &&
                (string.IsNullOrEmpty(sc.Title) || op.Title.ToLower().Contains(sc.Title.ToLower())) &&
                (!sc.Year.HasValue || op.Year == sc.Year.Value) &&
                (!sc.Rate.HasValue || op.Rate >= sc.Rate.Value)
            );

            qry = Sort(qry, sc);

            return qry;
        }

        public IQueryable<Movie> Sort(IQueryable<Movie> qry, MovieSC sc)
        {
            if (string.IsNullOrEmpty(sc.sortcol))
                sc.sortcol = "id"; // default sorting

            if (sc.sortIsAsc)
            {
                switch (sc.sortcol.ToLower())
                {
                    case "title":
                        qry = qry.OrderBy(a => a.Title);
                        break;
                    case "year":
                        qry = qry.OrderBy(a => a.Year);
                        break;
                    case "rate":
                        qry = qry.OrderBy(a => a.Rate);
                        break;
                    default:
                        qry = qry.OrderBy(a => a.Id);
                        break;
                }
            }
            else
            {
                switch (sc.sortcol.ToLower())
                {
                    case "title":
                        qry = qry.OrderByDescending(a => a.Title);
                        break;
                    case "year":
                        qry = qry.OrderByDescending(a => a.Year);
                        break;
                    case "rate":
                        qry = qry.OrderByDescending(a => a.Rate);
                        break;
                    default:
                        qry = qry.OrderByDescending(a => a.Id);
                        break;
                }
            }

            return qry;
        }


        public async Task update(Movie movie)
        {
            var existingMovie = await _context.Movies.FindAsync(movie.Id);

            if (existingMovie != null)
            {
                _mapper.Map(movie, existingMovie); // نحدث القيم في الكائن المتتبع
                await _context.SaveChangesAsync();
            }

        }
        public async Task<Movie?> Get(int id)
        {
            return await _context.Movies.FirstOrDefaultAsync(g => g.Id == id);
        }
        public async Task<Movie?> Delete(int id)
        {
            var entity = await _context.Set<Movie?>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<Movie?>().Remove(entity);
            }
            return entity;
        }
    }
}
