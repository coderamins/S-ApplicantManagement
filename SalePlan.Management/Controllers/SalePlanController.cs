using OfficeOpenXml;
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
using System.IO;
using System.IO.Compression;
using System.Text;
using RabbitMQ.Client;
using SalePlan.Domain;

namespace ApplicantManagement.Management.Controllers
{
    [Authorize]
    public class SalePlanController : Controller
    {
        private readonly ConnectionFactory _factory;

        private static RestClient client;
        SalePlanRepository rep;
        public SalePlanController()
        {
            rep = new SalePlanRepository();
            client = new RestClient(SiteSet.GetWebApiUrl());
        }
        // GET: SalePlan
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DealersCapacity()
        {
            ViewBag.Title = "ظرفیت نمایندگی ها";
            return View();
        }

        /// <summary>
        /// دریافت لیست طرح ها
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetSalePlans")]
        public JsonResult GetSalePlans(SalePlanViewModel model)
        {
            return Json(rep.GetSalePlans(model));
        }

        #region ایجاد جزئیات طرح

        public ActionResult CreateSalePlanDetail()
        {
            return View();
        }

        [HttpPost]
        [Route("CreateSalePlanDetails")]
        public JsonResult CreateSalePlanDetails(SalePlanDetailViewModel model)
        {
            return Json(rep.CreateSalePlanDetails(model));
        }

        #endregion

        public ActionResult LotteryWinnerRegister()
        {
            return View();
        }

        /// <summary>
        /// ثبت لیست منتخبین از دیتابیس آقای عزیزی در دیتابیس crm
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RegisterLotteryWinners")]
        public JsonResult RegisterLotteryWinners(SalePlanViewModel model)
        {
            return Json(rep.InsertLotteryWinners(model));
        }

