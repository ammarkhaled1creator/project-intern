using BLL.Helper;
using BLL.Implemention;
using BLL.Repository;
using DAL.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BLL.Interface.IMovieBl;

namespace BLL.Interface
{
    public interface IMovieBl : IBaseRepository<Movie, MovieSC , int>
    {
        Task update(Movie movie);
        Task<bool> IsValidGenre(int genreId);
        Task<Movie?> Get(int id);
        Task<Movie?> Delete(int id);
        public class MovieSC : Search
        {
            public string? Title { get; set; }
            public int? Year {get; set; }
            public double? Rate { get; set; }



        }
    }
}
