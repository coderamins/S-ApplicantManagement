using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ApplicantManagement.Domain
{
    public class UpdateLotteryWinInfoRequest
    {
        public int SalePlanId { get; set; }
        public int CarTypeId { get; set; }
        public long AnncRow { get; set; }
        public long AnncCarRow { get; set; }
        public int CarRow { get; set; }
        public string Car_Type { get; set; }
        public string CarTypeDesc { get; set; }
        public long CrclRow { get; set; }
        public string Car_Type_Desc { get; set; }
        public int SaleTotalId { get; set; }
        public int updateType { get; set; }
        public int CommitStatus { get; set; } = 0;
    }
}
