using Oracle.ManagedDataAccess.Client;
using ApplicantManagement.Repository.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;

namespace ApplicantManagement.Repository.Utility
{
    public class ShareRepository
    {
        public bool CheckExist(string query)
        {
            OracleUtility utl = new OracleUtility();

            var res = utl.GetTables(Connection.Instance.CRMApp, query, null, CommandType.Text);
            return res.Rows.Count <= 0 ? false : true;
        }

        public bool CheckExistByParam(string query, List<OracleParameter> param, out string result)
        {
            result = "-1";
            OracleUtility utl = new OracleUtility();

            var res = utl.GetTables(Connection.Instance.CRMApp, query, param, CommandType.Text);
            if (res.Rows.Count <= 0)
                return false;
            else
            {
                result = res.Rows[0][0].ToString();
                return true;
            }
        }

        public int dateToint(string date, int str_cnt)
        {
            string rep = date.Replace("/", "");
            int subs_s = rep.Length - str_cnt;
            int subs_e = rep.Length;

            string result = rep.Substring(subs_s, str_cnt);
            return Convert.ToInt32(result);
        }

    }
}
