using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
   public class DetailSalePlanModel
    {

        public long saleplan_id { get; set; }
        public long ANNC_ROW { get; set; }
        public int CAR_ROW { get; set; }
        public long CRCL_ROW { get; set; }
        public long REGISTER_CNT { get; set; }
        public long CANCEL_CNT { get; set; }
        public string CRCL_ROW_DESC { get; set; }
        public string CAR_TYPE_DESC { get; set; }
        public long ANNC_ROW_CAPACITY { get; set; }

    }

}

