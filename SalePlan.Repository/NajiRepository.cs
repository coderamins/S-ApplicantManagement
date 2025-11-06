using Dapper;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using RestSharp;
using ApplicantManagement.Domain;
using ApplicantManagement.Repository.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Repository
{
    public class NajiRepository
    {
        public static string NajiBaseApi = "https://najiservice.saipacorp.com";

        public async Task<ApiResponse<object>> UpdateApplicantsNajiStatus(int SalePlanId)
        {
            try
            {
                RestClient client = new RestClient(NajiBaseApi);

                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    #region دریافت لیست منتخبینی که وضعیت ناجی آنها بررسی نشده است 
                    string query = $@"select national_id NATIONALCODE from crm.lotterywinners
                                where winner_type2=0 and saleplan_id={SalePlanId} and najistatus=0";

                    var list = connection.Query<CustomersForNajiCheckModel>(query);
                    #endregion

                    #region دریافت توکن احراز هویت سرویس ناجی
                    RestRequest request = new RestRequest($"/login", Method.POST);
                    request.AddHeader("content-type", "application/x-www-form-urlencoded");
                    request.AddParameter("application/x-www-form-urlencoded", $"grant_type=password&Username=CMDep&Password=C401Dep@58", ParameterType.RequestBody);
                    var res = await client.ExecuteAsync<NajiLoginResponse>(request);

                    var accessToken = res.Data.access_token;
                    #endregion

                    CustomersForNajiCheckModel newCust = new CustomersForNajiCheckModel();
                    do
                    {
                        newCust = list.FirstOrDefault(c => c.NajiStatus == 0);
                        try
                        {
                            if (newCust != null)
                            {
                                request = new RestRequest($"/naji/inquiry?ncode={newCust.NATIONALCODE}&plate=1&lic=1", Method.GET);
                                request.AddHeader("Authorization", $"Bearer {accessToken}");
                                var najiRes = await client.ExecuteAsync<NajiCheckNationalResponse>(request);

                                if (najiRes.Data == null)
                                    continue;

                                newCust.PELAK = int.Parse(najiRes.Data.Plate);
                                newCust.LICENCE = int.Parse(najiRes.Data.LIC);

                                newCust.NajiStatus =
                                        newCust.PELAK == 1 ? -1 :
                                        newCust.PELAK == 0 && newCust.LICENCE == 0 ? -2 : 1;

                                query = $@"update crm.lotterywinners set najistatus={newCust.NajiStatus} 
                                            where saleplan_id={SalePlanId} and national_id='{newCust.NATIONALCODE}'";

                                await connection.ExecuteAsync(query);
                            }
                        }
                        catch
                        {
                        }
                    }
                    while (newCust == null);
                    var t = list.Where(l => l.PELAK == 1).Count();
                    return new ApiResponse<object>(
                        new
                        {
                            HavingPlaq = list.Where(l => l.NajiStatus != 0 && l.PELAK == 1).Count(),
                            NoLicence = list.Where(l =>l.NajiStatus!=0 && l.LICENCE == 0).Count(),
                            Message = string.Format("تعداد {0} نفر شرایط ناجی را نداشته اند و حذف گردیدند!", list.Count(l => l.NajiStatus < 0)),
                        });

                }

            }
            catch (Exception e)
            {

                throw;
            }
        }

    }
}