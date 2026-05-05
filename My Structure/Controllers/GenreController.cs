using AutoMapper;
using BLL.Interface;
using BLL.Repository;
using DAL;
using DAL.Models;
using DTO.DTOs.CreateMovie;
using DTO.DTOs.Genre;
using DTO.DTOs.Movie;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using static BLL.Interface.IMovieBl;

namespace My_Structure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : BaseController<Genre, GenreSC, int, GenreDto, GenreDetailsDto, AddGenreDto, EditGenreDto>
    {
        private readonly AppDbcontext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        public GenresController(IUnitOfWork unitOfWork, AppDbcontext context, IMapper mapper, IFileService fileService) : base(unitOfWork, mapper, fileService)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }


    }
}
