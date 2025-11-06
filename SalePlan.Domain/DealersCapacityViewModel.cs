using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class DealersCapacityViewModel
    {
        public dynamic province_id { get; set; }
        public dynamic annc_row { get; set; }
        public dynamic annc_car_row { get; set; }
        public dynamic car_row { get; set; }
        public decimal cntc { get; set; }
        public int prvn_no { get; set; }
        public decimal cntd { get; set; }
        public int dlr_no { get; set; }
        public decimal rqty { get; set; }
        public long crcl_row { get; set; }
        public int CapacityWithPercent { get; set; }
    }

    public class DealersCapacityList
    {
        public List<DealersCapacityViewModel> List { get; set; }
        public int Total_Count { get; set; }
    }
}
