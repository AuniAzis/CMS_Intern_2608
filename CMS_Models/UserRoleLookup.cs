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
    public class UserRoleLookup
    {
        public Guid RoleId { get; set; }     
        public Guid AspNetRoleId { get; set; }     
        public string Name { get; set; }

    }
}
