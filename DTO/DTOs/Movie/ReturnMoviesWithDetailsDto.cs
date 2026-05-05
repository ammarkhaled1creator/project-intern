using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.CreateMovie
{
    public class ReturnMoviesWithDetailsDto
    {
        
        public string Title { get; set; }
        public int Year { get; set; }
        public double Rate { get; set; }
        public string Storeline { get; set; }
        public string poster { get; set; }
        public int GenreId { get; set; }
        public string GenreName { get; set; }
    }
}
