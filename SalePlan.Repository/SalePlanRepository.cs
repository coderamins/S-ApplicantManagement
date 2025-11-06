using Dapper;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using RestSharp;
using ApplicantManagement.Domain;
using ApplicantManagement.Domain.Helper;
using ApplicantManagement.Repository.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using SalePlan.Domain;

namespace ApplicantManagement.Repository
{
    public class SalePlanRepository
    {
        public SalePlanList GetSalePlans(SalePlanViewModel model)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = @" select 
                                        saleplan_id
                                  from crm.lotterywinners t group by saleplan_id order by saleplan_id desc";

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

        public int InsertLotteryWinners(SalePlanViewModel model)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                ShareRepository _re = new ShareRepository();

                if (!_re.CheckExist($"select 1 from crm.lotterywinners where saleplan_id={model.saleplan_id}"))
                {
                    string query = $@"
                            insert into crm.lotterywinners 
                            (saleplan_id, national_id, annc_row, annc_car_row, province_id, city_id, winner_type, prority, winner_type2)
                            select *
                                from(
                                select 
                                {model.saleplan_id}, 
                                w.nationalcode,
                                substr(T.crcl_row,1,length(T.crcl_row)-6) annc_row,
                                substr(T.crcl_row,-6) annc_car_row,
                                K.PRVN_NO province_id,
                                K.CITY_NO city_id,
                                W.wintype winner_type,
                                w.srl prority,
                                w.wintype winner_type2
                            from lo.stage_winners@saipadb_sale.saipacorp.com W  
                            join lo.sale{model.saleNo}@saipadb_sale.saipacorp.com T on T.srl=W.pno 
                            left join (select cm.city_name,pm.prvn_name,cm.city_no,pm.prvn_no from citymega  cm join provincemega pm on pm.prvn_no=cm.prvn_no) K on   K.City_Name=T.city and K.PRVN_NAME=t.province
                            left outer join lo.sale{model.saleNo}_naji@saipadb_sale.saipacorp.com naji on t.srl=naji.onlineshopingid
                            where W.stage_srl in ({model.StageWinnerSrls}) and naji.najihasactiveplaqueresult=0 and naji.najihascertificatenumberresult=1 
                            order by w.srl)";

                    //var res = utl.ExecuteNonQueryAffected(cnn, query, null, CommandType.Text);
                    return 1;
                }

