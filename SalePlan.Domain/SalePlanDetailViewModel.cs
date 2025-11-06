using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApplicantManagement.Domain
{
    public class SalePlanDetailViewModel
    {
        public int SALEPLAN_ID { get; set; }
        public long ANNC_ROW { get; set; }
        public int ANNC_CAR_ROW { get; set; }
        public int CAR_ROW { get; set; }
        public long CRCL_ROW { get; set; }
        public string CAR_TYPE { get; set; }
        public string CAR_TYPE_DESC { get; set; }
    }

}