        /// <summary>
        /// لیست ظرفیت نمایندگی
        /// </summary>
        /// <param name="SalePlanId">کد طرح</param>
        /// <param name="WinnerType">نوع برندگان</param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDealerCapacityList")]
        public JsonResult GetDealerCapacityList(int SalePlanId, int CapacityType)
        {
            return Json(rep.GetDealerCapacityList(SalePlanId, new List<string>(), CapacityType), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetSalePlanInfo")]
        public JsonResult GetSalePlanInfo(int SalePlanId)
        {
            return Json(rep.GetSalePlanInfo(SalePlanId), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// لیست نوع طرح ها
        /// </summary>
        [HttpGet]
        [Route("GetSaleTotalDetails")]
        public JsonResult GetSaleTotalDetails()
        {
            return Json(rep.GetSaleTotalDetails(), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// خروجی اکسل ظرفیت نمایندگی
        /// </summary>
        /// <param name="SalePlanId">کد طرح</param>
        /// <param name="WinnerType">نوع برندگان</param>
        /// <returns></returns>
        [HttpPost]
        [MultipleButton(Name = "action", Argument = "DealerCapacityExcelReport")]
        public virtual async Task<FileContentResult> DealerCapacityExcelReport(
            int SalePlanId, int CapacityType, string SheetTitle, List<string> mergedSalePlans, int capacityPercent = 0)
        {
            if (mergedSalePlans != null)
                for (int i = 0; i < mergedSalePlans.Count(); i++)
                {
                    mergedSalePlans[i] = mergedSalePlans[i].Replace("number:", "");
                }

            var response = rep.GetDealerCapacityList(SalePlanId, mergedSalePlans, CapacityType, true);
            if (response.List.Any())
            {
                if (capacityPercent != 0)
                    response.List.ForEach(c => c.rqty = Math.Round(c.rqty * capacityPercent / 100));

                var selected = (from t in response.List
                                select new
                                {
                                    t.annc_car_row,
                                    t.annc_row,
                                    t.rqty,
                                    t.dlr_no,
                                    crcl_row = t.crcl_row == 0 ? string.Concat(t.annc_row, t.annc_car_row) : t.crcl_row.ToString()
                                }).Distinct().ToList();

                //if (selected.GroupBy(g => new { g.annc_row, g.crcl_row, g.annc_car_row, g.dlr_no }).Any())
                //    throw new Exception("وجود رکوردهای تکراری !");

                string[,] columns =
                {
                        {"annc_row","شماره اطلاعیه" },
                        {"annc_car_row","ردیف اطلاعیه" },
                        {"crcl_row","شماره بخشنامه" },
                        {"dlr_no","کد نمایندگی" },
                        {"rqty","ظرفیت جدید" }
                };


                byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, SheetTitle ?? string.Format("ظرفیت {0} نمایندگی", CapacityType == 0 ? "اصلی" : "رزرو"), false);
                return File(filecontent, ExcelExportHelper.ExcelContentType, $"dealer{SalePlanId}_total2.xlsx");
            }

            return null;
        }

        public ActionResult DealerCapacity()
        {
            ViewBag.Title = "ظرفیت نمایندگی";
            return View();
        }

        public ActionResult LotteryWinners()
        {
            ViewBag.Title = "لیست برندگان";
            return View();
        }

        /// <summary>
        /// دریافت لیست برندگان 
        /// </summary>
        /// <param name="SalePlanId">کد طرح</param>
        /// <param name="WinnerType">نوع برندگان</param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetLotteryWinners")]
        public JsonResult GetLotteryWinners(int SalePlanId, int WinnerType)
        {
            return Json(rep.GetLotteryWinners(SalePlanId, WinnerType), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// دریافت خروجی اکسل لیست برندگان 
        /// </summary>
        /// <param name="SalePlanId">کد طرح</param>
        /// <param name="WinnerType">نوع برندگان</param>
        /// <returns></returns>
        [HttpPost]
        [MultipleButton(Name = "action", Argument = "LotteryWinnersExcelReport")]
        public virtual async Task<FileContentResult> LotteryWinnersExcelReport(
            int SalePlanId, string SheetTitle, int WinnerType)
        {
            var response = rep.GetLotteryWinners(SalePlanId, WinnerType, true);
            if (response.List.Any())
            {
                if (new int[] { 2, 4 }.Contains((int)WinnerType))
                {
                    var selected = (from t in response.List
                                    select new
                                    {
                                        t.SRL,
                                        t.crcl_row,
                                        t.NATIONAL_ID,
                                        //t.annc_row,
                                        //t.annc_car_row,
                                        t.car,
                                        FullName = t.firstname + " " + t.lastname


                                    }).ToList();

                    string[,] columns =
                    {
                        {"FullName","نام و نام خانوادگی مشتری" },
                        {"SRL","شماره پیگیری" },
                        {"crcl_row","شماره بخشنامه" },
                        {"NATIONAL_ID","کد ملی" },
                        {"car","خودرو" }
                    };

                    byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, SheetTitle ?? "لیست منتخبین قرعه کشی", false);
                    return File(filecontent, ExcelExportHelper.ExcelContentType, $"crm{SalePlanId}_total2.xlsx");
                }
                else
                {
                    var selected = (from t in response.List
                                    select new
                                    {
                                        t.SRL,
                                        t.NATIONAL_ID
                                    }).ToList();

                    string[,] columns =
                    {
                        {"SRL","شماره پیگیری" },
                        {"NATIONAL_ID","کد ملی" }
                    };

                    byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, SheetTitle ?? "لیست منتخبین قرعه کشی", false);
                    return File(filecontent, ExcelExportHelper.ExcelContentType, $"mega{SalePlanId}_total2.xlsx");
                }
            }

            return null;
        }

        public ActionResult WinnersNationalId()
        {
            return View();
        }

        /// <summary>
        /// لیست برندگان به تفکیک کد ملی
        /// </summary>
        /// <param name="SalePlanId">کد طرح</param>
        /// <param name="WinnerType">نوع برندگان</param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWinnersNationalId")]
        public JsonResult GetWinnersNationalId(int SalePlanId, int WinnerType)
        {
            return Json(rep.GetWinnersNationalId(SalePlanId, WinnerType), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// خروجی اکسل لیست برندگان به تفکیک کد ملی 
        /// </summary>
        /// <param name="SalePlanId">کد طرح</param>
        /// <param name="WinnerType">نوع برندگان</param>
        /// <returns></returns>
        [HttpPost]
        [MultipleButton(Name = "action", Argument = "WinnersNationalIdExcelReport")]
        public virtual async Task<FileContentResult> WinnersNationalIdExcelReport(int SalePlanId, string SheetTitle, int WinnerType, int PageSize = 20000, int PageNo = 1)
        {
            var response = rep.GetWinnersNationalId(SalePlanId, WinnerType, true);
            if (response.List.Any())
            {
                var selected = (from t in response.List
                                select new
                                {
                                    t.annc_row,
                                    t.annc_car_row,
                                    t.national_id,
                                    crcl_row = t.crcl_row == 0 ? string.Concat(t.annc_row, t.annc_car_row) : t.crcl_row.ToString()
                                }).Distinct().ToList();

                string[,] columns =
                {
                        {"annc_row","شماره اطلاعیه" },
                        {"annc_car_row","ردیف اطلاعیه" },
                        {"crcl_row","شماره بخشنامه" },
                        {"national_id","کد ملی" }
                        //{"prority","اولویت" }
                };

                byte[] filecontent = ExcelExportHelper.ExportExcel(selected, columns, SheetTitle ?? ("لیست منتخبین" + (WinnerType == 0 ? "اصلی" : "رزرو")), false);
                return File(filecontent, ExcelExportHelper.ExcelContentType, $"national{SalePlanId}_total2_.xlsx");
            }

            return null;
        }


        /// <summary>
        /// خروجی اکسل لیست برندگان به تفکیک کد ملی 
        /// </summary>
        [HttpPost]
        [MultipleButton(Name = "action", Argument = "WinnersByNationalIdBrokenExcelReport")]
        public virtual async Task<FileContentResult> WinnersByNationalIdBrokenExcelReport(int SalePlanId, string SheetTitle, int WinnerType, int CountPerExcel = 20000)
        {
            var response = rep.GetWinnersNationalId(SalePlanId, WinnerType, true);

            var selected = (from t in response.List
                            select new
                            {
                                t.annc_row,
                                t.annc_car_row,
                                t.national_id,
                                crcl_row = t.crcl_row == 0 ? string.Concat(t.annc_row, t.annc_car_row) : t.crcl_row.ToString()
                            }).ToList();

            string[,] columns =
            {
                {"annc_row","شماره اطلاعیه" },
                {"annc_car_row","ردیف اطلاعیه" },
                {"crcl_row","شماره بخشنامه" },
                {"national_id","کد ملی" }
             };

            var dividedData = selected.Select((item, index) => new { Index = index, Item = item })
                              .GroupBy(x => x.Index / CountPerExcel)
                              .Select(g => g.Select(x => x.Item).ToList())
                              .ToList();

            // ایجاد فایل های اکسل جداگانه
            var excelFiles = new List<byte[]>();
            foreach (var pageData in dividedData)
            {
                var fileName = $"national{SalePlanId}_page{excelFiles.Count + 1}.xlsx";
                var fileContent = ExcelExportHelper.ExportExcel(pageData, columns, SheetTitle, false);
                excelFiles.Add(fileContent);
            }

            // فشرده سازی فایل های اکسل در یک فایل زیپ
            using (var memoryStream = new MemoryStream())
            {
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    for (int i = 0; i < excelFiles.Count; i++)
                    {
                        var entry = zipArchive.CreateEntry($"File{i + 1}.xlsx");
                        using (var entryStream = entry.Open())
                        {
                            entryStream.Write(excelFiles[i], 0, excelFiles[i].Length);
                        }
                    }
                }

                return File(memoryStream.ToArray(), "application/zip", "winners.zip");
            }
        }


        public ActionResult UpdateSalePlanWinners()
        {
            ViewBag.Title = "بروزرسانی جدول برندگان";
            return View();
        }

        /// <summary>
        /// بروزرسانی اطلاعیه و ردیف اطلاعیه (معرفی همه برندگان)
        /// </summary>
        [HttpPost]
        [Route("UpdateWinnersByAnncCarRow")]
        public JsonResult UpdateWinnersByAnncCarRow(int SalePlanId, int RezervCapBase)
        {
            return Json(rep.UpdateWinnersByAnncCarRow(SalePlanId, RezervCapBase));
        }

        /// <summary>
        /// دریافت لیست برندگان به تفکیک wintype2
        /// </summary>
        /// <param name="SalePlanId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSalePlanStatistics")]
        public JsonResult GetSalePlanStatistics(int SalePlanId)
        {
            return Json(rep.GetSalePlanStatistics(SalePlanId), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// بروزرسانی نهایی جهت معرفی به پرداخت جدید
        /// </summary>
        [HttpPost]
        [Route("FinalUpdateWinnersToPayment")]
        public JsonResult FinalUpdateWinnersToPayment(int SalePlanId)
        {
            return Json(rep.UpdateLotteryByPayers(SalePlanId));
        }

        public ActionResult ImportDealerExcel()
        {
            return View();
        }


        [HttpPost]
        [Route("UploadDealerCapacity")]
        public JsonResult UploadDealerCapacity(DealerCapacityViewModel model)
        {
            try
            {
                HttpPostedFileBase file = model.ExcelFile[0];
                List<DealerCapacityViewModel> _list = new List<DealerCapacityViewModel>();

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(file.InputStream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int col = 1;
                    if (worksheet.Cells[2, 5].Value != null)
                    {
                        for (int row = 2; worksheet.Cells[row, col].Value != null; row++)
                        {
                            _list.Add(new DealerCapacityViewModel
                            {
                                annc_row = Convert.ToInt64(worksheet.Cells[row, 1].Value),
                                annc_car_row = Convert.ToInt64(worksheet.Cells[row, 2].Value),
                                crcl_row = Convert.ToInt64(worksheet.Cells[row, 3].Value),
                                dealer_no = Convert.ToDecimal(worksheet.Cells[row, 4].Value),
                                capacity = Convert.ToDecimal(worksheet.Cells[row, 5].Value),
                            });
                        }
                    }
                    else
                    {
                        for (int row = 2; worksheet.Cells[row, col].Value != null; row++)
                        {
                            _list.Add(new DealerCapacityViewModel
                            {
                                annc_row = Convert.ToInt64(worksheet.Cells[row, 1].Value),
                                annc_car_row = Convert.ToInt64(worksheet.Cells[row, 2].Value),
                                dealer_no = Convert.ToDecimal(worksheet.Cells[row, 3].Value),
                                capacity = Convert.ToDecimal(worksheet.Cells[row, 4].Value),
                                crcl_row = 0
                            });
                        }
                    }
                }

                model.saleplan_id = Convert.ToInt32(Request.Form["saleplan_id"].ToString());
                model.capacity_type = Convert.ToInt32(Request.Form["capacity_type"].ToString());
                model.isException = Convert.ToInt32(Request.Form["isException"]);

                return Json(rep.UploadDealerCapacity(_list, model), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public ActionResult UploadPayers()
        {
            return View();
        }

        /// <summary>
        /// بارگذاری فایل لیست پرداخت کننده ها
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadPayers")]
        public JsonResult UploadPayers(PayersListViewModel model)
        {
            try
            {
                HttpPostedFileBase file = model.ExcelFile[0];
                List<PayersListViewModel> _list = new List<PayersListViewModel>();

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(file.InputStream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int col = 1;
                    for (int row = 2; worksheet.Cells[row, col].Value != null; row++)
                    {
                        _list.Add(new PayersListViewModel
                        {
                            NationalCode = worksheet.Cells[row, 1].Value.ToString(),
                            Mobile = worksheet.Cells[row, 2].Value.ToString(),
                            City_Code = Convert.ToInt64(worksheet.Cells[row, 3].Value),
                            City = worksheet.Cells[row, 4].Value.ToString(),
                            ProvinceID = Convert.ToInt32(worksheet.Cells[row, 5].Value),
                            Province = worksheet.Cells[row, 6].Value.ToString(),
                            Crcl_Row = worksheet.Cells[row, 7].Value.ToString(),
                            AnnounceRow = Convert.ToInt64(worksheet.Cells[row, 8].Value),
                            code = Convert.ToInt64(worksheet.Cells[row, 9].Value),
                            CarRow = Convert.ToInt32(worksheet.Cells[row, 10].Value),
                            WinnerType = worksheet.Cells[row, 11].Value.ToString(),
                        });
                    }
                }

                model.saleplan_id = Convert.ToInt32(Request.Form["saleplan_id"].ToString());

                return Json(rep.UploadPayers(_list, model), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        //-----------------------------------------------

        #region بارگذاری لیست جوانی و ایجاد طرح جدید
        public ActionResult UploadJavaniApplicants()
        {
            return View();
        }

        [HttpPost]
        [Route("UploadPayers")]
        public JsonResult UploadJavaniApplicants(PayersListViewModel model)
        {
            try
            {
                HttpPostedFileBase file = model.ExcelFile[0];
                //HttpPostedFileBase confirmed_file = model.ExcelFile[0];
                List<LotteryWinnerEntity> _list = new List<LotteryWinnerEntity>();

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                List<string> validNationials = new List<string>();
                List<ValidNationals> valids = new List<ValidNationals>();
                using (var package = new ExcelPackage(file.InputStream))
                {
                    int col = 1;
                    int r = 0;

                    if (package.Workbook.Worksheets.Count > 1)
                    {
                        ExcelWorksheet valid_worksheet = package.Workbook.Worksheets[1];
                        for (int row = 2; valid_worksheet.Cells[row, col].Value != null; row++)
                        {
                            string n = valid_worksheet.Cells[row, 1].Value.ToString();
                            string car = valid_worksheet.Cells[row, 2].Value.ToString();
                            valids.Add(new ValidNationals { NationalId = n, CarName = car });

                            validNationials.Add(n.PadLeft(10, '0'));
                        }
                    }

                    ExcelWorksheet worksheet = package.Workbook.Worksheets[model.SheetNo];
                    for (int row = 2; worksheet.Cells[row, col].Value != null; row++)
                    {
                        string n = worksheet.Cells[row, 1].Value.ToString();
                        string car = worksheet.Cells[row, 1].Value.ToString();
                        if (validNationials.Count > 0 && !validNationials.Contains(n))
                            //if(!valids.Any(x=>x.NationalId==n && car.Contains(x.CarName)))
                            continue;

                        _list.Add(new LotteryWinnerEntity
                        {
                            NATIONAL_ID = worksheet.Cells[row, 1].Value.ToString(),
                            FIRSTNAME = worksheet.Cells[row, 2].Value.ToString(),
                            LASTNAME = worksheet.Cells[row, 3].Value.ToString(),
                            MOBILE = worksheet.Cells[row, 4].Value.ToString(),
                            PROVINCE_ID = Convert.ToInt32(worksheet.Cells[row, 5].Value),
                            CITY_ID = Convert.ToInt32(worksheet.Cells[row, 6].Value),
                            CAR_TYPE = worksheet.Cells[row, 10].Value.ToString(),
                            TRACKING_CODE = worksheet.Cells[row, 11].Value.ToString(),
                            JAVANI = Convert.ToInt32(worksheet.Cells[row, 12].Value),
                            WINNER_TYPE2 = 0,
                        });
                    }
                }

                return Json(rep.UploadJavaniApplicants(_list),
                    JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        #endregion

        //#region بررسی اطلاعات خودروهای فرسوده
        //[HttpPost]
        //public async Task<JsonResult> CheckFarsoodehInfo(int SalePlanId)
        //{
        //    return Json(await rep.CheckFarsoodehInfo(SalePlanId));
        //}
        //#endregion

        public ActionResult UploadSalePlan()
        {
            return View();
        }

        //-----------------------------------------------
        #region  فرم برندگان در حال پرداخت 
        public ActionResult WinnerPaying()
        {
            return View();
        }

        [HttpGet]
        [Route("GetAnncCarRow")]
        public JsonResult GetAnncCarRow1(int SalePlanId, string cartypedesc)
        {
            return Json(rep.GetAnncCarRow(SalePlanId, cartypedesc), JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        [Route("UpdateData")]
        public JsonResult UpdateData(WinnerPayingModel model)
        {
            return Json(rep.UpdateData(model));
        }


        [HttpGet]
        [Route("GetCarTypeDesc")]
        public JsonResult GetCarTypeDesc(int SalePlanId, int WinnerType)
        {
            return Json(rep.GetCarTypeDesc(SalePlanId, WinnerType), JsonRequestBehavior.AllowGet);
        }
        #endregion

        //-----------------------------------------------

        #region فرم ثبت طرح فروش 
        public ActionResult EnrollSaleplan()
        {
            return View();
        }

        //[HttpGet]
        //[Route("CheckSaleplan")]
        //public JsonResult CheckSaleplan(int SalePlanId)
        //{
        //    return Json(rep.CheckSaleplan(SalePlanId), JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //[Route("TypeSaleplan")]
        //public JsonResult TypeSaleplan()
        //{
        //    return Json(rep.TypeSaleplan(), JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //[Route("EnrollSaleplan")]
        //public JsonResult EnrollSaleplan(SalePlanViewModel model)
        //{
        //    return Json(rep.EnrollSaleplan(model));
        //}

        //[HttpPost]
        //[Route("UpdateSalePlan")]
        //public JsonResult UpdateSalePlan(SalePlanViewModel model)
        //{
        //    List<SalePlanExcelViewModel> _list = new List<SalePlanExcelViewModel>();
        //    return Json(rep.UpdateSalePlan(_list, model));
        //}

        #endregion


        //-----------------------------------------------
        #region فرم ارسال شکایت  

        public ActionResult GetComplaints()
        {
            return View();
        }

        // Get Province
        //[HttpGet]
        //public JsonResult GetProvince()
        //{
        //    return Json(rep.GetProvince(), JsonRequestBehavior.AllowGet);
        //}

        // Get City
        //[HttpGet]
        //public JsonResult GetCity(string Province)
        //{
        //    return Json(rep.GetCity(Province), JsonRequestBehavior.AllowGet);
        //}

        //Get Complaints
        //[HttpPost]
        //[Route("PostComplaintsCustomer")]
        //public JsonResult PostComplaintsCustomer(ComplaintsCustomerViewModel model)
        //{
        //    var files = HttpContext.Request.Files;
        //    return Json(rep.PostComplaintsCustomer(model));
        //}

        #endregion

        #region فرم پیگیری شکایت  


        public ActionResult TrackingComplaints()
        {
            return View();
        }

        //[HttpGet]
        //public JsonResult GetTrackingComplaints(string TrackingNumber)
        //{
        //    return Json(rep.GetTrackingComplaints(TrackingNumber), JsonRequestBehavior.AllowGet);
        //}

        #endregion

        #region فرم ارسال فایل ضمیمه 
        //public ActionResult FileComplaints()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[Route("FileComplaint")]
        //public JsonResult FileComplaint(FileComplaintModel model)
        //{
        //    var files = HttpContext.Request.Files;
        //    return Json(rep.FileComplaint(model));
        //}
        #endregion

        #region ارسال پیامک به برندگان
        public ActionResult WinnersSendSms()
        {
            ViewBag.Title = "ارسال پیامک به برندگان";
            return View();
        }

        [HttpPost]
        [Route("GetWinnersForSms")]
        public JsonResult GetWinnersForSms(WinnersToSendSmsRequest request)
        {
            return Json(rep.GetWinnersForSms(request));
        }


        [HttpPost]
        [Route("SendWinnersSms")]
        public JsonResult SendWinnersSms(WinnersToSendSmsRequest model)
        {
            return Json(rep.SendWinnersSms(model));
        }

        #endregion


        #region پالایش لیست منتخبین
        public ActionResult RefinementWinners()
        {
            return View();
        }

        public ActionResult UpdateLotteryWinnerInformation()
        {
            return View();
        }

        #endregion

        [HttpGet]
        [Route("GetSalePlanCarTypes")]
        public JsonResult GetSalePlanCarTypes(int SalePlanId = 0)
        {
            return Json(rep.GetSalePlanCarTypes(SalePlanId), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetAnncCarRow")]
        public JsonResult GetAnncCarRow(long annc_row = 0)
        {
            return Json(rep.GetAnncCarRow(annc_row), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetCRCLRow")]
        public JsonResult GetCRCLRow(long annc_row = 0, int annc_car_row = 0)
        {
            return Json(rep.GetCRCLRow(annc_row, annc_car_row), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetCarTypeName")]
        public JsonResult GetCarTypeName(long annc_row = 0, int annc_car_row = 0)
        {
            return Json(rep.GetCarTypeName(annc_row, annc_car_row), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetSalePlanLimitationStatus")]
        public JsonResult GetSalePlanLimitationStatus(long SalePlanId)
        {
            return Json(rep.GetSalePlanLimitationStatus(SalePlanId), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Route("UpdateLotteryWinInfo")]
        public JsonResult UpdateLotteryWinInfo(UpdateLotteryWinInfoRequest model)
        {
            try
            {
                if (model.updateType==2)
                    return Json(rep.UpdateLotteryWinInfo(model));
                else
                    return Json(rep.UpdateAnncCarRow(model));
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public ActionResult CheckCompetitorPurchases()
        {
            return View();
        }


        [HttpPost]
        [Route("CheckCompetitorPurchases")]
        public JsonResult CheckCompetitorPurchases(RemoveIKCOSaipaPrevBuyRequest model)
        {
            try
            {
                return Json(rep.CheckCompetitorPurchases(model));
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public ActionResult UpdateRefinedApplicatnts()
        {
            return View();
        }

        [HttpPost]
        [Route("UpdateRefinedApplicatnts")]
        public JsonResult UpdateRefinedApplicatnts(RemoveIKCOSaipaPrevBuyRequest model)
        {
            try
            {
                return Json(rep.UpdateRefinedApplicatnts(model));
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpPost]
        [Route("UpdateLotteryWinInfo")]
        public JsonResult RemovePrevBuyFromSaipaOrIKCO(RemoveIKCOSaipaPrevBuyRequest model)
        {
            try
            {
                return Json(rep.RemovePrevBuyFromSaipaOrIKCO(model));
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        #region ثبت لیست منتخبین از ایران فاوا
        public ActionResult IranFavaRegisterEnrollmentApplicants()
        {
            return View();
        }

        [HttpPost]
        [Route("IRFavaRegisterEnrollmentApplicantsInfo")]
        public async Task<JsonResult> IRFavaRegisterEnrollmentApplicantsInfo(string salePlanId, int salePlanType)
        {
            var rep = new SaleFormRepository();
            IranFavaResponse<object> result = await rep.IRFavaRegisterEnrollmentApplicantsInfo(salePlanId, salePlanType);

            return Json(result);
        }

        [HttpPost]
        [Route("CreateNewSalePlanByIranFavaSalePlan")]
        public JsonResult CreateNewSalePlanByIranFavaSalePlan(int salePlanId)
        {
            try
            {
                SaleFormRepository repo = new SaleFormRepository();

                return Json(repo.CreateNewSalePlanByIranFavaSalePlan(salePlanId));
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion


        #region پالایش پلاک و گواهینامه منتخبین از سرویس ناجی
        public ActionResult CheckNajiStatus()
        {
            return View();
        }

        [HttpPost]
        [Route("UpdateApplicantsnajiStatus")]
        public async Task<JsonResult> UpdateApplicantsnajiStatus(int salePlanId)
        {
            var rep = new NajiRepository();
            var result = await rep.UpdateApplicantsNajiStatus(salePlanId);

            return Json(result.Data);
        }
        #endregion


        #region ایجاد لیست فراخوان جدید
        public ActionResult CreateApplicantEvocation()
        {
            return View();
        }

        [HttpPost]
        [Route("InsertSelectedApplicants")]
        public JsonResult InsertSelectedApplicants(CreateNewApplicantsModel model)
        {
            try
            {
                return Json(rep.InsertSelectedApplicants(model));
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpGet]
        [Route("GetDeliverDates")]
        public JsonResult GetDeliverDates()
        {
            return Json(rep.GetDeliverDates(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetRegisteredCarTypes")]
        public JsonResult GetRegisteredCarTypes(string priority, int javani = -1, int callType = -1, string totaltypes = "-1")
        {
            return Json(rep.GetRegisteredCarTypes(priority, javani, callType, totaltypes), JsonRequestBehavior.AllowGet);
        }

        #endregion


        #region ایجاد طرح و لیست جدید منتخبین از محل رزروها
        public ActionResult NewSalePlanFromReserves()
        {
            return View();
        }

        [HttpGet]
        [Route("Get")]
        public JsonResult GetSalePlanTypes()
        {
            return Json(rep.GetSalePlanTypes(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("GetLatestSalePlans")]
        public JsonResult GetLatestSalePlans(int saleTotalId)
        {
            return Json(rep.GetLatestSalePlans(saleTotalId), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        [Route("GetSalePlanReservesInfo")]
        public JsonResult GetSalePlanReservesInfo(int SalePlanId, string carType)
        {
            return Json(rep.GetSalePlanReservesInfo(SalePlanId, carType), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Route("CreateNewSalePlanFromReserves")]
        public JsonResult CreateNewSalePlanFromReserves(NewSalePlanFromReservesModel model)
        {
            try
            {
                return Json(rep.CreateNewSalePlanFromReserves(model));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion




        //    #region پالایش ناجی منتخبین
        //    public ActionResult NajiRefinement()
        //    {
        //        return View();
        //    }

        //    [HttpPost]
        //    [Route("StartNajiCheck")]
        //    public async Task<JsonResult> StartNajiCheck(string saleplan_id)
        //    {
        //        using var connection =await _factory.CreateConnectionAsync();
        //        using var channel =await connection.CreateChannelAsync();

        //        await channel.QueueDeclareAsync(queue: "naji_queue", durable: true, exclusive: false, autoDelete: false, arguments: null);

        //        var national_list = await rep.GetNotCheckedApplicants(saleplan_id);

        //        foreach (var nat in national_list)
        //        {
        //            var message = $"{{\"NATIONALCODE\":\"{nat}\"}}";
        //            var body = Encoding.UTF8.GetBytes(message);

        //            await channel.BasicPublishAsync(exchange: "", routingKey: "naji_queue", body: body);
        //        }

        //        return Json(new { Message = $"تعداد {national_list.Count()} کد ملی جهت بررسی پلاک زیر 5 سال به صف بررسی اضافه شدند ." });
        //    }

        //    #endregion





    }
}