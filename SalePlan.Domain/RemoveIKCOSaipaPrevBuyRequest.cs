using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class RemoveIKCOSaipaPrevBuyRequest
    {
        public int SalePlanId { get; set; }
        public int SalePlanType { get; set; }
        public int BuyLimitation { get; set; }
        public int CommitStatus { get; set; }
    }
}
