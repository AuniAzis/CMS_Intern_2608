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
    public class ProgrammeLookup
    {
        public int ProgrammeId { get; set; } // mapped from programme.Id
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Remark { get; set; }
        public double? Duration { get; set; }

        public string CodeWithRemark => string.IsNullOrWhiteSpace(Remark) ? Code : $"{Code} ({Remark})";
        public string NameWithRemark => string.IsNullOrWhiteSpace(Remark) ? Name : $"{Name} ({Remark})";
    }
}
