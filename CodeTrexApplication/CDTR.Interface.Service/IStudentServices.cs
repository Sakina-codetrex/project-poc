using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Service
{
      public interface IStudentServices
    {
        public Task<Response> GetAllStudent();
        public Task<Response> RemoveStudent(int id);
        public Task<Response> RegisterStudent(StudentRequest request);
        
    }
}
