using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApplicantManagement.Domain
{
    public class SalePlanViewModel
    {
        public long saleplan_id { get; set; }
        public long annc_row { get; set; }
        public long annc_car_row { get; set; }
        public long car_row { get; set; }
        public long crcl_row { get; set; }
        public long main_capacity { get; set; }
        public long reserve_capacity { get; set; }
        public int saleNo { get; set; }
        public string StageWinnerSrls { get; set; }
        public string REGISTER_START_DATE { get; set; }
        public string REGISTER_END_DATE { get; set; }
        public string LOTTERY_DATE { get; set; }
        public int SALEPLAN_SRL { get; set; }
        public string TYPE_CODE { get; set; }
        public string SRL_LIST { get; set; }
        public string car_type_desc { get; set; }
        public string NATIONAL_ID { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string NATIONALCODE { get; set; }
        public long PNO { get; set; }
        public long ANNOUNCEROW { get; set; }
        public long CARCODE { get; set; }
        public string refsocialtablename { get; set; }
    }

    public class SalePlanExcelViewModel
    {
        public int saleplan_srl { get; set; }
        public int saleplan_id { get; set; }
        public string annc_row { get; set; }
        public long annc_car_row { get; set; }
        public string car_row { get; set; }
        public string main_capacity { get; set; }
        public string reserve_capacity { get; set; }

        public string saleNo { get; set; }
        public string StageWinnerSrls { get; set; }
        public HttpPostedFileBase[] ExcelFile { get; set; }
        public string crcl_row { get; set; }
        public string car_type_desc { get; set; }
        public string crcl_row_desc { get; set; }
        public int register_cnt { get; set; }
        public int cancel_cnt { get; set; }
        public string CAR { get; set; }
        public string refsocialtablename { get; set; }
        public string qty { get; set; }
        public string annc_car_desc { get; set; }
        public string carName { get; set; }
    }

    public class SalePlanList
    {
        public List<SalePlanViewModel> List { get; set; }
        public int Total_Count { get; set; }
    }
}
