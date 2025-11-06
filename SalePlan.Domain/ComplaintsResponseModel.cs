using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class cityInfo
    {
        public string city { get; set; }
        public int cityCode { get; set; }
    }
    public class ProvinceInfo
    {
        public string province { get; set; }
        public int provinceCode { get; set; }
    }

    public class ComplaintsResponseProvinceModel
    {
        public bool result { get; set; }
        public string message { get; set; }
        public List<ProvinceInfo> data { get; set; }
    }
    public class ComplaintsResponseCityModel
    {
        public bool result { get; set; }
        public string message { get; set; }
        public List<cityInfo> data { get; set; }
    }
    public class ComplaintsResponseModel
    {
        public bool result { get; set; }
        public string message { get; set; }
        public string data { get; set; }
    }

    public class TokenResualtModel
    {
        public string access_token { get; set; }
        public string accessToken { get; set; }
        public string encryptedAccessToken { get; set; }
    }
}
