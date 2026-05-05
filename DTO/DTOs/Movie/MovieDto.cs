using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.CreateMovie
{
    public class MovieDto : BaseDto<int>
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public double Rate { get; set; }
        public string Storeline { get; set; }
        public IFormFile? poster { get; set; }
        public int GenreId { get; set; }
    }

}
