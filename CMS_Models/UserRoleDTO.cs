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
    public class UserRoleDTO
    {
        public string Id { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public string UserEmail { get; set; }
        public string RoleName { get; set; }

    }
}
