using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class WinnersNationalIdViewModel
    {
        public dynamic prority { get; set; }
        public long annc_row { get; set; }
        public long annc_car_row { get; set; }
        public string national_id { get; set; }
        public long crcl_row { get; set; }

    }

    public class WinnersNationalIdList
    {
        public List<WinnersNationalIdViewModel> List { get; set; }
        public int Total_Count { get; set; }
    }
}
