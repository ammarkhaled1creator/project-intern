using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helper
{
    public class Pagination<Entity>
    {

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRows { get; set; }
        public List<Entity> List { get; set;}

        public Pagination()
        {
          List = new List<Entity>();
        }

        public Pagination(List<Entity> list, int totalRows, int pageIndex, int pageSize, int totalPages)
        {
            PageSize = pageSize;
            TotalPages = totalPages;
            List = list;
            PageIndex = pageIndex;
            TotalRows = totalRows;

        }

    }

}