                throw new Exception("شماره طرح تکراری می باشد !");

            }
            catch (Exception)
            {

                throw;
            }

        }

        public IEnumerable<SaleTotalTypeDetailModel> GetSaleTotalDetails()
        {
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                var q = @"select ID, SALETOTALDESC from crm.saletotaltypedetail where is_active=1";
                var list = connection.Query<SaleTotalTypeDetailModel>(q);
                return list;
            }
        }

        public DealersCapacityList GetDealerCapacityList(int SalePlan_Id, List<string> mergedSalePlans, int CapacityType, bool isExcelRep = false)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query =
                    string.Format(
                    CapacityType == 0 ?
                    @" select  PROVINCE_ID, CRCL_ROW,t.car_row, t.ANNC_ROW, t.ANNC_CAR_ROW, CNTC, PRVN_NO, CNTD, DLR_NO, RQTY from (
                        select w.*,d.*,b.dlr_no,ceil(w.cntC/d.cntd) rqty from 
                       (select province_id,t.crcl_row,t.car_row,t.annc_row,t.annc_car_row,count(*) cntC from crm.lotterywinners t 
                        where t.saleplan_id in({0}) and t.winner_type2=0 group by province_id ,t.crcl_row,t.car_row,t.annc_row,t.annc_car_row ) w
                       join (select prvn_no , count(*) cntd  from  dealer.dealers_crm_vw de where de.dlr_status=1  group by prvn_no) d on w.province_id=d.prvn_no
                       left join dealer.dealers_crm_vw b on b.prvn_no=w.province_id and b.dlr_no>5000 and b.dlr_status=1 and b.dlr_no not in (182314,890063,890074,890177) 
                     ) t
                     --join dealer.announce_car_vw a on a.annc_row=t.annc_row and a.car_row=t.car_row and a.H_PRINT=1"
                    :
                    @" select w.*,d.*,b.dlr_no,ceil(w.cntC/d.cntd) rqty from (
                       select g.province_id,g.annc_row,g.annc_car_row,count(*) cntC  from 
                       (select province_id,t.annc_row,t.annc_car_row  from crm.lotterywinners t where t.saleplan_id in({0}) and t.winner_type2=1
                       union all select pay.province_id,pay.annc_row,pay.annc_car_row  from PAYMENTWINNERS pay where pay.saleplan_id in({0})) g
                        group by g.province_id ,g.annc_row,g.annc_car_row ) w
                       join (select prvn_no , count(*) cntd  from  dealer.dealer_cars_crm_vw de where de.dlr_status=1 group by prvn_no) d on w.province_id=d.prvn_no
                       left join  dealer.dealers_crm_vw b on b.prvn_no=w.province_id and b.dlr_no>5000 and b.dlr_status=1 and b.dlr_no not in (182314,5307,890063,890074,890177)  ",

                       (mergedSalePlans == null || mergedSalePlans.Count() == 0 ? SalePlan_Id.ToString() : string.Join(",", mergedSalePlans))
                    );

                var res = utl.GetList<DealersCapacityViewModel>(cnn, query, null, CommandType.Text);

                return new DealersCapacityList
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

        public LotteryWinnersList GetLotteryWinners(int salePlanId, int WinnerType, bool isExcelRep = false)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                //join lo.sale{2}@saipadb_sale.saipacorp.com s on t.national_id=s.nationalcode 
                //((salePlanId + 3) - 100)
                string query = string.Format(@"select distinct t.crcl_row,t.tracking_code srl,t.national_id,t.firstname,t.mobile mobileno,t.lastname,t.car_type_desc car 
                                    from crm.lotterywinners t                                     
                                    where t.saleplan_id={1} and {0} ",
                                    WinnerType <= 2 ? "t.winner_type2=0" : "t.winner_type2=1",
                                    salePlanId
                                    );

                var res = utl.GetList<LotteryWinnersViewModel>(cnn, query, null, CommandType.Text);

                return new LotteryWinnersList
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

        public WinnersNationalIdList GetWinnersNationalId(int salePlanId, int winnerType, bool v = false)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = string.Format(@"select t.prority,t.annc_row,t.annc_car_row,t.national_id ,t.crcl_row
                                               from lotterywinners t 
                                               --join dealer.announce_car_vw a on a.annc_row=t.annc_row and a.car_row=t.car_row
                                               where t.saleplan_id={1} and t.winner_type2={0} /*and a.H_PRINT=1 and a.car_row=t.car_row*/ ",
                                                winnerType,
                                                salePlanId
                                            );

                //query=$@"  select t.prority,t.annc_row,a.annc_car_row,t.national_id ,t.crcl_row
                //                               from lotterywinners t 
                //                               join (select a.annc_car_row,a.annc_row,a.car_row from dealer.announce_car_vw a where a.H_PRINT=1 and a.annc_car_row in(121502,121515)) a 
                //                                    on a.annc_row=t.annc_row and a.car_row=t.car_row 
                //                               where t.saleplan_id={salePlanId} and t.winner_type2={winnerType}";

                var res = utl.GetList<WinnersNationalIdViewModel>(cnn, query, null, CommandType.Text);

                return new WinnersNationalIdList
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

        public object UploadDealerCapacity(List<DealerCapacityViewModel> list, DealerCapacityViewModel model)
        {
            string query = "";
            OracleUtility utl = new OracleUtility();
            utl.OpenConnectionTransactional(Connection.Instance.CRMApp);

            try
            {
                if (new ShareRepository().CheckExist($@"select 1 from lottery_dealercapacity where SALEPLAN_ID={model.saleplan_id} and CAPACITY_TYPE={model.capacity_type}"))
                    return -2;

                foreach (var item in list)
                {
                    var param = new List<OracleParameter>
                    {
                        new OracleParameter {ParameterName="ANNC_ROW" ,Value= item.annc_row,OracleDbType=OracleDbType.Int64 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="ANNC_CAR_ROW" ,Value= item.annc_car_row,OracleDbType=OracleDbType.Int64 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="CRCL_ROW" ,Value= item.crcl_row,OracleDbType=OracleDbType.Int64 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="DLR_NO" ,Value= item.dealer_no,OracleDbType=OracleDbType.Int64 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="CAPACITY" ,Value= item.capacity,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="SALEPLAN_ID" ,Value= model.saleplan_id,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="CAPACITY_TYPE" ,Value= model.capacity_type,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                    };

                    query = @"insert into lottery_dealercapacity
                            (ANNC_ROW, ANNC_CAR_ROW,CRCL_ROW, DLR_NO, CAPACITY, SALEPLAN_ID, CAPACITY_TYPE)
                          Values
                            (:ANNC_ROW, :ANNC_CAR_ROW,:CRCL_ROW, :DLR_NO, :CAPACITY, :SALEPLAN_ID, :CAPACITY_TYPE)";

                    var i = utl.ExecuteNonQueryTransactional(query, param, CommandType.Text);
                    if (i <= 0)
                    {
                        utl.RollbackTransaction();
                        return -1;
                    }
                }

                utl.CommitTransaction();
                return 1;
            }
            catch (Exception ex)
            {
                utl.RollbackTransaction();
                return -1;
            }
        }

        public object UploadPayers(List<PayersListViewModel> list, PayersListViewModel model)
        {
            string query = "";
            OracleUtility utl = new OracleUtility();
            utl.OpenConnectionTransactional(Connection.Instance.CRMApp);

            try
            {
                //if (new ShareRepository().CheckExist($@"select 1 from crm.paymentwinner where SALEPLAN_ID={model.saleplan_id} and CAPACITY_TYPE={model.capacity_type}"))
                //    return -2;

                foreach (var item in list)
                {
                    var param = new List<OracleParameter>
                    {
                        new OracleParameter {ParameterName="SALEPLAN_ID" ,Value= model.saleplan_id,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="NATIONAL_ID" ,Value= item.NationalCode,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="CAR_ROW" ,Value= item.CarRow,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="PROVINCE_ID" ,Value= item.ProvinceID,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="CITY_ID" ,Value= item.City_Code,OracleDbType=OracleDbType.Int64 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="ANNC_ROW" ,Value= item.AnnounceRow,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="ANNC_CAR_ROW" ,Value= item.code,OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                        new OracleParameter {ParameterName="CRCL_ROW" ,Value= item.Crcl_Row,OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                    };

                    query = @"insert into crm.paymentwinners
                            (SALEPLAN_ID, NATIONAL_ID,CAR_ROW, PROVINCE_ID, CITY_ID, ANNC_ROW,ANNC_CAR_ROW, CRCL_ROW)
                          Values
                            (:SALEPLAN_ID, :NATIONAL_ID,:CAR_ROW, :PROVINCE_ID, :CITY_ID, :ANNC_ROW,:ANNC_CAR_ROW, :CRCL_ROW)";

                    var i = utl.ExecuteNonQueryTransactional(query, param, CommandType.Text);
                    if (i <= 0)
                    {
                        utl.RollbackTransaction();
                        return -1;
                    }
                }

                utl.CommitTransaction();
                return 1;
            }
            catch (Exception ex)
            {
                utl.RollbackTransaction();
                return -1;
            }
        }

        /// <summary>
        /// آمار برندگان به تفکیک اطلاعیه و وضعیت                                                                                                                                                                                                                                                                                            
        /// </summary>
        /// <param name="salePlanId"></param>
        /// <returns></returns>
        public LotteryWinnersList GetSalePlanStatistics(int salePlanId)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = string.Format($@"select * from crm.lotterywinners c where c.saleplan_id={salePlanId}");
                var res = utl.GetList<LotteryWinnersViewModel>(cnn, query, null, CommandType.Text);
                var _result = (from t in res
                               group t by new { t.annc_row, t.car_row, t.annc_car_row } into g
                               select new LotteryWinnersViewModel
                               {
                                   annc_row = g.Key.annc_row,
                                   annc_car_row = g.Key.annc_car_row,
                                   car_row = g.Key.car_row,
                                   main_capacity = g.Count(o => o.winner_type2 == 0),
                                   reserve_capacity = g.Count(o => o.winner_type2 == 1),
                                   disabled_cap = g.Count(o => o.winner_type2 == 2),
                                   winner_type2 = g.FirstOrDefault().winner_type2,
                                   otherCnt = g.Count(o => !new int[] { 0, 1, 2 }.Contains(o.winner_type2)),
                                   count = g.Count()
                               }).ToList();

                return new LotteryWinnersList
                {
                    List = _result,
                    Total_Count = _result.Count
                };
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        //--------------------------------------------------------------
        public int UpdateWinnersByAnncCarRow(int SalePlanId, int ReservCapBase = 50)
        {
            var cnn = Connection.Instance.CRMApp;
            var utl = new OracleUtility();
            string query = "";

            try
            {
                //همه منتخبین به جز حذف شده ها  -9
                query = $@"select * from crm.lotterywinners t 
                                    where t.saleplan_id={SalePlanId} and winner_type2<>-9";

                var _allwinners = utl.GetList<LotteryWinnersViewModel>(cnn, query, null, CommandType.Text);

                var annc_rows = (from t in _allwinners
                                 group t by new { t.annc_row, t.car_row } into g
                                 select new
                                 {
                                     g.Key.annc_row,
                                     g.Key.car_row,
                                     count = g.Count(),
                                 });
                //......................................
                foreach (var ar in annc_rows)
                {
                    query = $@"SELECT annc_car_row,car_row, qty
                              FROM dealer.announce_car_vw a
                              WHERE a.h_print=1 and a.annc_row={ar.annc_row} and a.car_row={ar.car_row} order by a.crcl_dlvr_fdate";

                    var annc_car_list = utl.GetList<AnnounceCarViewModel>(cnn, query, null, CommandType.Text);

                    #region تخصیص ظرفیت اصلی
                    //---اگر تعداد برندگان اصلی از ظرفیت کمتر باشد به اندازه اختلاف از ظرفیت 
                    //---رزرو به عنوان ظرفیت اصلی تخصیص می شود

                    int _main_capacity = annc_car_list.Sum(o => o.qty);
                    int _asli_count = _allwinners.Count(o => o.annc_row == ar.annc_row && o.car_row == ar.car_row && o.winner_type2 == 0);

                    int _diff = _main_capacity - _asli_count;
                    if (_diff > 0)
                    {
                        _allwinners.Where(o => o.annc_row == ar.annc_row &&
                                o.car_row == ar.car_row && o.winner_type2 == 1).OrderBy(o => o.prority).Take(_diff)
                                .ForEach(u => u.winner_type2 = 0);
                    }
                    #endregion

                    foreach (var acr in annc_car_list)
                    {
                        #region تخصیص ظرفیت رزرو
                        var _allReserves = _allwinners.Where(o => !o.updated && o.winner_type2 == 1 && o.annc_row == ar.annc_row && o.car_row == acr.car_row);

                        int _take = (acr.qty * ReservCapBase) / 100;

                        var _toUpd_res = _allReserves.OrderBy(o => o.prority).Take(_take).ToList();
                        var _toUpd_asli = _allwinners.Where(o => !o.updated && o.winner_type2 == 0 && o.annc_row == ar.annc_row && o.car_row == acr.car_row)
                            .OrderBy(o => o.prority).Take(acr.qty).ToList();

                        //---بروزرسانی ردیف اطلاعیه اصلی
                        _allwinners.Where(o => _toUpd_asli.Select(s => s.Winn_Pk).Contains(o.Winn_Pk)).ToList().ForEach(u =>
                           {
                               u.annc_car_row = acr.annc_car_row;
                               u.updated = true;
                           });

                        //---بروزرسانی ردیف اطلاعیه رزرو
                        _allwinners.Where(o => _toUpd_res.Select(s => s.Winn_Pk).Contains(o.Winn_Pk)).ToList().ForEach(u =>
                        {
                            u.annc_car_row = acr.annc_car_row;
                            u.winner_type2 = 1;
                            u.updated = true;
                        });

                        #endregion
                    }
                }
                //...................................

                utl.OpenConnectionTransactional(cnn);
                var a = _allwinners.Where(o => o.selection_stage != -1).ToList();
                int i = 0;

                foreach (var item in _allwinners.Where(o => o.selection_stage != -1))
                {
                    query = $@"update crm.lotterywinners l 
                                  set winner_type2={item.winner_type2},
                                      annc_car_row={item.annc_car_row},
                                      modified_date=sysdate
                                   where l.saleplan_id = {SalePlanId} and winn_pk={item.Winn_Pk}";

                    int r = utl.ExecuteNonQueryTransactional(query, null, CommandType.Text);
                    if (r <= 0)
                        throw new Exception("خطا در بروزرسانی اطلاعات !");
                    i++;
                }

                utl.CommitTransaction();
                return 1;
            }
            catch (Exception ex)
            {
                utl.RollbackTransaction();
                throw;
            }
        }


        public object UploadJavaniApplicants(List<LotteryWinnerEntity> list)
        {
            try
            {
                var l = list.GroupBy(x => x.NATIONAL_ID).Where(c => c.Count() > 1);
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string ora = "SELECT max(saleplan_id) saleplan_id FROM crm.lotterywinners";
                    var maxSalePlan = connection.QueryFirst<SalePlanViewModel>(ora);
                    list.ForEach(s => s.SALEPLAN_ID = (int)maxSalePlan.saleplan_id + 1);

                    var sql = @"INSERT INTO CRM.LOTTERYWINNERS 
                                (SALEPLAN_ID,NATIONAL_ID,ANNC_ROW,ANNC_CAR_ROW,CAR_ROW,PROVINCE_ID,CITY_ID,WINNER_TYPE,
                                 PRORITY,CAR_TYPE,WINNER_TYPE2,MOBILE,TRACKING_CODE,FIRSTNAME,LASTNAME,
                                 CRCL_ROW,JAVANI,SALETOTALID,INVITATIONDATE) 
                                VALUES 
                                (:SALEPLAN_ID,:NATIONAL_ID,:ANNC_ROW,:ANNC_CAR_ROW,:CAR_ROW,:PROVINCE_ID,:CITY_ID,:WINNER_TYPE,
                                 :PRORITY,:CAR_TYPE,:WINNER_TYPE2,:MOBILE,:TRACKING_CODE,:FIRSTNAME,:LASTNAME,
                                 :CRCL_ROW,:JAVANI,:SALETOTALID,sysdate)";


                    var q = $@"insert into crm.crm_saleplans (SALEPLAN_ID) select {(int)maxSalePlan.saleplan_id + 1} from dual";
                    connection.Execute(q);

                    var rowsAffected = connection.Execute(sql, list);

                    return new
                    {
                        result = true,
                        SalePlanId = maxSalePlan.saleplan_id + 1,
                        rowsAffected = rowsAffected,
                        message = $"تعداد {rowsAffected} رکورد با شماره طرح {maxSalePlan.saleplan_id + 1} با موفقیت ثبت شد ."
                    };
                }
            }
            catch (Exception e)
            {
                return new { result = false, rowsAffected = 0, message = $"خطا در ثبت اطلاعات !" };
            }
        }

        public async Task<IEnumerable<SalePlanCarType>> GetSalePlanCarTypes(int salePlanId)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string sql = "SELECT car_type,count(*) count FROM crm.lotterywinners WHERE saleplan_id = :salePlan_Id group by car_type order by car_type";
                    return await connection.QueryAsync<SalePlanCarType>(sql, new { salePlan_Id = salePlanId });
                }
            }
            catch (Exception e)
            {

                throw;
            }
        }

        public async Task<IEnumerable<AnnounceCarViewModel>> GetAnncCarRow(long annc_row)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string sql = @"select a.annc_car_row,a.car_row,ct.car_type_name ,qty
                                   from dealer.announce_car_vw a 
                                   join sale.Car_Type ct on ct.car_row = a.car_row
                                   where 
                                        a.annc_row=:anncrow 
                                   order by a.annc_car_row";

                    var result = await connection.QueryAsync<AnnounceCarViewModel>(sql, new { anncrow = annc_row });

                    return result;
                }
            }
            catch (Exception e)
            {

                throw;
            }
        }

        public async Task<AnnounceCarViewModel> GetCRCLRow(long annc_row, int annc_car_row)
        {
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                string sql = $@"select a.crcl_row from dealer.circulation_vw a 
                                where a.annc_row={annc_row} and a.reg_annc_car_row={annc_car_row}";

                var result = await connection.QueryFirstAsync<AnnounceCarViewModel>(sql, new { anncrow = annc_row });

                return result;
            }
        }

        public async Task<SalePlanModel> GetSalePlanLimitationStatus(long salePlanId)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string sql = $@"select SALEPLAN_ID, BUYHISTORYCONTROL, NAJICHECK, ANNCUPDATED from crm.crm_saleplans where saleplan_id={salePlanId}";

                    var result = await connection.QueryFirstAsync<SalePlanModel>(sql);

                    return result;
                }
            }
            catch (Exception e)
            {

                return new SalePlanModel();
            }
        }

        public async Task<AnnounceCarViewModel> GetCarTypeName(long annc_row, int annc_car_row)
        {
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                string sql = $@"select ct.car_row,ct.car_type_name from dealer.announce_car_vw a 
                                join dealer.crm_cartype_vw ct on ct.car_row=a.car_row 
                                where a.annc_row={annc_row} and a.annc_car_row={annc_car_row}";

                var result = await connection.QueryFirstAsync<AnnounceCarViewModel>(sql);

                return result;
            }
        }

        public async Task<List<SalePlanCarType>> GetSalePlanInfo(int salePlanId)
        {
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                string sql = $@"select 
                                    deliverdate_desc,
                                    car_type,
                                    (case when Javani=0 then 'عادی' when Javani=1 then 'جوانی' when Javani=2 then 'فرسوده' else 'عادی' end) salePlan_type,
                                    count(*) count 
                                from crm.lotterywinners l
                                join crm.deliver_date d on l.deliver_date_id=d.Id
                                where l.saleplan_id={salePlanId}  and l.winner_type2=0
                                group by deliverdate_desc,car_type,Javani";

                var result = await connection.QueryAsync<SalePlanCarType>(sql);

                return result.ToList();
            }
        }

        public async Task<List<SalePlanCarType>> GetSalePlanReservesInfo(int salePlanId,string carType)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string sql = $@"select 
                                    car_type,
                                    (select min(prority) from crm.lotterywinners s where s.saleplan_id={salePlanId} and s.winner_type2=-7 ) as firstPrority,
                                    (case when Javani=0 then 'عادی' when Javani=1 then 'جوانی' when Javani=2 then 'فرسوده' else 'عادی' end) salePlan_type,
                                    count(*) count 
                                from crm.lotterywinners l
                                join crm.deliver_date d on l.deliver_date_id=d.Id
                                where l.saleplan_id={salePlanId} and l.winner_type2=-7 
                                group by car_type,Javani";

                    var result = await connection
                        .QueryAsync<SalePlanCarType>(sql);

                    return result.ToList();
                }
            }
            catch (Exception r)
            {

                throw;
            }
        }

        //--------------------------------------------------------------
        /// <summary>
        /// بروزرسانی جدول منتخبین بر اساس لیست پرداخت کننده ها برای اعلام منتخبین رزرو 
        /// </summary>
        /// <param name="SalePlanId"></param>
        /// <returns></returns>
        public int UpdateLotteryByPayers(int SalePlanId)
        {
            var cnn = Connection.Instance.CRMApp;
            var utl = new OracleUtility();
            string query = "";

            try
            {
                query = $@"select * from crm.lotterywinners t 
                                    where t.saleplan_id={SalePlanId}";

                var _allwinners = utl.GetList<LotteryWinnersViewModel>(cnn, query, null, CommandType.Text);
                _allwinners.ForEach(o => o.updated = false);

                var annc_rows = (from t in _allwinners
                                 group t by new { t.annc_row, t.car_row } into g
                                 select new
                                 {
                                     g.Key.annc_row,
                                     g.Key.car_row,
                                     count = g.Count(),
                                 });
                //......................................
                //------لیست کل پرداخت کننده ها-------
                query = $@"select * from crm.paymentwinners t 
                                    where t.saleplan_id={SalePlanId} ";

                var _all_payers = utl.GetList<PayersWinnerViewModel>(cnn, query, null, CommandType.Text);

                var _check = (from t in _allwinners
                              group t by new { t.winner_type2, t.annc_car_row } into g
                              select new
                              {
                                  cnt = g.Count(),
                                  annc_car_row = g.Key.annc_car_row,
                                  winner_type2 = g.Key.winner_type2,
                              }).ToList();

                foreach (var ar in annc_rows)
                {
                    query = $@"SELECT annc_car_row,car_row, qty
                              FROM dealer.announce_car_vw a
                              WHERE a.h_print=1 and a.annc_row={ar.annc_row} and a.car_row={ar.car_row} order by a.crcl_dlvr_fdate";

                    var annc_car_list = utl.GetList<AnnounceCarViewModel>(cnn, query, null, CommandType.Text);


                    foreach (var acr in annc_car_list)
                    {
                        //int _take = (acr.qty * ReservCapBase) / 100;

                        #region تخصیص ظرفیت رزرو
                        var _allReserves = _allwinners.Where(o => !o.updated && o.winner_type2 == 1 && o.annc_row == ar.annc_row && o.car_row == acr.car_row);
                        int _payers_cnt = _all_payers.Count(o => o.annc_row == ar.annc_row && o.annc_car_row == acr.annc_car_row && o.car_row == acr.car_row);

                        var _toUpd_res = _allReserves.OrderBy(o => o.prority).Take((acr.qty - _payers_cnt)).ToList();

                        //---بروزرسانی ردیف اطلاعیه رزرو
                        //.Take(acr.qty - _payers_cnt) برای همه ظرفیت این قسمت کامنت شود
                        _allwinners.Where(o => !o.updated && o.winner_type2 == 1 && o.annc_row == ar.annc_row && o.car_row == acr.car_row)
                            .OrderBy(o => o.prority)
                            .Take(acr.qty - _payers_cnt).ToList().ForEach(u =>
                        {
                            u.annc_car_row = acr.annc_car_row;
                            u.winner_type2 = 1;
                            u.updated = true;
                        });

                        #endregion
                    }
                }

                //...................................

                utl.OpenConnectionTransactional(cnn);
                //var to_upd_arr = utl.ToMulti_OR_Condition(_allwinners.Select(o => o.Winn_Pk.ToString()).ToArray(), "winn_pk");
                foreach (var item in _allwinners.Where(o => o.updated))
                {
                    query = $@"update crm.lotterywinners l 
                                  set winner_type2=9,annc_car_row={item.annc_car_row},modified_date=sysdate
                                   where l.winner_type2=1 and l.saleplan_id = {SalePlanId} and winn_pk={item.Winn_Pk}";

                    int r = utl.ExecuteNonQueryTransactional(query, null, CommandType.Text);
                }

                query = $@"update crm.lotterywinners l 
                                  set winner_type2=2,modified_date=sysdate
                                   where l.winner_type2=1 and l.saleplan_id = {SalePlanId}";

                utl.ExecuteNonQueryTransactional(query, null, CommandType.Text);

                query = $@"update crm.lotterywinners l 
                                  set winner_type2=1,modified_date=sysdate
                                   where l.winner_type2=9 and l.saleplan_id = {SalePlanId}";

                utl.ExecuteNonQueryTransactional(query, null, CommandType.Text);

                utl.CommitTransaction();
                return 1;
            }
            catch (Exception ex)
            {
                utl.RollbackTransaction();
                throw;
            }

        }

        public IEnumerable<DeliverDateModel> GetDeliverDates()
        {
            string ora = @"select id,DELIVERDATE_DESC from crm.deliver_date";
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                return connection.Query<DeliverDateModel>(ora);
            }
        }

        public IEnumerable<CarTypeViewModel> GetRegisteredCarTypes(string priority, int javani, int callType, string totaltypes)
        {
            DateTime d = DateTime.Now;
            PersianCalendar pc = new PersianCalendar();
            string curr_shamsi_date = string.Format("{0}/01/01", pc.GetYear(d));
            string first_of_year = curr_shamsi_date.ToDateTime("00:00").ToString("dd/MM/yyyy");
            var dateDiff = DateTime.Now - curr_shamsi_date.ToDateTime("00:00");

            int winner_type2 = callType == 10 ? 0 : callType;

            string ora = $@" select concat(concat(l.car_type,'-'),cast(count(distinct l.national_id) as varchar(8))) CAR_TYPE_NAME,l.car_type car_type_value,count(*) 
                            from crm.lotterywinners l 
                            where (l.deliver_date_id in({priority}) or {(totaltypes.Count() == 0 ? "-1" : "1")}=-1)
                                   and (l.saletotalid in({totaltypes}) or {(totaltypes.Count() == 0 ? "-1" : "1")}=-1)
                                   and (l.winner_type2={winner_type2} or {winner_type2}=-1)
                                   and (l.javani={javani} or {javani}=-1)
                                   and (l.winner_type2=0 or {callType}<>10)
                                   --and not exists(select 1 from crm.lotterywinners s where s.national_id=l.national_id and s.SalePlan_Id in (535,565,566,569,580))
                                   and not exists(select 1 from crm.lotterywinners s where s.national_id=l.national_id and s.SalePlan_Id in (576,577))
                                   and (not exists(
                                            select 1 from dealer.request_provisional rr
                                            join dealer.car_request_provisional cr on rr.rqst_no=cr.rqst_no
                                            join sale.customer cu on cu.cust_no = rr.cust_no 
                                            where 
                                            cu.national_id=l.national_id and
                                            rr.rqst_date > 14011018 
                                                and (rr.cnfrm = -2 or rr.cnfrm >= 0 )
                                                and exists (select 1 from sale.announce_feature af where af.feature_id =54 and af.is_active=1 and af.annc_row=cr.annc_row)
                                                {(javani == 0 ? " and not exists (select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active=1 and af.annc_row=cr.annc_row )" :
                                                "and exists (select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active=1 and af.annc_row=cr.annc_row )")}
                                       ) or {winner_type2} in(-7,-1))
                            group by l.car_type order by l.car_type";

            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                return connection.Query<CarTypeViewModel>(ora);
            }
        }

        public object InsertSelectedApplicants(CreateNewApplicantsModel model)
        {
            DateTime d = DateTime.Now;
            PersianCalendar pc = new PersianCalendar();
            string curr_shamsi_date = string.Format("{0}/01/01", pc.GetYear(d));
            string first_of_year = curr_shamsi_date.ToDateTime("00:00").ToString("dd/MM/yyyy");
            var dateDiff = DateTime.Now - curr_shamsi_date.ToDateTime("00:00");

            int winner_type2 = model.callType == 10 ? 0 : model.callType;
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                string ora = "SELECT max(saleplan_id) saleplan_id FROM crm.lotterywinners";
                var maxSalePlan = connection.QueryFirst<SalePlanViewModel>(ora);

                //using (var trans = connection.BeginTransaction())
                //{
                ora = $@" insert into crm.lotterywinners
                                (saleplan_id, national_id, province_id, city_id, winner_type, prority, 
                                car_type, winner_type2,mobile, register_date, selection_stage, modified_date, tracking_code, firstname, lastname, 
                                car_type_desc, paymentdeadline, paymentstatus,iranfavaorderno, wfp, 
                                paystartdate, payenddate, javani, flexifield1, saletotalid, deliverydatedescription, 
                                deliver_date_id, invitationdate)
                            select 
                                saleplanid, national_id, province_id, city_id, winner_type, prority, 
                                car_type, winner_type2,mobile, register_date, selection_stage, modified_date, tracking_code, firstname, lastname, 
                                '', paymentdeadline, paymentstatus, iranfavaorderno,wfp, 
                                paystartdate, payenddate, javani, flexifield1, 11, deliverydatedescription, deliver_date_id, sysdate 
                            from(
                            select distinct 
                                {(maxSalePlan.saleplan_id + 1)} as saleplanid, national_id, province_id, city_id, winner_type, prority, 
                                car_type, winner_type2,mobile, register_date, selection_stage, modified_date, tracking_code, firstname, lastname, 
                                car_type_desc, paymentdeadline, paymentstatus, iranfavaorderno,wfp, 
                                paystartdate, payenddate, javani, flexifield1, {model.SaleTotalTypeDetailId}, deliverydatedescription, deliver_date_id
                            From crm.lotterywinners l
                            where (l.deliver_date_id in({string.Join(",", model.priority)}) or {(model.totaltypes.Count() == 0 ? "-1" : "1")}=-1)
                                   and (l.saletotalid in({string.Join(",", model.totaltypes)}) or {(model.totaltypes.Count() == 0 ? "-1" : "1")}=-1)
                                   and (l.winner_type2={winner_type2} or {winner_type2}=-1)
                                   and (l.javani={model.javani} or {model.javani}=-1)
                                   and (l.winner_type2=0 or {model.callType}<>10)
                                   --and not exists(select 1 from crm.lotterywinners s where s.national_id=l.national_id and s.SalePlan_Id in (535,565,566,569,580))
                                   and not exists(select 1 from crm.lotterywinners s where s.national_id=l.national_id and s.SalePlan_Id in (576,577))
                                   and l.car_type in({string.Join(",", model.car_type.Select(x => string.Format("'{0}'", x)).ToList())}
                                    )
                                   and (not exists(
                                            select 1 from dealer.request_provisional rr
                                            join dealer.car_request_provisional cr on rr.rqst_no=cr.rqst_no
                                            join sale.customer cu on cu.cust_no = rr.cust_no 
                                            where 
                                            cu.national_id=l.national_id and
                                            rr.rqst_date > 14011018 
                                                and (rr.cnfrm = -2 or rr.cnfrm >= 0 )
                                                and exists (select 1 from sale.announce_feature af where af.feature_id =54 and af.is_active=1 and af.annc_row=cr.annc_row)
                                                {(model.javani == 0 ? " and not exists (select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active=1 and af.annc_row=cr.annc_row )" : "and exists (select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active=1 and af.annc_row=cr.annc_row )")}
                                       ) or {winner_type2} in(-7,-1))
                            order by l.prority) t
                            WHERE (ROWNUM <= {model.call_count} or {model.call_count}=0)";

                //connection.Execute(ora, null);
                var q = $@"insert into crm.crm_saleplans (SALEPLAN_ID) select {(int)maxSalePlan.saleplan_id + 1} from dual";

                if (connection.ExecuteScalar<int>($"select 1 from crm.crm_saleplans where saleplan_id={maxSalePlan.saleplan_id + 1}") <= 0)
                    connection.Execute(q, null);

                int insCount = 0;
                insCount = connection.Execute(ora);

                //trans.Commit();
                return new
                {
                    Message = string.Format("طرح جدید با شماره {0} با {1} رکورد ایجاد شد .", maxSalePlan.saleplan_id + 1, insCount),
                    newSalePlanId = maxSalePlan.saleplan_id + 1,
                    Result = true,
                };
                //}
            }
        }

        public object UpdateLotteryWinInfo(UpdateLotteryWinInfoRequest model)
        {
            try
            {
                string query =
                    $@"update lotterywinners t set   
                                t.annc_row=:annc_row,
                                t.annc_car_row=:annc_car_row,
                                t.crcl_row=:crcl_row ,
                                t.car_row=:car_row,
                                t.car_type_desc=:car_type_desc
                            where  t.saleplan_id=:saleplan_id
                                   and t.car_type=:car_type";

                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    var check_saleType = $"select SALE_TYPE_CODE from dealer.crm_saleannouncement_vw a where a.annc_row={model.AnncRow}";
                    var sale_type = connection.ExecuteScalar<int>(check_saleType);

                    var r = connection.Execute(query,
                        new
                        {
                            saleplan_id = model.SalePlanId,
                            annc_row = model.AnncRow,
                            annc_car_row = model.AnncCarRow,
                            car_row = model.CarRow,
                            crcl_row = sale_type == 1 ? 0 : model.CrclRow,
                            car_type_desc = model.CarTypeDesc ?? "",
                            car_type = model.Car_Type,
                        });

                    var q = $@"update crm.crm_saleplans set ANNCUPDATED=1 where SALEPLAN_ID={model.SalePlanId}";
                    connection.Execute(q);

                    return new
                    {
                        Message = string.Format("تعداد {0} رکورد بروزرسانی شدند .", r),
                        Result = true,
                    };
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<object> UpdateAnncCarRow(UpdateLotteryWinInfoRequest model)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string sql = @"select a.annc_car_row,a.car_row,ct.car_type_name ,qty
                                   from dealer.announce_car_vw a 
                                   join sale.Car_Type ct on ct.car_row = a.car_row
                                   where 
                                        a.annc_row=:anncrow 
                                   order by a.annc_car_row";

                    var announce_car_vw = connection.Query<AnnounceCarViewModel>(sql, new { anncrow = model.AnncRow });

                    var check_saleType = $"select SALE_TYPE_CODE from dealer.crm_saleannouncement_vw a where a.annc_row={model.AnncRow}";
                    var sale_type = connection.ExecuteScalar<int>(check_saleType);

                    int capacityToUpdate = 943;
                    int updatedRecords = 0;
                    foreach (var item in announce_car_vw.OrderBy(a => a.annc_car_row))
                    {
                        var crclrow = new AnnounceCarViewModel();
                        if (sale_type!=1)
                             crclrow = await GetCRCLRow((long)model.AnncRow, (int)item.annc_car_row);

                        string query =
                            $@"update lotterywinners t set   
                                t.annc_row=:annc_row,
                                t.annc_car_row=:annc_car_row,
                                t.crcl_row=:crcl_row ,
                                t.car_row=:car_row,
                                t.car_type_desc=:car_type_desc
                            where  
                                   t.annc_car_row is null and
                                   t.saleplan_id=:saleplan_id
                                   and t.car_type=:car_type
                                   and t.rowid in(
                                            SELECT rowid from (
                                                   Select rowid
                                                   from lotterywinners s
                                                        where s.annc_car_row is null and 
                                                              s.saleplan_id=:saleplan_id
                                                              and s.car_type=:car_type
                                             Order by prority
                                            )
                                         where ROWNUM<={capacityToUpdate})";

                        var r = await connection.ExecuteAsync(query,
                            new
                            {
                                saleplan_id = model.SalePlanId,
                                annc_row = model.AnncRow,
                                annc_car_row = item.annc_car_row,
                                car_row = item.car_row,
                                crcl_row = sale_type == 1 ? 0 : crclrow.crcl_row,
                                car_type_desc = item.car_type_name ?? "",
                                car_type = model.Car_Type,
                            });

                        updatedRecords+=r;
                    }

                    var q = $@"update crm.crm_saleplans set ANNCUPDATED=1 where SALEPLAN_ID={model.SalePlanId}";
                    connection.Execute(q);

                    return new
                    {
                        Message = string.Format("تعداد {0} رکورد بروزرسانی شدند .", updatedRecords),
                        Result = true,
                    };
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //------------------------------------------

        public object RemoveIKCOSaipaPrevBuyRequest(RemoveIKCOSaipaPrevBuyRequest model)
        {
            var cnn = Connection.Instance.CRMApp;
            var utl = new OracleUtility();

            utl.OpenConnectionTransactional(cnn);

            //try
            //{
            //    if (model.CommitStatus == 1)
            //    {
            //        string updateCTypeRow = string.IsNullOrEmpty(model.CarTypeDesc) ? "" : $"l.Car_Type_Desc = '{model.CarTypeDesc}',";
            //        string query =
            //            $@"update lotterywinners t set 
            //                      t.winner_type2=-9 ,
            //                      t.type_comment='خرید از ایران خودرو'
            //               where t.saleplan_id=295 and 
            //                     t.winner_type2 in (0) and  
            //                     exists (select i.nationalcode from sale.ikcolimitation i where nvl(i.javani_plan,0)=0 and  i.contractdate>14000822 and i.nationalcode=t.national_id )";

            //        //utl.RollbackTransaction();
            //        var res = utl.ExecuteNonQueryTransactional(query, null, CommandType.Text);

            //        return new
            //        {
            //            Message = string.Format("تعداد {0} رکورد بروزرسانی خواهند شد آیا ادامه می دهید؟ !", res),
            //            Result = true,
            //        };
            //    }
            //    else if (model.CommitStatus == 2)
            //    {
            //        utl.CommitTransaction();
            //        return new
            //        {
            //            Message = "بروزرسانی با موفقیت انجام شد .",
            //            Result = true,
            //        };
            //    }
            //    else
            //    {
            //        utl.RollbackTransaction();
            //        return new
            //        {
            //            Message = "بروزرسانی لغو شد !",
            //            Result = true,
            //        };
            //    }

            //}
            //catch (Exception ex)
            //{
            //    utl.RollbackTransaction();
            //    throw;
            //}

            return null;
        }

        //----------------------------

        #region فرم برندكان در حال پرداخت 
        public List<SalePlanViewModel> GetAnncCarRow(int SalePlanId, string cartypedesc)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = string.Format(@" select l.annc_car_row from crm.lotterywinners l
                                            where l.saleplan_id={0} {1} group by l.annc_car_row",
                                SalePlanId,
                                string.IsNullOrEmpty(cartypedesc) ? "" : $" and l.car_type_desc='{cartypedesc}'"
                                );
                var res = utl.GetList<SalePlanViewModel>(cnn, query, null, CommandType.Text);

                return res;
            }

            catch (Exception ex)
            {

                throw;
            }
        }

        public int UpdateData(WinnerPayingModel model)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();
                if (model.annc_car_row != null)
                {
                    foreach (var ar in model.annc_car_row)
                    {
                        string qwfp = $@"Update crm.lotterywinners l set l.wfp=0 where 
                            l.saleplan_id={model.SalePlanId} and annc_car_row={ar} and wfp=1";
                        int i1 = utl.ExecuteNonQueryAffected(cnn, qwfp, null, CommandType.Text);
                    }
                }
                string query = $@"Update crm.lotterywinners l set l.wfp=1, l.PAYSTARTDATE='{model.PayStartDate}', l.PAYENDDATE='{model.PayEndDate}'
                            where l.saleplan_id={model.SalePlanId} and l.winner_type2={model.WinnerType} ";

                int i = utl.ExecuteNonQueryAffected(cnn, query, null, CommandType.Text);
                return 1;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public List<WinnerPayingModel> GetCarTypeDesc(int SalePlanId, int WinnerType)
        {
            try
            {
                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = $@" select l.car_type_desc CarTypeDesc from lotterywinners l  
                                    where l.saleplan_id={SalePlanId} and l.winner_type2={WinnerType} group by l.car_type_desc";


                var res = utl.GetList<WinnerPayingModel>(cnn, query, null, CommandType.Text);

                return res;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        #endregion

        #region فرم پیگیری شکایت 

        //public string GetTrackingComplaints(string TrackingNumber)
        //{

        //    using (HttpClient client = new HttpClient())
        //    {
        //        var Token = GetToken().ToString();
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + Token);

        //        var response = client.GetAsync($"{complait_ws_url}/api/crm/CustomerRequestFollowUp/" + TrackingNumber).Result;

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var output = response.Content.ReadAsStringAsync().Result;
        //            var model = JsonConvert.DeserializeObject<ComplaintsResponseCityModel>(output);
        //            if (model.result == false)
        //            {
        //                return null;
        //            }
        //            return model.message;
        //        }
        //        else
        //            return null;
        //    }

        //}
        #endregion


        #region فرم ضمیمه فایل شکایت 
        //public object FileComplaint(FileComplaintModel model)
        //{
        //    try
        //    {
        //        if (model.WfNumber == "undefined" || model.NationalID == "undefined")
        //        {
        //            model.WfNumber = "";
        //            model.NationalID = "";

        //        }
        //        if (model.FileNo == "undefined")
        //        {
        //            model.FileNo = "";
        //        }

        //        var Token = GetToken().ToString();
        //        RestClient client = new RestClient(complait_ws_url);
        //        RestRequest request = new RestRequest("/api/crm/AttachDoc", Method.POST);
        //        request.AddHeader("Authorization", "Bearer " + Token);

        //        if (model.Attached_Files == null)
        //        {
        //            request.AlwaysMultipartFormData = true;
        //            request.AddHeader("Content-Type", "multipart/form-data");
        //            for (int i = 0; i <= model.Attached_Files.Length - 1; i++)
        //            {
        //                byte[] data;
        //                using (Stream inputStream = model.Attached_Files[i].InputStream)
        //                {
        //                    MemoryStream memoryStream = inputStream as MemoryStream;
        //                    if (memoryStream == null)
        //                    {
        //                        memoryStream = new MemoryStream();
        //                        inputStream.CopyTo(memoryStream);
        //                        inputStream.Dispose();
        //                    }
        //                    data = memoryStream.ToArray();
        //                }
        //                request.AddFile("attachment", data, "pic2.jpg", model.Attached_Files[i].ContentType);
        //            }
        //        }

        //        request.AddQueryParameter("FileNo", model.FileNo);
        //        request.AddQueryParameter("WfNumber", model.WfNumber);
        //        request.AddQueryParameter("NationalID", model.NationalID);

        //        IRestResponse<ComplaintsResponseModel> response = client.Execute<ComplaintsResponseModel>(request);

        //        if (response.StatusCode == HttpStatusCode.OK)
        //        {
        //            var x = response.Data;
        //            if (x.result == false)
        //            {
        //                return -1;
        //            }
        //            var s = x.message;
        //            return s;
        //        }
        //        else return -1;
        //    }


        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}
        #endregion


        #region ارسال پیامک

        public LotteryWinnersList GetWinnersForSms(WinnersToSendSmsRequest request)
        {
            try
            {
                request.pageno = request.pageno == 0 ? 1 : request.pageno;
                int fromPage = (request.pageno - 1) * request.pagesize + 1;
                int toPage = request.pageno * request.pagesize;

                var cnn = Connection.Instance.CRMApp;
                var utl = new OracleUtility();

                string query = "";
                int salePlanType = 0;
                int deposited_count = 0;

                string depositeds = $@"select 1 from dealer.request_provisional rr
                                            join dealer.car_request_provisional cr on rr.rqst_no=cr.rqst_no
                                            join sale.customer cu on cu.cust_no = rr.cust_no 
                                            where 
                                            cu.national_id=l.national_id and
                                            rr.rqst_date > 14011018 
                                                and (rr.cnfrm = -2 or rr.cnfrm >= 0 )
                                                and exists (select 1 from sale.announce_feature af where af.feature_id =54 and af.is_active=1 and af.annc_row=cr.annc_row)
                                                {(salePlanType == 0 ? " and not exists(select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active = 1 and af.annc_row = cr.annc_row)" :
                                "and exists(select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active = 1 and af.annc_row = cr.annc_row )")}";


                using (var dap_con = new OracleConnection(Connection.Instance.CRMApp))
                {
                    query = $@"select Javani from crm.lotterywinners where saleplan_id={request.SalePlanId} group by Javani";
                    salePlanType = dap_con.ExecuteScalar<int>(query);

                    query = $@"select count(*) from crm.lotterywinners l where saleplan_id={request.SalePlanId} and exists({depositeds})";
                    deposited_count = dap_con.ExecuteScalar<int>(query);

                }

                query = $@"select * from (
                                  select 
                                    SALEPLAN_ID,
                                    NATIONAL_ID,
                                    WINNER_TYPE,
                                    MOBILE mobileno,
                                    FIRSTNAME,
                                    LASTNAME,
                                    FLEXIFIELD1,
                                    VIN,
                                    CAR_TYPE_DESC car,
                                    CAST( COUNT(1) OVER() AS NUMBER(6,0) ) AS TotalCount , RANK() OVER(ORDER BY l.WINN_PK ) AS rnk 
                                from crm.lotterywinners l where l.saleplan_id={request.SalePlanId} and l.winner_type2=0 {(request.sendToNotDeposit ? $@" and not exists({depositeds})" : "")}
                                       
                                ORDER BY l.WINN_PK 
                                ) WHERE  rnk >= :fromRec AND rnk <= :toRec ";

                List<OracleParameter> param = new List<OracleParameter>
                {
                    new OracleParameter {ParameterName=":fromRec" ,Value=fromPage,OracleDbType=OracleDbType.Int16 ,Direction=ParameterDirection.Input},
                    new OracleParameter {ParameterName=":toRec" ,Value=toPage ,OracleDbType=OracleDbType.Int16 ,Direction=ParameterDirection.Input},
                };
                var res = utl.GetList<LotteryWinnersViewModel>(cnn, query, param, CommandType.Text);

                res.ForEach(x => x.Message = request.Message
                .Replace("{flexifield}", x.FLEXIFIELD1)
                .Replace("{CarTypeDesc}", x.car)
                .Replace("{CustomerName}", x.firstname + " " + x.lastname)
                .Replace("{Vin}", x.Vin));
                return new LotteryWinnersList
                {
                    List = res,
                    Total_Count = res[0].TotalCount,
                    depositedCount = deposited_count
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //--------------------------------------------------------------
        public object SendWinnersSms(WinnersToSendSmsRequest model)
        {
            try
            {
                string query = "";
                int salePlanType = 0;

                string depositeds = $@"select 1 from dealer.request_provisional rr
                                            join dealer.car_request_provisional cr on rr.rqst_no=cr.rqst_no
                                            join sale.customer cu on cu.cust_no = rr.cust_no 
                                            where 
                                            cu.national_id=t.national_id and
                                            rr.rqst_date > 14011018 
                                                and (rr.cnfrm = -2 or rr.cnfrm >= 0 )
                                                and exists (select 1 from sale.announce_feature af where af.feature_id =54 and af.is_active=1 and af.annc_row=cr.annc_row)
                                                {(salePlanType == 0 ? " and not exists(select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active = 1 and af.annc_row = cr.annc_row)" :
                                                "and exists(select 1 from sale.announce_feature af where af.feature_id = 40 and af.is_active = 1 and af.annc_row = cr.annc_row )")}";

                using (var dap_con = new OracleConnection(Connection.Instance.CRMApp))
                {
                    query = $@"select Javani from crm.lotterywinners where saleplan_id={model.SalePlanId} group by Javani";
                    salePlanType = dap_con.ExecuteScalar<int>(query);
                }

                query =
                    @"insert into dealer.sms_reservoir (efct_no, rec_type,mobile_numbars,sms_message,SENDED,INS_DATE,flexi_field1)  (
                        select t.saleplan_id,71,t.mobile,
                        replace((replace(replace(:message,'{CustomerName}',t.firstname||' '||t.lastname),'{CarTypeDesc}',t.car_type_desc)),'{flexifield}',t.FLEXIFIELD1),
                        0,sysdate,t.national_id 
                        from lotterywinners t where t.saleplan_id=:saleplan_id  and t.winner_type2=0" + (model.sendToNotDeposit ? $@" and not exists({depositeds}))" : ")");

                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    var cehckDuplicated = connection.ExecuteScalar<int>($"select 1 from dealer.sms_reservoir s where s.efct_no={model.SalePlanId} and s.rec_type=71");
                    if (cehckDuplicated>0)
                        return new
                        {
                            result = false,
                            rowsAffected = 0,
                            message = $"ارسال پیامک برای این طرح قبلا انجام شده است !"
                        };

                    var r = connection.Execute(query,
                        new
                        {
                            saleplan_id = model.SalePlanId,
                            message = model.Message
                        });

                    return new
                    {
                        Message = string.Format("تعداد {0} پیامک ارسال گردید .", r),
                        Result = true,
                    };
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion


        #region پالایش منتخبین(حذف 48 ماه)
        public object RemovePrevBuyFromSaipaOrIKCO(RemoveIKCOSaipaPrevBuyRequest model)
        {
            string date48 = DateTime.Now.AddDays(-model.BuyLimitation).ToPersianDate8().ToString();
            string query = "";
            model.CommitStatus=1;
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    //if (connection.ExecuteScalar<int>($"select 1 from crm.crm_saleplans where BUYHISTORYCONTROL=1 and SALEPLAN_ID={model.SalePlanId}") >= 1)
                    //    return new
                    //    {
                    //        Message = "کنترل خرید برای این طرح قبلا انجام شده است !",
                    //        Result = false,
                    //    };
                    model.CommitStatus=1;
                    if (model.CommitStatus == 0)
                    {
                        query = $@"select count(*) cnt from crm.lotterywinners t
                                   where exists (select 1 from sale.last_nationl_rqst_date_vw i 
                                                 where i.national_id=t.national_id and 
                                                       i.javani={model.SalePlanType} and
                                                       i.last_rqst_date>{date48}) and 
                                          t.saleplan_id={model.SalePlanId} and 
                                          t.winner_type2=0";


                        var n = connection.ExecuteScalar<int>(query);
                        return new
                        {
                            Message = string.Format("تعداد {0} مورد یافت شد آیا از حذف این موارد اطمینان دارید؟ !", n),
                            Result = true,
                        };
                    }
                    else if (model.CommitStatus == 1)
                    {

                        query =
                           $@"UPDATE crm.lotterywinners u
                              SET modified_date = SYSDATE,
                                  winner_type2 = -9,
                                  type_comment = 'خرید از سایپا یا ایران خودرو'
                              WHERE u.saleplan_id = {model.SalePlanId} 
                              AND u.winner_type2 = 0
                              AND EXISTS (select 1 from sale.last_nationl_rqst_date_vw i 
                                                 where i.national_id=u.national_id and 
                                                       {(model.SalePlanType==2 ? "i.farsoodeh=1" : $"i.javani={model.SalePlanType}")} and
                                                       i.last_rqst_date>{date48})";

                        var q = $@"update crm.crm_saleplans set BUYHISTORYCONTROL=1 where SALEPLAN_ID={model.SalePlanId}";
                        connection.Execute(q);

                        var res = connection.Execute(query);

                        return new
                        {
                            Message = $"تعداد {res} رکورد با موفقیت به وضعیت خرید از ایران خودرو یا سایپا تبدیل شدند .",
                            Result = true,
                        };

                    }
                    else
                    {
                        return new
                        {
                            Message = "بروزرسانی لغو شد !",
                            Result = true,
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            throw new NotImplementedException();
        }

        #endregion

        #region بررسی خرید 24 ماه از سایر خودروسازها
        public object CheckCompetitorPurchases(RemoveIKCOSaipaPrevBuyRequest model)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string query = @"
                            update crm.lotterywinners l
                            set l.winner_type2 = -9, l.type_comment = 'خرید 24 ماه', l.modified_date = sysdate
                            where 
                                l.winner_type2 = 0 and
                                l.saleplan_id = :SalePlanId and
                                exists(select 1 from crm.blacklist24 t where t.NATIONALCODE = l.national_id)";

                    // پارامترهای کوئری برای جلوگیری از SQL Injection
                    var parameters = new { SalePlanId = model.SalePlanId };

                    var n = connection.Execute(query, parameters);

                    return new
                    {
                        Message = string.Format("تعداد {0} مورد منتخبین غیر مجاز حذف(بروزرسانی) گردید !", n),
                        Result = true,
                        UpdatedCount = n
                    };
                }

            }
            catch (Exception ex)
            {
                throw;
            }

            throw new NotImplementedException();
        }

        #endregion

        /// <summary>
        /// بروزرسانی منتخبین پالایش شده
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public object UpdateRefinedApplicatnts(RemoveIKCOSaipaPrevBuyRequest model)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string query = @"
                            update crm.lotterywinners l
                            set l.winner_type2 = -9, l.type_comment = 'پلاک زیر 5 سال', l.modified_date = sysdate
                            where 
                                l.saleplan_id = :SalePlanId and
                                exists(select 1 from crm.checknaji t where t.nationalcode = l.national_id and t.pelaklimit5 = 1)";

                    // پارامترهای کوئری برای جلوگیری از SQL Injection
                    var parameters = new { SalePlanId = model.SalePlanId };

                    var n = connection.Execute(query, parameters);

                    return new
                    {
                        Message = string.Format("تعداد {0} مورد منتخبین غیر مجاز حذف(بروزرسانی) گردید !", n),
                        Result = true,
                        UpdatedCount = n
                    };
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<string>> GetNotCheckedApplicants(string saleplan_id)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string query = @"select l.national_id from 
                                     crm.lotterywinners l 
                                     where l.SalePlan_Id=:SalePlanId and l.najistatus=0 ";

                    var parameters = new { SalePlanId = saleplan_id };

                    var list = await connection.QueryAsync<string>(query, parameters);

                    return list;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task CreateSalePlanDetails(SalePlanDetailViewModel model)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string query = @"insert into crm.crm_saleplan_details
                                        (SALEPLAN_ID, ANNC_ROW, CAR_ROW, CRCL_ROW, CAR_TYPE_DESC, ANNC_CAR_ROW, CAR_TYPE)
                                     values
                                        (:SALEPLAN_ID, :ANNC_ROW, :CAR_ROW, :CRCL_ROW, :CAR_TYPE_DESC, :ANNC_CAR_ROW, :CAR_TYPE)";

                    var parameters = new
                    {
                        SALEPLAN_ID = model.SALEPLAN_ID,
                        ANNC_ROW = model.ANNC_ROW,
                        CAR_ROW = model.CAR_ROW,
                        CRCL_ROW = model.CRCL_ROW,
                        CAR_TYPE_DESC = model.CAR_TYPE_DESC,
                        ANNC_CAR_ROW = model.ANNC_CAR_ROW,
                        CAR_TYPE = model.CAR_TYPE,
                    };

                    await connection.QueryAsync(query, parameters);
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int> CreateNewSalePlanFromReserves(NewSalePlanFromReservesModel model)
        {
            try
            {
                int lastSalePlanId = 0;

                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    lastSalePlanId =await connection.ExecuteScalarAsync<int>("select max(saleplan_id) from crm.lotterywinners");
                    lastSalePlanId++;
                    string query = @"update lotterywinners t set   
                                            t.saleplan_Id=:lastSalePlanId,
                                            t.winner_type2=0,
                                            t.annc_car_row=null,
                                            t.annc_row=null,
                                            t.crcl_row=null ,
                                            t.car_row=null,
                                            t.car_type_desc=''
                                        where  
                                               t.saleplan_id=:saleplan_id
                                               and t.car_type=:car_type
                                               and t.rowid in(
                                                        SELECT rowid from (
                                                               Select rowid
                                                               from lotterywinners s
                                                                    where 
                                                                          s.saleplan_id=:saleplan_id and 
                                                                          s.winner_type2=-7
                                                         Order by prority
                                                        )
                                         where ROWNUM<=:applicantCount)";

                    var parameters = new
                    {
                        lastSalePlanId = lastSalePlanId,
                        saleplan_id = model.SalePlanId,
                        car_type=model.car_type,
                        applicantCount=model.ApplicantCount,
                    };

                    var changes=await connection.ExecuteAsync(query, parameters);

                    return lastSalePlanId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<LatestSalePlanViewModel>> GetLatestSalePlans(int saleTotalId)
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string query = $@"select 
                                        saleplan_id salePlanId,
                                        car_type carType,
                                        sum(case when l.winner_type2=-7 then 1 else 0 end) reserveCount,
                                        (case when Javani=0 then 'عادی' when Javani=1 then 'جوانی' when Javani=2 then 'فرسوده' else 'عادی' end) salePlanType
                                      from crm.lotterywinners l
                                      where l.saletotalid={saleTotalId}
                                      group by saleplan_id,car_type,Javani
                                      order by saleplan_id desc";


                   var result= await connection.QueryAsync<LatestSalePlanViewModel>(query);
                    return result.ToList();
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<SaleTotalTypeDetailModel>> GetSalePlanTypes()
        {
            try
            {
                using (var connection = new OracleConnection(Connection.Instance.CRMApp))
                {
                    string query = $@"select 
                                            Id,
                                            d.saletotaldesc 
                                      from crm.saletotaltypedetail d
                                      order by d.Id desc";


                    var result = await connection.QueryAsync<SaleTotalTypeDetailModel>(query);
                    return result.ToList();
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
