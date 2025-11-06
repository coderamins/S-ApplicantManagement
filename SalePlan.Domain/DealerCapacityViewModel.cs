using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApplicantManagement.Domain
{
    public class DealerCapacityViewModel
    {
        public long saleplan_id { get; set; }
        public long annc_row { get; set; }
        public long annc_car_row { get; set; }
        public long crcl_row { get; set; }
        public long car_row { get; set; }
        public string province_name { get; set; }
        public int province_id { get; set; }
        public decimal dealer_no { get; set; }
        public decimal capacity { get; set; }
        public int capacity_type { get; set; }
        public int isException { get; set; }
        public HttpPostedFileBase[] ExcelFile { get; set; }

    }

    public class OutputCapacityList
    {
        public List<DealerCapacityViewModel> List { get; set; }
        public int Total_Count { get; set; }
    }

}
