using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalePlan.Domain
{
    public class LatestSalePlanViewModel
    {
        public int SalePlanId { get; set; }
        public string CarType { get; set; }
        public string SalePlanType { get; set; }
        public int ReserveCount { get; set; }
    }
}
