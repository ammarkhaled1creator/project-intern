using AutoMapper;
using DAL.Models;
using DTO.DTOs.CreateMovie;
using DTO.DTOs.Genre;
using DTO.DTOs.Movie;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace BLL.Helper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Movie, ReturnMoviesWithDetailsDto>();
            CreateMap<Movie, ReturnMovieDto>();
            CreateMap<ReturnMovieDto, Movie>();
            CreateMap<AddMoviesDto, Movie>();
            CreateMap<MovieDto, Movie>()
                .ForMember(dest => dest.poster, opt => opt.Ignore());
            CreateMap<Movie, MovieDto>()
                .ForMember(dest => dest.poster, opt => opt.Ignore());
            CreateMap<Movie, ReturnMovieDto>()
           .ForMember(dest => dest.poster,
                      opt => opt.MapFrom<ReSolver>());
            CreateMap<Movie, ReturnMovieDto>()
           .ForMember(dest => dest.poster,
                      opt => opt.MapFrom<ReSolver>());
              
            //CreateMap<AddMoviesDto, Movie>()
            //    .ForMember(dest => dest.poster, opt => opt.MapFrom(src => ConvertFormFileToByteArray(src.poster)));
            CreateMap<AddGenreDto, Genre>();
            CreateMap<Genre, GenreDto>();
            CreateMap<Genre, GenreDetailsDto>();
            CreateMap<EditGenreDto, Genre>();
        }

        //private byte[] ConvertFormFileToByteArray(IFormFile file)
        //{
        //    if (file == null) return null;

        //    using var memoryStream = new MemoryStream();
        //    file.CopyTo(memoryStream);
        //    return memoryStream.ToArray();
        //}







    }
}
