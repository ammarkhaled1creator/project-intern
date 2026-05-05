using AutoMapper;
using BLL.Interface;
using BLL.Repository;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BLL.Interface.IMovieBl;

namespace BLL.Implemention
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbcontext _context;
        private readonly IFileService _fileService;
   
        public IGenreBl GenreBl {  get; private set; }

        public IMovieBl MovieBl { get; private set; }

        public UnitOfWork(AppDbcontext context , IFileService fileService)
        {
            _context = context;
            this.MovieBl = new MovieBl(context);
            this.GenreBl = new GenreBl(context);
         
            _fileService = fileService;
        }

        public async Task<int> Complete()
        {
            return await _context.SaveChangesAsync();
        }

        public  void Dispose()
        {
          _context.Dispose();  
        }
    }
   
}
