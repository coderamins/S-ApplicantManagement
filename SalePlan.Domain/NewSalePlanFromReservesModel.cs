using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalePlan.Domain
{
    public class NewSalePlanFromReservesModel
    {
        public int SalePlanId { get; set; }
        public int ApplicantCount { get; set; }
        public string car_type { get; set; }
    }
}
