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
    public class RoomLookup
    {
        public int RoomId { get; set; } // mapped from class.Id
        public string Name { get; set; }
        public int? MaxCapacity { get; set; }
        public string NameWithCapacity => MaxCapacity.HasValue ? $"{Name} (Cap: {MaxCapacity})" : Name;
    }
}
