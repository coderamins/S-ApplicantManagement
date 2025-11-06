using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class IRFavaEnrollmentApplicantsInfo
    {
        public int orderid { get; set; } // 63,            
        public int cartipid { get; set; } // 26,             
        public string title { get; set; } // "Y5 دا ", یون            
        public string nationalCode { get; set; } // "1222222221",             
        public string mobile { get; set; } // "09124872583",             
        public string name { get; set; } // "shabnam",             
        public string surname { get; set; } // "ghaseri",             
        public string fatherName { get; set; } // "jafar",             
        public string birthCertId { get; set; } // "302",             
        public DateTime birthDate { get; set; } // "1977-03-22T00:00:00+04:30",             
        public int gender { get; set; } // 2,             
        public int radif { get; set; } // 1,             
        public int cityID { get; set; } // 248,             
        public string city { get; set; } // " ", کرج            
        public int provinceId { get; set; } // 5,             
        public string province { get; set; } // " ", البرز            
        public string tel { get; set; } // null,             
        public string postalCode { get; set; } // "1736916631",             
        public string address { get; set; } // "Test test test test",             
        public DateTime issuingDate { get; set; } // "1977-03-22T00:00:00+04:30",             
        public string shaba { get; set; } // "111111",             
        public string deliveryDateDescription { get; set; } // "",             
        public int orderRejectionStatus { get; set; } // 0,             
        public string sherkat { get; set; } // " صنا ", یع خودرو سازی ایلیا            
        public int eSaleTypeId { get; set; } // 1,             
        public int id { get; set; } // 63,             
        public int priorityLevel { get; set; } // 3        

    }
}
