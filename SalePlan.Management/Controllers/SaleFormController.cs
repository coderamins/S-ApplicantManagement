using RestSharp;
using ApplicantManagement.Domain;
using ApplicantManagement.Management.Helper;
using ApplicantManagement.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ApplicantManagement.Management.Controllers
{
    [Authorize]
    public class SaleFormController : Controller
    {
        private static RestClient client;
        SaleFormRepository rep;

        public SaleFormController()
        {
            rep = new SaleFormRepository();
            client = new RestClient(SiteSet.GetWebApiUrl());
        }

        // GET: SaleForm
        public ActionResult Index()
        {
            return View();
        }

        //-----------------------------------------------

        #region فرم ثبت طرح فروش 
        public ActionResult EnrollSaleplan()
        {
            return View();
        }

        [HttpGet]
        [Route("CheckSaleplan")]
        public JsonResult CheckSaleplan(int SalePlanId)
        {
            return Json(rep.CheckSaleplan(SalePlanId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("TypeSaleplan")]
        public JsonResult TypeSaleplan()
        {
            return Json(rep.TypeSaleplan(), JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //[Route("EnrollSaleplan")]
        //public JsonResult EnrollSaleplan(SalePlanViewModel model)
        //{
        //    return Json(rep.EnrollSaleplan(model));
        //}

        [HttpPost]
        [Route("UpdateSalePlan")]
        public JsonResult UpdateSalePlan(SalePlanViewModel model)
        {
            List<SalePlanExcelViewModel> _list = new List<SalePlanExcelViewModel>();
            return Json(rep.UpdateSalePlan(_list, model));
        }

        #endregion

        //-----------------------------------------------
        #region فرم ارسال شکایت  

        public ActionResult GetComplaints()
        {
            return View();
        }

        // Get Province
        [HttpGet]
        public JsonResult GetProvince()
        {
            var x = rep.GetProvince();
            return Json(rep.GetProvince(), JsonRequestBehavior.AllowGet);
        }

        // Get City
        [HttpGet]
        public JsonResult GetCity(string Province)
        {
            return Json(rep.GetCity(Province), JsonRequestBehavior.AllowGet);
        }

        //Get Complaints
        [HttpPost]
        [Route("PostComplaintsCustomer")]
        public JsonResult PostComplaintsCustomer(ComplaintsCustomerViewModel model)
        {
            var files = HttpContext.Request.Files;
            return Json(rep.PostComplaintsCustomer(model));
        }

        #endregion

        #region فرم پیگیری شکایت  


        public ActionResult TrackingComplaints()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTrackingComplaints(string TrackingNumber)
        {
            return Json(rep.GetTrackingComplaints(TrackingNumber), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region فرم ارسال فایل ضمیمه 
        public ActionResult FileComplaints()
        {
            return View();
        }

        [HttpPost]
        [Route("FileComplaint")]
        public JsonResult FileComplaint(FileComplaintModel model)
        {
            var files = HttpContext.Request.Files;
            return Json(rep.FileComplaint(model));
        }
        #endregion
        //-----------------------------------------------
        #region کنترل فروش 
        public ActionResult SaleControl()
        {
            return View();
        }


        //[HttpGet]
        //public JsonResult GetAnnRow(int SalePlanId)
        //{
        //    return Json(rep.GetAnnRow(SalePlanId), JsonRequestBehavior.AllowGet);
        //}


        //[HttpGet]
        //public JsonResult GetAnnCarRow(int SalePlanId, int annc_row)
        //{
        //    return Json(rep.GetAnnCarRow(SalePlanId, annc_row), JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public JsonResult GetCrclRow(int annc_row, int annc_car_row)
        //{
        //    return Json(rep.GetCrclRow(annc_row, annc_car_row), JsonRequestBehavior.AllowGet);
        //}
        //[HttpGet]
        //public JsonResult GetTypeDesc(int annc_row, int annc_car_row)
        //{
        //    return Json(rep.GetTypeDesc(annc_row, annc_car_row), JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public JsonResult GetStageNoLottry(int SalePlanId)
        {
            return Json(rep.GetStageNoLottry(SalePlanId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetLottryNoStage(int SalePlanId)
        {
            return Json(rep.GetLottryNoStage(SalePlanId), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetDealerCrmNoLottry(int SalePlanId)
        {
            return Json(rep.GetDealerCrmNoLottry(SalePlanId), JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        [MultipleButton(Name = "action", Argument = "StageNoLottryExcelReport")]
        public virtual async Task<FileContentResult> StageNoLottryExcelReport(int SalePlanId)
        {
            var response = rep.GetStageNoLottry(SalePlanId);
            if (response.List.Any())
            {
                var selected = (from t in response.List
                                select new
                                {
                                    t.NATIONALCODE,
                                    t.FIRSTNAME,
                                    t.LASTNAME
                                }).ToList();

                string[,] columns =
                {
                        {"NATIONALCODE","کد ملی" },
                        {"FIRSTNAME","نام" },
                        {"LASTNAME","نام خانوادگی" },

                    };
                byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, "لیست اصلی با سیستم اعلام", false);
                return File(filecontent, ExcelExportHelper.ExcelContentType, "StageNoLottryExcelReport.xlsx");
            }
            return null;
        }

        [HttpPost]
        [MultipleButton(Name = "action", Argument = "LottryNoStageExcelReport")]
        public virtual async Task<FileContentResult> LottryNoStageExcelReport(int SalePlanId)
        {
            var response = rep.GetLottryNoStage(SalePlanId);
            if (response.List.Any())
            {
                var selected = (from t in response.List
                                select new
                                {
                                    t.NATIONAL_ID,
                                    t.FIRSTNAME,
                                    t.LASTNAME
                                }).ToList();

                string[,] columns =
                {
                        {"NATIONAL_ID","کد ملی" },
                        {"FIRSTNAME","نام" },
                        {"LASTNAME","نام خانوادگی" },

                    };
                byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, "لیست اصلی با سیستم اعلام", false);
                return File(filecontent, ExcelExportHelper.ExcelContentType, "LottryNoStageExcelReport.xlsx");
            }
            return null;
        }


        [HttpPost]
        [MultipleButton(Name = "action", Argument = "DealerCrmNoLottryExcelReport")]
        public virtual async Task<FileContentResult> DealerCrmNoLottryExcelReport(int SalePlanId)
        {
            var response = rep.GetDealerCrmNoLottry(SalePlanId);
            if (response.List.Any())
            {
                var selected = (from t in response.List
                                select new
                                {
                                    t.NATIONAL_ID,
                                    t.FIRSTNAME,
                                    t.LASTNAME
                                }).ToList();

                string[,] columns =
                {
                        {"NATIONAL_ID","کد ملی" },
                        {"FIRSTNAME","نام" },
                        {"LASTNAME","نام خانوادگی" },
                };
                byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, "لیست سیستم اعلام با سیستم فروش", false);
                return File(filecontent, ExcelExportHelper.ExcelContentType, "DealerCrmNoLottryExcelReport.xlsx");
            }
            return null;
        }
        #endregion
    }
}