using AutoMapper;
using BLL.Helper;
using BLL.Interface;
using BLL.Repository;
using DAL;
using DAL.BaseEntity;
using DAL.Models;
using DTO;
using DTO.DTOs.CreateMovie;
using DTO.DTOs.Movie;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Numerics;
using static BLL.Interface.IMovieBl;

namespace My_Structure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : BaseController<Movie, MovieSC, int, ReturnMovieDto, ReturnMovieDto, AddMoviesDto, EditMovieDto>

    {
        private string folder = "Movie";
        private string File = "";
        private List<string> AddedFiles = new List<string>();
        private readonly AppDbcontext _context;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public MoviesController(IUnitOfWork unitOfWork, IMapper mapper, AppDbcontext context, IFileService fileService)
        : base(unitOfWork, mapper,fileService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _context = context;
            _fileService = fileService;
        }
        public override async Task<IActionResult> Add([FromBody] AddMoviesDto dto)
        {
            try
            {

                if (dto.poster is not null)
                    File = await _fileService.SaveBase64(folder, dto.poster, "jpg");


                dto.poster = File;


                return await base.Add(dto);
            }
            catch (Exception e)
            {

                _fileService.DeleteFile(folder, File);
                AddedFiles.Clear();
                _fileService.DeleteFile(folder, File);
                return BadRequest(new ApiResponse<AddMoviesDto?>(
                    HttpStatusCode.BadRequest,
                    [e.InnerException?.Message ?? e.Message]
                ));
            }
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Edit(int id, [FromBody] EditMovieDto dto)
        {
            try
            {
               
                if (id != dto.Id)
                    return BadRequest(new ApiResponse<Movie?>(HttpStatusCode.BadRequest,
                        new[] { "Id in URL does not match Id in body" }));

              
                Movie? data = await _unitOfWork.MovieBl.GetById(dto.Id);
                if (data is null)
                    return NotFound(new ApiResponse<Movie?>(HttpStatusCode.NotFound,
                        new[] { "Not Found" }));

             
                string? file = data.poster;
                if (dto.poster is not null)
                {
                    if (data.poster != null)
                        _fileService.DeleteFile(folder, data.poster);

                    file = await _fileService.SaveBase64(folder, dto.poster, "png");
                }

             
                dto.poster = file;

           
                _mapper.Map(dto, data);

         
                await _unitOfWork.Complete();

                return Ok(new ApiResponse<Movie>(HttpStatusCode.OK, data));
            }
            catch (Exception e)
            {
         
                if (File != null)
                    _fileService.DeleteFile(folder, File);

                return BadRequest(new ApiResponse<Movie?>(HttpStatusCode.BadRequest,
                    new[] { e.Message }));
            }
        }










        //[HttpPut("{id}")]
        //public async Task<IActionResult> UpdateAsync(int id, [FromForm] MovieDto dto)
        //{
        //    var movie = await _unitOfWork.Movie.GetById(id);
        //    if (movie == null)
        //        return NotFound($"No movie was found with Id {id}");

        //    var isValidGenre = await _unitOfWork.Genre.IsValidGenre(dto.GenreId);
        //    if (!isValidGenre)
        //        return BadRequest("Invalid genre Id!");

        //    if (dto.poster != null)
        //    {
        //        if (!_allowedExtentions.Contains(Path.GetExtension(dto.poster.FileName).ToLower()))
        //            return BadRequest("Only .png, .jpg, .jfif images are allowed!");

        //        if (dto.poster.Length > _maxAllowedPosterSize)
        //            return BadRequest("Max allowed size for poster is 1MB");

        //        using var dataStream = new MemoryStream();
        //        await dto.poster.CopyToAsync(dataStream);
        //        movie.poster = dataStream.ToArray();
        //    }

        //    movie.Title = dto.Title;
        //    movie.Year = dto.Year;
        //    movie.Storeline = dto.Storeline;
        //    movie.Rate = dto.Rate;
        //    movie.GenreId = dto.GenreId;

        //    await _unitOfWork.Movie.UpdateAsync(movie);
        //    await _unitOfWork.Complete();
        //    var result = _mapper.Map<MoviesDetailsDto>(movie);
        //    return Ok(result);
        //}


    }
}
