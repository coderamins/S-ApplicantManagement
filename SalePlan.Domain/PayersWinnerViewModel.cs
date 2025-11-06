using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class PayersWinnerViewModel
    {
        public string national_id { get; set; }
        public int province_id { get; set; }
        public decimal city_id { get; set; }
        public dynamic annc_row { get; set; }
        public decimal car_row { get; set; }
        public dynamic annc_car_row { get; set; }
        public dynamic crcl_row { get; set; }
        public dynamic res_pk { get; set; }
    }
}
