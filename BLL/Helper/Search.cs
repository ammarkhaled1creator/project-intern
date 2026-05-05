using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helper
{
    public class Search
    {
        public const int MaxPages = 10000;
        private int pageIndex;

        public int PageIndex
        {
            get { return pageIndex; }
            set { pageIndex = value < 1 ? 1 : value; }
        }

        private int pagesize;

        public int pageSize
        {
            get { return pagesize; }      
            set { pagesize = value > MaxPages ? MaxPages : value; }
        }
         

        public bool sortIsAsc { get; set; }
        public string sortcol { get; set; }
        public bool WithDetails { get; set; }
        public bool? IsDelete { get; set; }
        public int? Id { get; set; }
        public int? companyId { get; set; }


        public Search()
        {
            pageIndex = 1;
            pagesize = 10;
            sortIsAsc = true;
            sortcol = "id";
            WithDetails = false;
            IsDelete = false;
        }

       

    }
}
