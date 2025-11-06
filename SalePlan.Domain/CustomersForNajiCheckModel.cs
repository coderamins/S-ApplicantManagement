using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class CustomersForNajiCheckModel
    {
        public string NATIONALCODE { get; set; }
        public int PELAK { get; set; }
        public int LICENCE { get; set; }
        public string CURDATE { get; set; }
        public int NajiStatus { get; set; }

    }

    public class NajiLoginResponse
    {
        public string access_token { get; set; }
    }

    public class NajiCheckNationalResponse
    {
        public string Message { get; set; }
        public string Plate { get; set; }
        public string LIC { get; set; }
        public string PlateLimited5 { get; set; }

    }
}
