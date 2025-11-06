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
using SalePlan.Domain;

namespace ApplicantManagement.Repository
{

    public class UserRepository
    {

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

        public UserViewModel FindUser(string username)
        {

            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query =$@"select Id
                                    FirstName,
                                    LastName,
                                    UserName,
                                    PasswordHash
                                 from crm.users l
                                 where l.username='{username}'";

                var res = utl.GetObject<UserViewModel>(cnn, query, null, CommandType.Text);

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
