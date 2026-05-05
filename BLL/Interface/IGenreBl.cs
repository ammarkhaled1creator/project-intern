using BLL.Helper;
using BLL.Implemention;
using BLL.Repository;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BLL.Interface.IMovieBl;

namespace BLL.Interface
{
    public interface IGenreBl : IBaseRepository<Genre, GenreSC, int>
    {
        Task update (Genre genre);
        Task<bool> IsValidGenre(int genreId);
    }

    public class GenreSC : Search
    {
        public string Name { get; set; }
    }
}
