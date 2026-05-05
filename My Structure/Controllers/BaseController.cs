using AutoMapper;
using BLL.Helper;
using BLL.Implemention;
using BLL.Interface;
using DAL.BaseEntity;
using DAL.Models;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace My_Structure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<Entity,Sc,IdType,ReturnDto,ReturnWithDetailsDto,AddDto,EditDto> : ControllerBase
        where Entity : BaseEntity<IdType>
        where Sc : Search
        where ReturnDto : class
        where ReturnWithDetailsDto : class
        where AddDto : BaseDto<IdType>
        where EditDto : BaseDto<IdType>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;


        public BaseController(IUnitOfWork unitOfWork, IMapper mapper, IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileService = fileService;
        }

        [HttpGet("Get")]
        public virtual async Task<IActionResult> Get([FromQuery] Sc sc)
        {
            try
            {
                dynamic repo = GetRepository();
                var res = await repo.GetAll(sc);

                if (sc.WithDetails)
                {
                    var data = new Pagination<ReturnWithDetailsDto>
                    {
                        PageIndex = res.PageIndex,
                        PageSize = res.PageSize,
                        TotalRows = res.TotalRows,
                        TotalPages = res.TotalPages,
                        List = _mapper.Map<List<ReturnWithDetailsDto>>(res.List)
                    };

                    return Ok(new ApiResponse<Pagination<ReturnWithDetailsDto>>(
                        HttpStatusCode.OK,
                        data
                    ));
                }
                else
                {
                    var data = new Pagination<ReturnDto>
                    {
                        PageIndex = res.PageIndex,
                        PageSize = res.PageSize,
                        TotalRows = res.TotalRows,
                        TotalPages = res.TotalPages,
                        List = _mapper.Map<List<ReturnDto>>(res.List)
                    };

                    return Ok(new ApiResponse<Pagination<ReturnDto>>(
                        HttpStatusCode.OK,
                        data
                    ));
                }
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse<Entity?>(
                    HttpStatusCode.BadRequest,
                    [e.InnerException?.Message ?? e.Message]
                ));
            }
        }

        [HttpPost("Add")]
        public virtual async Task<IActionResult> Add(AddDto dto)
        {
            dynamic repo = GetRepository();
            try
            {
                // Map DTO to Entity
                Entity data = _mapper.Map<Entity>(dto);

                // Add to repository
                var res = await repo.AddAsync(data);

                // Save changes
                await _unitOfWork.Complete();

                // Return success response
                return Ok(new ApiResponse<ReturnDto>(
                    HttpStatusCode.OK,                
                    _mapper.Map<ReturnDto>(res)
                ));
            }
            catch (Exception e)
            {
                // Return failure response with error details
                return BadRequest(new ApiResponse<Entity?>(
                    HttpStatusCode.BadRequest,
                    [e.InnerException?.Message ?? e.Message]
                ));
            }
        }
        [HttpPut("Edit")]
        public virtual async Task<IActionResult> Edit(int id, EditDto dto)
        {
            dynamic repo = GetRepository();
            try
            {
                // Get the entity from DB
                Entity? data = await repo.Get(dto.Id);
                if (data is null)
                {
                    return NotFound(new ApiResponse<Entity?>(
                        HttpStatusCode.NotFound,
                     [$"Object with Id {dto.Id} not found"]
                    ));
                }

                // Map DTO to Entity
                data = _mapper.Map<Entity>(dto);

                // Update entity
                var res = await repo.UpdateAsync(data);

                // Save changes
                await _unitOfWork.Complete();

                // Return success response
                return Ok(new ApiResponse<ReturnDto>(
                    HttpStatusCode.OK,
                    _mapper.Map<ReturnDto>(res)
                ));
            }
            catch (Exception e)
            {
                // Return failure response
                return BadRequest(new ApiResponse<Entity?>(
                    HttpStatusCode.BadRequest,
                    [e.InnerException?.Message ?? e.Message]
                ));
            }
        }
        [HttpDelete("Delete/{id}")]
        public virtual async Task<IActionResult> Delete(IdType id)
        {
            dynamic repo = GetRepository();
            try
            {
                // Delete entity
                Entity? data = await repo.Delete(id);

                if (data is null)
                {
                    return NotFound(new ApiResponse<Entity?>(
                        HttpStatusCode.NotFound,
                        [$"Object with Id {id} not found"]
                    ));
                }

                // Save changes
                await _unitOfWork.Complete();

                // Return success response
                return Ok(new ApiResponse<ReturnDto>(
                    HttpStatusCode.OK,
                    _mapper.Map<ReturnDto>(data)
                ));
            }
            catch (Exception e)
            {
                // Return failure response
                return BadRequest(new ApiResponse<Entity?>(
                    HttpStatusCode.BadRequest,
                    [e.InnerException?.Message ?? e.Message]
                ));
            }
        }






        internal dynamic GetRepository()
        {
            switch(typeof(Entity).Name)
            {
                case nameof(Movie):
                    return _unitOfWork.MovieBl;
                case nameof(Genre): 
                    return _unitOfWork.GenreBl;
                 default: throw new ArgumentException($"Repository for type {typeof(Entity).Name} not found");

            }
        }

    }
}
