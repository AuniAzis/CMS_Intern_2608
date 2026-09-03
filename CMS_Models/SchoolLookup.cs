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
    public class SchoolLookup
    {
        public int SchoolId { get; set; } // mapped from Shcool.Id
        public string Name { get; set; }
        public string Code { get; set; }
    }
}
