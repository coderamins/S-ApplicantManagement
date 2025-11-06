using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApplicantManagement.Domain
{
    public class ComplaintsCustomerViewModel
    {
        
        public string NationalID { get; set; }
        public string FullName { get; set; }
        // public int Phone { get; set; }
        public string CellPhone { get; set; }
        public string Tel { get; set; }
        public string ProvinceCode { get; set; }
        public string CityCode { get; set; }
        public string FullAddress { get; set; }
        public string Plaque { get; set; }
        public string Kilometer { get; set; }
        public string ChassisID { get; set; }
        public string Description { get; set; }
        // public int AgentCode { get; set; }
        // public int ContactType { get; set; }
        //public HttpPostedFileBase File { get; set; }
        public HttpPostedFileBase[] Attached_Files { get; set; }



    }
}
