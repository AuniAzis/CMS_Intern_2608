using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IClassCourseRepository
    {
        public Task<ClassCourseDTO> Create(ClassCourseDTO objDTO);
        public Task<ClassCourseDTO> Get(int id);
        public Task<IEnumerable<ClassCourseDTO>> GetAll();
    }
}
