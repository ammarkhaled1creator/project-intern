
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Repository;

namespace BLL.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IGenreBl GenreBl { get; }
        IMovieBl MovieBl { get; }
        Task<int> Complete();
       
    }
}
