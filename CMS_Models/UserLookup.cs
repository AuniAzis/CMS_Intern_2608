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
    public class UserLookup
    {
        public Guid UserId { get; set; } // must be same as foreign field name, somehow        
        public Guid AssignedToUserId { get; set; } // must be same as foreign field name, somehow        
        public Guid OwnedByUserId { get; set; } // must be same as foreign field name, somehow        
        public Guid CreatedByUserId { get; set; } // must be same as foreign field name, somehow
        public Guid LecturerId { get; set; } // must be same as foreign field name, somehow
        public Guid SecondMarkerId { get; set; } // must be same as foreign field name, somehow
        public Guid? SecondLecturerId { get; set; } // must be same as foreign field name, somehow
        public Guid CoachId { get; set; } // must be same as foreign field name, somehow
        public Guid HOPId { get; set; } // must be same as foreign field name, somehow
        public Guid HOSId { get; set; } // must be same as foreign field name, somehow
        public Guid AspNetUserId_PIC { get; set; } // must be same as foreign field name, somehow
        public Guid AspNetUserId_Manager { get; set; } // must be same as foreign field name, somehow
        public Guid InstructorId { get; set; } // must be same as foreign field name, somehow

        public string Email { get; set; }
        public string Name { get; set; }
        public string DerivedName { get; set; }
    }
}
