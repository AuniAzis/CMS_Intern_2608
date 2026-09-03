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
    public class FinDocsCategoryLookup
    {
        public int FinDocsCategoryId { get; set; } //Docs Id
        public string DocTypeName { get; set; } // Docs Type
    }
}
