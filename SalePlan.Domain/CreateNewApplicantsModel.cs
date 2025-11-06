using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class CreateNewApplicantsModel
    {
        public IEnumerable<string> priority { get; set; }
        public int javani { get; set; }
        public int callType { get; set; }
        public IEnumerable<string> car_type { get; set; }
        public IEnumerable<int> totaltypes { get; set; }
        public int call_count { get; set; }
        public int SaleTotalTypeDetailId { get; set; } = 11;//---پیش فرض از نوع فراخوان مجدد ایجاد خواهد شد
    }
}
