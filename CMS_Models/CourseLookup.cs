using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using CMS_DataAccess;

namespace CMS_Models
{
    public class CourseLookup
    {
        public int CourseId { get; set; } // mapped from class.Id
        public string Name { get; set; }
        public string CodeName { get; set; }
        public int ProgrammeId { get; set; }
    }
}
