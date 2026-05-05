using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helper
{
    public class ApiResponse<T>
    {
        public HttpStatusCode Status{ get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }
        public string[] Errors { get; set; }

        public ApiResponse(HttpStatusCode status, string message, T data , string[] errors = null)
        {
            Status = status;
            Message = message;
            Data = data;
            Errors = errors;
        }
        public ApiResponse(HttpStatusCode status, T? data)
       : this(status, "Success", data, Array.Empty<string>()) { }
        public ApiResponse(HttpStatusCode status, string message)
        : this(status, message, default, Array.Empty<string>()) { }

        public ApiResponse(HttpStatusCode status, string[] errors)
      : this(status, "Failure", default, errors) { }

    }
}
