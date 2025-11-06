using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalePlan.Domain
{
    public class UserViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string NameName { get; set; }
        public string Mobile { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
    }
}
