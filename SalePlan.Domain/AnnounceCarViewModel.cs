using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class AnnounceCarViewModel
    {
        public long annc_car_row { get; set; }
        public int car_row { get; set; }
        public int annc_row { get; set; }
        public int crcl_row { get; set; }
        public int qty { get; set; }
        public string car_type_name { get; set; }
    }
}
