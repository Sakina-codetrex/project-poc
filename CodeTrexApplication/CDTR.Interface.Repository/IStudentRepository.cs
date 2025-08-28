using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Repository
{
    public interface IStudentRepository
    {
        public Task<Response> GetAllStudent();
        public Task<Response> RemoveStudent(int studentId);
        public Task<Response> RegisterStudent(StudentRequest request);




    }
}
