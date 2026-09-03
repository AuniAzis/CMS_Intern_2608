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
    public class SemesterLookup
    {
        public int SemesterId { get; set; } // mapped from semester.Id
        public string Name { get; set; }
        public string MonthYear { get; set; }
        public int IntakeId { get; set; }
    }
}
