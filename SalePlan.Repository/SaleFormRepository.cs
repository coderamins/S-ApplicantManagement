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
using System.Web.Helpers;

namespace ApplicantManagement.Repository
{

    public class SaleFormRepository
    {
        //private static string complait_ws_url = "https://wscrm.saipacorp.com";
        private static string complait_ws_url = "http://localhost:8800";

        #region فرم ثبت طرح فروش 
        public List<DetailSalePlanModel> CheckSaleplan(int SalePlanId)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = $@" select csd.SALEPLAN_ID,ANNC_ROW,CAR_ROW,CRCL_ROW,REGISTER_CNT,CANCEL_CNT,CRCL_ROW_DESC,CAR_TYPE_DESC, ANNC_ROW_CAPACITY
                                    from crm.crm_saleplan_details csd
                                where csd.SALEPLAN_ID= {SalePlanId} ";

                var res = utl.GetList<DetailSalePlanModel>(cnn, query, null, CommandType.Text);

                return res;
            }

            catch (Exception ex)
            {

                throw;
            }
        }

        public List<TypeSalePlanModel> TypeSaleplan()
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = $@"select * from crm.crm_saleplan_types";

                var res = utl.GetList<TypeSalePlanModel>(cnn, query, null, CommandType.Text);

                return res;
            }

            catch (Exception ex)
            {

                throw;
            }
        }

        public int EnrollSaleplan(List<SalePlanExcelViewModel> list, SalePlanViewModel model)
        {
            string TableName = "";
            string CRCL = "";
            string DetailDealer = "";

            var cnn = Connection.Instance.CRMApp;
            var utl = new OracleUtility();

            list = list.OrderBy(o => o.saleplan_id).ToList();
            try
            {
                //------------------------------------------
                //-------------insert saleplan--------------
                //------------------------------------------

                var param = new List<OracleParameter>
                    {
                        new OracleParameter {ParameterName="SALEPLAN_ID" ,Value= model.saleplan_id,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="REGISTER_START_DATE" ,Value=model.REGISTER_START_DATE,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="REGISTER_END_DATE" ,Value= model.REGISTER_END_DATE,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="LOTTERY_DATE" ,Value= model.LOTTERY_DATE,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="SALEPLAN_SRL" ,Value= model.SALEPLAN_SRL,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="TYPE_CODE" ,Value= model.TYPE_CODE,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="SRL_LIST" ,Value= model.SRL_LIST,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                    };

                string query = @"insert into crm.crm_saleplans 
                            ( SALEPLAN_ID, REGISTER_START_DATE, REGISTER_END_DATE, LOTTERY_DATE, SALEPLAN_SRL, TYPE_CODE, SRL_LIST)
                          Values
                            (:SALEPLAN_ID, :REGISTER_START_DATE, :REGISTER_END_DATE, :LOTTERY_DATE, :SALEPLAN_SRL, :TYPE_CODE, :SRL_LIST)";
                utl.ExecuteNonQueryTransactional(query, param, CommandType.Text);

                //------------------------------------------
                //-------------insert detail----------------
                //------------------------------------------

                TableName = $@"select refsocialtablename from lo.lotteries@saipadb_sale.saipacorp.com where srl={model.SALEPLAN_SRL}";
                var TN = utl.GetList<SalePlanExcelViewModel>(cnn, TableName, null, CommandType.Text);

                foreach (var TNitem in TN)
                {
                    CRCL = $@"select 
                      CRCL_ROW,
                      car,
                      sum(case when ISVALID=1 then 1 else 0 end) register_cnt,
                      sum(case when ISVALID=0 then 1 else 0 end) cancel_cnt
                      from lo." + TNitem.refsocialtablename + "@saipadb_sale.saipacorp.com group by car,CRCL_ROW;";
                    var cnt = utl.GetList<SalePlanExcelViewModel>(cnn, CRCL, null, CommandType.Text);

                    DetailDealer = $@"select * from dealer.announce_car_vw v
                                join (select CRCL_ROW,substr(crcl_row,1,length(crcl_row)-6) annc_row,CARName,car_row " +
                                    "from lo." + TNitem.refsocialtablename + "_data@saipadb_sale.saipacorp.com group by CRCL_ROW,CARName,car_row) t" +
                                    "on t.annc_row=v.annc_row and t.car_row=v.car_row where h_print=1";
                    list = utl.GetList<SalePlanExcelViewModel>(cnn, DetailDealer, null, CommandType.Text);

                    foreach (var cntitem in cnt)
                    {
                        foreach (var item in list)
                        {
                            if (cntitem.crcl_row == item.crcl_row)
                            {
                                string inquery = $@"insert into crm.crm_saleplan_details
                                       (SALEPLAN_ID, ANNC_ROW, CAR_ROW,
                                        CRCL_ROW, REGISTER_CNT, CANCEL_CNT, 
                                        CRCL_ROW_DESC, CAR_TYPE_DESC, SALEPLAN_SRL, ANNC_ROW_CAPACITY)
                                        Values
                                        ({item.saleplan_id},{item.annc_row},{item.car_row},
                                         {item.crcl_row},{cntitem.register_cnt},{cntitem.cancel_cnt},
                                         {item.crcl_row_desc},{item.car_type_desc},{item.saleplan_srl},{item.qty}) ";

                                int r = utl.ExecuteNonQueryAffected(cnn, inquery, null, CommandType.Text);
                            }
                        }
                    }
                }
                if (TN == null)
                    return -1;
                else
                    return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int UpdateSalePlan(List<SalePlanExcelViewModel> list, SalePlanViewModel model)
        {
            string TableName = "";

            string DetailDealer = "";

            var cnn = Connection.Instance.CRMApp;
            var utl = new OracleUtility();

            list = list.OrderBy(o => o.saleplan_id).ToList();
            try
            {
                TableName = $@"select refsocialtablename from lo.lotteries@saipadb_sale.saipacorp.com where srl={model.SALEPLAN_SRL}";
                var TN = utl.GetList<SalePlanExcelViewModel>(cnn, TableName, null, CommandType.Text);

                //CRCL = $@"select 
                //      CRCL_ROW,
                //      car,
                //      sum(case when ISVALID=1 then 1 else 0 end) register_cnt,
                //      sum(case when ISVALID=0 then 1 else 0 end) cancel_cnt
                //      from lo." + TN + "@saipadb_sale.saipacorp.com group by car,CRCL_ROW;";
                //var cnt = utl.GetList<SalePlanExcelViewModel>(cnn, CRCL, null, CommandType.Text);

                DetailDealer = $@"select * from dealer.announce_car_vw v
                                join (select CRCL_ROW,substr(crcl_row,1,length(crcl_row)-6) annc_row,CARName,car_row " +
                                "from lo." + TN + "_data@saipadb_sale.saipacorp.com group by CRCL_ROW,CARName,car_row) t" +
                                "on t.annc_row=v.annc_row and t.car_row=v.car_row where h_print=1";
                list = utl.GetList<SalePlanExcelViewModel>(cnn, DetailDealer, null, CommandType.Text);

                foreach (var item in list)
                {
                    string query = $@"update crm.crm_saleplan_details l
                                    set ANNC_ROW={item.annc_row}, 
                                    CAR_ROW={item.car_row},
                                    CRCL_ROW={item.crcl_row},
                                    CRCL_ROW_DESC={item.annc_car_desc},
                                    CAR_TYPE_DESC={item.carName}, 
                                    ANNC_ROW_CAPACITY={item.qty}
                                   where l.saleplan_id = {model.saleplan_id}";

                    int r = utl.ExecuteNonQueryAffected(cnn, query, null, CommandType.Text);
                }
                return 1;
            }
            catch (Exception ex)
            {
                throw new Exception(" خطا رخ داده!");
            }
        }

        #endregion

        //----------------------------

        #region فرم ثبت شکایت 

        public string GetToken()
        {

            HttpClientHandler handler = new HttpClientHandler();
            HttpClient client = new HttpClient(handler);
            try
            {
                client.BaseAddress = new Uri(complait_ws_url);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new
                MediaTypeWithQualityHeaderValue("application/json"));
                var authType = new List<KeyValuePair<string, string>>()
                  {
                   new KeyValuePair<string, string>("grant_type", "password"),
                   new KeyValuePair<string, string>("username", "saipaportal"),
                   new KeyValuePair<string, string>("password", "eHN@bP0l")
                  };
                var content = new FormUrlEncodedContent(authType);

                var response = client.PostAsync($"{complait_ws_url}/login", content).Result;
                var tokenrse = response.Content.ReadAsStringAsync().Result;

                var model = JsonConvert.DeserializeObject<TokenResualtModel>(tokenrse);
                return model.access_token;

                //var token1 = tokenrse.Result.Split("\"");
                //var token = token1[3];
                //return token;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public object PostComplaintsCustomer(ComplaintsCustomerViewModel model)
        {
            try
            {
                if (model.NationalID != null)
                {
                    var Token = GetToken().ToString();
                    RestClient client = new RestClient(complait_ws_url);
                    RestRequest request = new RestRequest("/api/crm/CustomerRequestPortal", Method.POST);
                    request.AddHeader("Authorization", "Bearer " + Token);
                    if (model.Attached_Files != null)
                    {
                        request.AlwaysMultipartFormData = true;
                        request.AddHeader("Content-Type", "multipart/form-data");
                        for (int i = 0; i <= model.Attached_Files.Length - 1; i++)
                        {
                            byte[] data;
                            using (Stream inputStream = model.Attached_Files[i].InputStream)
                            {
                                MemoryStream memoryStream = inputStream as MemoryStream;
                                if (memoryStream == null)
                                {
                                    memoryStream = new MemoryStream();
                                    inputStream.CopyTo(memoryStream);
                                    inputStream.Dispose();
                                }
                                data = memoryStream.ToArray();
                            }
                            request.AddFile("attachment", data, "pic.jpg", model.Attached_Files[i].ContentType);
                        }
                    }
                    request.AddParameter("NationalID", model.NationalID);
                    request.AddParameter("FullName", model.FullName);
                    request.AddParameter("CellPhone", model.CellPhone);
                    request.AddParameter("Tel", model.Tel);
                    request.AddParameter("ProvinceCode", model.ProvinceCode);
                    request.AddParameter("CityCode", model.CityCode);
                    request.AddParameter("FullAddress", model.FullAddress);
                    request.AddParameter("Plaque", model.Plaque);
                    request.AddParameter("Kilometer", model.Kilometer);
                    request.AddParameter("ChassisID", model.ChassisID);
                    request.AddParameter("Description", model.Description);
                    request.AddParameter("AgentCode", "0");
                    request.AddParameter("ContactType", "11");

                    var response = client.Execute<ComplaintsResponseModel>(request);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var x = response.Data;
                        if (x.result == false)
                        {
                            return null;
                        }
                        var s = x.data;
                        return s;
                    }
                    else return null;
                }
                else return null;
            }

            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IranFavaResponse<object>> IRFavaRegisterEnrollmentApplicantsInfo(string salePlanId,int salePlanType)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();
                int pageNo = 0;

                string baseUrl = salePlanType == 2 ? "https://service.saleauto.ir/" : "https://service.esalecar.ir/";

                var Token = await GetIranFavaToken(baseUrl);
                RestClient client = new RestClient(baseUrl);   

                int insertedItems = 0;
                bool hasAnyRecord = false;
                do
                {
                    RestRequest request = new RestRequest("api/services/app/Company/GetCustomersAndCars", Method.POST);
                    request.AddHeader("Authorization", "Bearer " + Token);
                    var input = new { saleId = salePlanId, pageNo = pageNo };
                    request.AddJsonBody(input);
                    var result = client.Execute<IranFavaResponse<List<IRFavaEnrollmentApplicantsInfo>>>(request);
                    hasAnyRecord = result != null && result.Data != null && result.Data.result != null && result.Data.result.Count() > 0;

                    var data = result.Data.result/*.Where(a => a.eSaleTypeId == 2)*/;
                    foreach (var item in data)
                    {
                        using (var connection = new OracleConnection(cnn))
                        {
                            var sql = @"INSERT INTO crm.IranFavaEnrollmentApplicants (orderid, 
                                            cartipid,title,nationalcode,mobile,firstname,surname,fathername,birthcertid,birthdate, 
                                            gender,radif,cityid,city,provinceid,province,tel,postalcode,address, 
                                            issuingdate,shaba,deliverydatedescription, 
                                            orderrejectionstatus,sherkat,esaletypeid,id,prioritylevel,salePlanId)
                                        select :orderid,:cartipid,:title,:nationalcode,:mobile,:firstname,:surname, 
                                            :fathername,:birthcertid,:birthdate,:gender,:radif,:cityid, 
                                            :city,:provinceid,:province,:tel,:postalcode,:address,:issuingdate,:shaba, 
                                            :deliverydatedescription,:orderrejectionstatus,:sherkat,:esaletypeid,:id,:prioritylevel,:salePlanId
                                        from dual WHERE NOT EXISTS (SELECT 1 FROM crm.IranFavaEnrollmentApplicants X WHERE X.orderid = :orderid and X.saleplanid=:salePlanId)";

                            var anonymousCustomer = new
                            {
                                orderid = item.orderid,
                                cartipid = item.cartipid,
                                title = item.title,
                                nationalcode = item.nationalCode,
                                mobile = item.mobile,
                                firstname = item.name,
                                surname = item.surname,
                                fathername = item.fatherName,
                                birthcertid = item.birthCertId,
                                birthdate = item.birthDate,
                                gender = item.gender,
                                radif = item.radif,
                                cityid = item.cityID,
                                city = item.city,
                                provinceid = item.provinceId,
                                province = item.province,
                                tel = item.tel,
                                postalcode = item.postalCode,
                                address = item.address,
                                issuingdate = item.issuingDate,
                                shaba = item.shaba,
                                deliverydatedescription = item.deliveryDateDescription,
                                orderrejectionstatus = item.orderRejectionStatus,
                                sherkat = item.sherkat,
                                esaletypeid = item.eSaleTypeId,
                                id = item.id,
                                prioritylevel = item.priorityLevel,
                                salePlanId = salePlanId
                            };
                            var rowsAffected = connection.Execute(sql, anonymousCustomer);
                            insertedItems += rowsAffected;
                        }
                    }

                    pageNo += 1;
                }
                while (hasAnyRecord);

                return new IranFavaResponse<object>(new { insertedItems = insertedItems });
            }

            catch (Exception ex)
            {
                throw;
            }
        }

        public object CreateNewSalePlanByIranFavaSalePlan(int salePlanId)
        {
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                string ora = "SELECT max(saleplan_id) saleplan_id FROM crm.lotterywinners";
                var maxSalePlan = connection.QueryFirst<SalePlanViewModel>(ora);

                ora = $@" insert into crm.lotterywinners
                                (saleplan_id, national_id,province_id, city_id, winner_type, prority, car_type, winner_type2, 
                                 mobile, tracking_code, firstname,lastname, car_type_desc,extradesc, 
                                javani, saletotalid,iranfavaorderno)
                            select 
                               :salePlanId,trim(NATIONALCODE),PROVINCEID,CITYID,-7,RADIF,TITLE,-7,
                               MOBILE,trim(NATIONALCODE),FIRSTNAME, SURNAME,TITLE,PROVINCE,0,13,ORDERID
                             from crm.iranfavaenrollmentapplicants i where i.saleplanid={salePlanId} and i.curdate>sysdate-1";

               // var q = $@"insert into crm.crm_saleplans (SALEPLAN_ID) select {(int)maxSalePlan.saleplan_id + 1} from dual";

          //      if (connection.ExecuteScalar<int>($"select 1 from crm.crm_saleplans where saleplan_id={maxSalePlan.saleplan_id + 1}") <= 0)
          //          connection.Execute(q, null);

                int insCount = 0;
                insCount = connection.Execute(ora,new { salePlanId= maxSalePlan.saleplan_id+1 });

                return new
                {
                    Message = string.Format("طرح جدید با شماره {0} با {1} رکورد ایجاد شد .", maxSalePlan.saleplan_id + 1, insCount),
                    newSalePlanId = maxSalePlan.saleplan_id + 1,
                    Result = true,
                };
            }

        }

        private async Task<string> GetIranFavaToken(string baseUrl)
        {
            try
            {
                var _client = new RestClient(baseUrl);

                var request = new RestRequest("api/TokenAuth/Auth/Auth");
                request.AddJsonBody(new
                {
                    userID = "C_Saipa",
                    userPWD = "Fr$5^h!@fs"
                });
                var response = _client.Execute<IranFavaResponse<IranFavaTokenModel>>(request, Method.POST);

                return response.Data.result.accessToken;
            }
            catch (Exception ex)
            {

                throw;
            }
            //var loginInfo = new
            //{
            //    UserName= "C_Saipa",
            //    Password= "Fr$5^h!@fs"
            //};

            //RestClient client = new RestClient("https://service.esalecar.ir");
            //RestRequest request = new RestRequest("/api/TokenAuth/Auth/Auth", Method.POST);
            //request.AddJsonBody(loginInfo);

            //var result =client.Execute<TokenResualtModel>(request);
            //return result.Data.encryptedAccessToken;
        }

        public List<ProvinceInfo> GetProvince()
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var Token = GetToken().ToString();
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + Token);
                var response = client.GetAsync($"{complait_ws_url}/api/crm/GetProvinceList").Result;
                if (response.IsSuccessStatusCode)
                {
                    var output = response.Content.ReadAsStringAsync().Result;
                    var model = JsonConvert.DeserializeObject<ComplaintsResponseProvinceModel>(output);
                    return model.data;
                }
                else
                    return null;
            }
        }

        public List<cityInfo> GetCity(string Province)
        {
            using (HttpClient client = new HttpClient())
            {
                var Token = GetToken().ToString();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + Token);

                var response = client.GetAsync($"{complait_ws_url}/api/crm/GetCityList/" + Province).Result;

                if (response.IsSuccessStatusCode)
                {
                    var output = response.Content.ReadAsStringAsync().Result;
                    var model = JsonConvert.DeserializeObject<ComplaintsResponseCityModel>(output);
                    return model.data;
                }
                else
                    return null;
            }
        }

        #endregion

        #region فرم پیگیری شکایت 

        public string GetTrackingComplaints(string TrackingNumber)
        {

            using (HttpClient client = new HttpClient())
            {
                var Token = GetToken().ToString();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + Token);

                var response = client.GetAsync($"{complait_ws_url}/api/crm/CustomerRequestFollowUp/" + TrackingNumber).Result;

                if (response.IsSuccessStatusCode)
                {
                    var output = response.Content.ReadAsStringAsync().Result;
                    var model = JsonConvert.DeserializeObject<ComplaintsResponseCityModel>(output);
                    return model.message;
                }
                else
                    return null;
            }

        }
        #endregion

        #region فرم ضمیمه فایل شکایت 
        public object FileComplaint(FileComplaintModel model)
        {
            try
            {
                if (model.WfNumber == "undefined" || model.NationalID == "undefined")
                {
                    model.WfNumber = "";
                    model.NationalID = "";

                }
                if (model.FileNo == "undefined")
                {
                    model.FileNo = "";
                }

                var Token = GetToken().ToString();
                RestClient client = new RestClient(complait_ws_url);
                RestRequest request = new RestRequest("/api/crm/AttachDoc", Method.POST);
                request.AddHeader("Authorization", "Bearer " + Token);

                request.AlwaysMultipartFormData = true;
                request.AddHeader("Content-Type", "multipart/form-data");
                for (int i = 0; i <= model.Attached_Files.Length - 1; i++)
                {
                    byte[] data;
                    using (Stream inputStream = model.Attached_Files[i].InputStream)
                    {
                        MemoryStream memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                            inputStream.Dispose();
                        }
                        data = memoryStream.ToArray();
                    }
                    request.AddFile("attachment", data, "pic2.jpg", model.Attached_Files[i].ContentType);
                }

                request.AddQueryParameter("FileNo", model.FileNo);
                request.AddQueryParameter("WfNumber", model.WfNumber);
                request.AddQueryParameter("NationalID", model.NationalID);

                var response = client.Execute<ComplaintsResponseModel>(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var x = response.Data;
                    if (x.result == false)
                    {
                        return -1;
                    }
                    var s = x.message;
                    return s;
                }
                else return -1;

            }

            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        //----------------------------

        #region کنترل فروش 


        public List<SalePlanViewModel> GetAnnRow(int SalePlanId)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = string.Format(@" select distinct l.annc_row from crm.lotterywinners l
                                            where l.saleplan_id=" + SalePlanId);

                var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);

                return res;
            }

            catch (Exception ex)
            {

                throw;
            }
        }


        //public List<SalePlanViewModel> GetAnnCarRow(int SalePlanId, int annc_row)
        //{

        //    try
        //    {
        //        var cnn = Connection.Instance.CRMApp;
        //        var utl = new OracleUtility();

        //        string query = string.Format(@"  select distinct l.annc_car_row,l.car_type_desc from crm.lotterywinners l
        //                                         where l.saleplan_id=" + SalePlanId + " and l.annc_row=" + annc_row);

        //        var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);

        //        return res;
        //    }

        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        //public List<SalePlanViewModel> GetCrclRow(int annc_row, int annc_car_row)
        //{

        //    try
        //    {
        //        var cnn = Connection.Instance.CRMApp;
        //        var utl = new OracleUtility();

        //        string query = string.Format(@"select c.crcl_row from sale.circulation c
        //                                        where c.annc_row=" + annc_row + " and c.reg_annc_car_row=" + annc_car_row + "and c.efct=1");

        //        var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);

        //        return res;
        //    }

        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}
        //public List<SalePlanViewModel> GetTypeDesc(int annc_row, int annc_car_row)
        //{

        //    try
        //    {
        //        var cnn = Connection.Instance.CRMApp;
        //        var utl = new OracleUtility();

        //        string query = string.Format(@"select distinct c.car_type_desc from lotterywinners c
        //                                       where c.annc_row=" + annc_row + " and c.annc_car_row=" + annc_car_row);

        //        var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);

        //        return res;
        //    }

        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        public SalePlanList GetStageNoLottry(int SalePlanId)
        {

            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string greq = string.Format(@"select  ls.refsocialtablename from lo.lotteries@saipadb_sale.saipacorp.com ls
                                                join  crm.crm_saleplans s on 
                                                ls.srl=s.saleplan_srl and s.saleplan_id=" + SalePlanId);

                var req = utl.GetList<SalePlanViewModel>(cnn, greq, null, CommandType.Text);
                var x = req[0].refsocialtablename;

                string query = string.Format(@"select ll.nationalcode, ll.firstname, ll.lastname
                                                from lo.stage_winners@saipadb_sale.saipacorp.com ll
                                               where ll.stage_srl in
                                                 (select srl from lo.order_stages@saipadb_sale.saipacorp.com
                                                   where order_srl in
                                                    (select srl from lo.lottery_orders@saipadb_sale.saipacorp.com
                                                      where lottery_srl in
                                                         (select sp.saleplan_srl from crm_saleplans sp
                                                         where sp.saleplan_id = " + SalePlanId + "))) and exists(select naji.onlineshopingid" +
                                                         " from lo." + x + "_naji@saipadb_sale.saipacorp.com naji " +
                                                         "where naji.najihasactiveplaqueresult = 0 and naji.NAJIHASCERTIFICATENUMBERRESULT = 1" +
                                                         " and ll.pno = naji.coderahgiri) and not exists(select ww.national_id from lotterywinners ww" +
                                                         " where ll.nationalcode = ww.national_id and ww.saleplan_id = " + SalePlanId + ")");

                var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);


                return new SalePlanList
                {
                    List = res,
                    Total_Count = res.Count
                };
            }

            catch (Exception ex)
            {

                throw;
            }
        }
        public SalePlanList GetLottryNoStage(int SalePlanId)
        {

            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string greq = string.Format(@"select  ls.refsocialtablename from lo.lotteries@saipadb_sale.saipacorp.com ls
                                                join  crm.crm_saleplans s on 
                                                ls.srl=s.saleplan_srl and s.saleplan_id=" + SalePlanId);

                var req = utl.GetList<SalePlanViewModel>(cnn, greq, null, CommandType.Text);
                var x = req[0].refsocialtablename;

                string query = string.Format(@"select ww.national_id,ww.firstname,ww.lastname
                                     from lotterywinners ww where  ww.saleplan_id = " + SalePlanId + "  and not exists( select ll.nationalcode" +
                                     " from lo.stage_winners @saipadb_sale.saipacorp.com ll where ll.stage_srl in (select srl " +
                                     "from lo.order_stages @saipadb_sale.saipacorp.com where order_srl in (select srl " +
                                     "from lo.lottery_orders @saipadb_sale.saipacorp.com where lottery_srl in " +
                                     "(select sp.saleplan_srl from crm_saleplans sp where sp.saleplan_id = " + SalePlanId + "))) " +
                                     "and exists(select naji.onlineshopingid from lo." + x + "_naji @saipadb_sale.saipacorp.com naji " +
                                     "where naji.najihasactiveplaqueresult = 0 and naji.NAJIHASCERTIFICATENUMBERRESULT = 1 and ll.pno = naji.coderahgiri) " +
                                     "and ww.national_id = ll.nationalcode )");

                var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);


                return new SalePlanList
                {
                    List = res,
                    Total_Count = res.Count
                };
            }

            catch (Exception ex)
            {

                throw;
            }
        }

        public SalePlanList GetDealerCrmNoLottry(int SalePlanId)
        {

            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = string.Format(@"
                                               select v.NATIONAL_ID
                                                 from dealer.requets_crm_vw v
                                                where v.ANNC_ROW in (select distinct t.annc_row
                                                    from lotterywinners t
                                                    where t.saleplan_id = " + SalePlanId + ")" +
                                                   " and not exists(select ww.national_id" +
                                                   " from lotterywinners ww" +
                                                   " where v.NATIONAL_ID = ww.national_id" +
                                                   " and ww.saleplan_id = " + SalePlanId + "and ww.annc_car_row=v.ANNC_CAR_ROW and ww.annc_row=v.ANNC_ROW)");

                var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);

                return new SalePlanList
                {
                    List = res,
                    Total_Count = res.Count
                };
            }

            catch (Exception ex)
            {

                throw;
            }
        }

        #endregion
    
    }
}
