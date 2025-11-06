using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApplicantManagement.Domain
{
    public class PayersListViewModel
    {
        public long saleplan_id { get; set; }
        public string NationalCode { get; set; }
        public string Mobile { get; set; }
        public long City_Code { get; set; }
        public string City { get; set; }
        public int ProvinceID { get; set; }
        public string Province { get; set; }
        public string Crcl_Row { get; set; }
        public long AnnounceRow { get; set; }
        public long code { get; set; }
        public int CarRow { get; set; }
        public string WinnerType { get; set; }
        public int SheetNo { get; set; } = 0;
        public HttpPostedFileBase[] ExcelFile { get; set; }

    }

}
