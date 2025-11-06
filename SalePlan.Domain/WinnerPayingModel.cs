using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class WinnerPayingModel
    {
        public long SalePlanId { get; set; }
        public IEnumerable<string> annc_car_row { get; set; }
        public int Wfp { get; set; }
        public string PayStartDate { get; set; }
        public string PayEndDate { get; set; }
        public int WinnerType { get; set; }
        public string CarTypeDesc { get; set; }
    }

}
