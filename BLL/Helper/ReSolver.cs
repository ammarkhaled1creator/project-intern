using AutoMapper;
using DAL.Models;
using DTO.DTOs.CreateMovie;
using DTO.DTOs.Movie;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helper
{
    public class ReSolver : IValueResolver<Movie, ReturnMovieDto, string>
    {
     private readonly IConfiguration _configuration;

        public ReSolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Resolve(Movie source, ReturnMovieDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.poster))
                return $"{_configuration["ApiUrl"]}/wwwroot/Movie/{source.poster}";

            return "";
        }
    }
}
