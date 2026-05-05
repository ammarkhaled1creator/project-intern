using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interface
{
    public interface IFileService
    {
        Task<string> SaveFile(string FolderName, IFormFile file);
        Task<string> SaveBase64(string FolderName, string base64, string Extentions, string? NamedFile = null);
        void DeleteFile(string FolderName, string FileName);
    }

}
