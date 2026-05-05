using BLL.Interface;
using DAL;
using DAL.Models;
using DTO.DTOs.CreateMovie;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;

public class FileService : IFileService
{
    private readonly AppDbcontext _context;

    public FileService(AppDbcontext context)
    {
        _context = context;
    }

    public void DeleteFile(string FolderName, string FileName)
    {
        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);

        string physicalPath = Path.Combine(folderPath, FileName);
        if (System.IO.File.Exists(physicalPath))
            System.IO.File.Delete(physicalPath);


    }
    public async Task<string> SaveBase64(string FolderName, string base64, string Extentions, string? NamedFile = null)
    {
        byte[] imgBytes = Convert.FromBase64String(base64);
        string fileName = Guid.NewGuid().ToString() + "." + Extentions;
        if (!string.IsNullOrEmpty(NamedFile))
            fileName = NamedFile;
        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string physicalPath = Path.Combine(folderPath, fileName);

        await File.WriteAllBytesAsync(physicalPath, imgBytes);
        return fileName;
    }

    public async Task<string> SaveFile(string FolderName, IFormFile file)
    {
        try
        {
            if (file.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + file.FileName;
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string physicalPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(physicalPath, FileMode.Create))
                    await file.CopyToAsync(stream);

                return fileName;

            }

            return string.Empty;

        }
        catch (Exception)
        {
            return string.Empty;

        }
    }

}

