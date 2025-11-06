using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApplicantManagement.Management.Helper
{
    public class SiteSet
    {
        public static string GetWebApiUrl(int i=0)
        {
            string _out= "",_token="";
#if DEBUG
            _out = "http://localhost:49532/api";
            _token = "http://localhost:49532/";
#else
                                _out = "http://salepaln.vilatik.com/api";
                                _token = "http://ApplicantManagement.vilatik.com/";
#endif

            return (i==1 ? _token: _out);
        }
    }
}