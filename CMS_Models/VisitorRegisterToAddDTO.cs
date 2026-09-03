using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class VisitorRegisterToAddDTO
    {
        public string approver { get; set; }
        public int class_id { get; set; }
        public DateTime start { get; set; }
        public DateTime end_date { get; set; }
        public string event_name { get; set; }
        public int fid { get; set; }
        public string visit_day { get; set; }
        public string host_id { get; set; }
        public string purpose { get; set; }
        public int timeslot_id { get; set; }
        public int type_id { get; set; }
        public List<VisitorDetailToAddDTO> v_details { get; set; }
        public List<VisitorCarToAddDTO> v_carpark_register { get; set; }

    }

    public class VisitorDetailToAddDTO
    {
        public string email { get; set; }
        public string identity { get; set; }
        public string org_name { get; set; }
        public string visitor_name { get; set; }

    }
    public class VisitorCarToAddDTO
    {
        public int carpark_id { get; set; }
        public string plate_no { get; set; }
    }
}
