using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ApplicantManagement.Domain.Helper
{
    public static class PersianDateExtension
    {
        public static string GetPersianDateTimeStrFrm(DateTime date)
        {
            var persianDateTime = "";

            var p = new PersianCalendar();
            var year = p.GetYear(date).ToString();
            var month = (p.GetMonth(date) < 10) ? "0" + p.GetMonth(date) : p.GetMonth(date).ToString();
            var day = (p.GetDayOfMonth(date) < 10) ? "0" + p.GetDayOfMonth(date) : p.GetDayOfMonth(date).ToString();

            persianDateTime = year + "/" + month + "/" + day;

            var minutes = (p.GetMinute(date) < 10) ? "0" + p.GetMinute(date) : p.GetMinute(date).ToString();
            var hours = (p.GetHour(date) < 10) ? "0" + p.GetHour(date) : p.GetHour(date).ToString();

            persianDateTime += "-" + hours + ":" + minutes;
            return persianDateTime;
        }

        public static string GetPersianDateTimeStrFaFrm(DateTime date)
        {
            return PersianFormat.En2Fa(GetPersianDateTimeStrFrm(date));
        }

        public static string GetPersianDateTimeStringFormat(long date) // date is 12 digits number : 8 digits for date, 4 digits for time
        {
            var str = date.ToString();
            if (string.IsNullOrEmpty(str) || str.Equals("0") || str.Length != 12) return string.Empty;

            var persianDateTime = "";
            var year = str.Substring(0, 4);
            var month = str.Substring(4, 2);
            var day = str.Substring(6, 2);

            persianDateTime = year + "/" + month + "/" + day;

            var hours = str.Substring(8, 2);
            var minutes = str.Substring(10, 2);

            persianDateTime += " - " + hours + ":" + minutes;

            return persianDateTime;
        }

        public static string GetPersianDateStrFrm(long date) // date is 8 digits number for date
        {
            var str = date.ToString();
            if (string.IsNullOrEmpty(str) || str.Equals("0") || str.Length != 8) return string.Empty;

            var persianDateTime = "";
            var year = str.Substring(0, 4);
            var month = str.Substring(4, 2);
            var day = str.Substring(6, 2);

            persianDateTime = year + "/" + month + "/" + day;

            return persianDateTime;
        }

        public static string GetPersianDateStrFaFrm(long date) // date is 8 digits number for date
        {
            return PersianFormat.En2Fa(GetPersianDateStrFrm(date));
        }

        public static long GetPersianDateTimeLongFormat(DateTime date)
        {
            var str = GetPersianDateTimeStrFaFrm(date);
            str = str.Replace("/", "");
            str = str.Replace(":", "");
            str = str.Replace(" ", "");

            return long.Parse(str);
        }

        public static long GetPersianDateLongFormat(DateTime date)
        {
            var str = GetPersianDateTimeStrFaFrm(date);
            str = str.Replace("/", "");
            return long.Parse(str.Substring(0, 8));
        }

        public static String ToPersianDate(this DateTime dateTime)
        {
            if (dateTime.Year < 623) return string.Empty;

            var persianCalendar = new PersianCalendar();
            return string.Format("{0}/{1:00}/{2:00}", persianCalendar.GetYear(dateTime), persianCalendar.GetMonth(dateTime), persianCalendar.GetDayOfMonth(dateTime));
        }

        public static String ToPersianDateTime(this DateTime dateTime)
        {
            if (dateTime.Year < 623) return string.Empty;

            var persianCalendar = new PersianCalendar();
            return string.Format("{0}/{1:00}/{2:00} ساعت {3:00}:{4:00}", persianCalendar.GetYear(dateTime), persianCalendar.GetMonth(dateTime), persianCalendar.GetDayOfMonth(dateTime), persianCalendar.GetHour(dateTime), persianCalendar.GetMinute(dateTime));
        }
        public static String ToPersianTime(this DateTime dateTime)
        {
            var persianCalendar = new PersianCalendar();
            return string.Format("ساعت {0:00}:{1:00}", persianCalendar.GetHour(dateTime), persianCalendar.GetMinute(dateTime));
        }

        public static DateTime? ToDateTime(long date) // date is 12 digits number : 8 digits for date, 4 digits for time
        {
            var str = date.ToString();
            if (string.IsNullOrEmpty(str) || str.Equals("0") || str.Length != 12) return null;

            var year = str.Substring(0, 4);
            var month = str.Substring(4, 2);
            var day = str.Substring(6, 2);

            var hours = str.Substring(8, 2);
            var minutes = str.Substring(10, 2);

            return ToDateTime(year + "/" + month + "/" + day, hours + ":" + minutes);
        }

        public static DateTime ToDateTime(this string objDate, string time = "00:00")
        {
            if (string.IsNullOrEmpty(objDate))
            {
                return DateTime.MinValue;
            }

            int year, month, day;
            var persianCalendar = new PersianCalendar();
            var date = objDate;
            if (Regex.IsMatch(date, @"^((0?[1-9]|[12][0-9]|3[01])[- /.](0?[1-9]|1[012])[- /.](13|14)?\d{2})|((13|14)\d{2}[- /.](0?[1-9]|1[012])[- /.](0?[1-9]|[12][0-9]|3[01]))$"))
            {
                var match = Regex.Match(date, @"^((0?[1-9]|[12][0-9]|3[01])[- /.](0?[1-9]|1[012])[- /.]((13|14)?\d{2}))|(((13|14)\d{2})[- /.](0?[1-9]|1[012])[- /.](0?[1-9]|[12][0-9]|3[01]))$");
                if (match.Groups[1].Success)
                {
                    day = Convert.ToInt32(match.Groups[2].Value);
                    month = Convert.ToInt32(match.Groups[3].Value);
                    year = Convert.ToInt32(match.Groups[5].Success ? match.Groups[4].Value : string.Format("{0:00}{1:00}", persianCalendar.GetYear(DateTime.Now) / 100, match.Groups[4].Value));
                }
                else
                {
                    day = Convert.ToInt32(match.Groups[10].Value);
                    month = Convert.ToInt32(match.Groups[9].Value);
                    year = Convert.ToInt32(match.Groups[7].Value);
                }
            }
            else
            {
                throw new Exception("Invalid Date Expression");
            }
            return persianCalendar.ToDateTime(year, month, day, hour: Convert.ToInt16(time.Substring(0, 2)), minute: Convert.ToInt16(time.Substring(3, 2)), second: 0, millisecond: 0);
        }

        public static int ToPersianDate8(this DateTime dateTime)
        {
            var pDate = dateTime.ToPersianDate();
            var noSlash = pDate.Replace("/", "");
            var res = 0;
            int.TryParse(noSlash, out res);
            return res;
        }

        public static bool IsValidPersianDate(this string objDate)
        {
            if
                (Regex.IsMatch(objDate,
                               @"^((0?[1-9]|[12][0-9]|3[01])[- /.](0?[1-9]|1[012])[- /.](13|14)?\d{2})|((13|14)\d{2}[- /.](0?[1-9]|1[012])[- /.](0?[1-9]|[12][0-9]|3[01]))$"))
            {
                if (!(Convert.ToInt16(objDate.Substring(8, 2)) >= 1) |
                    !(Convert.ToInt16(objDate.Substring(8, 2)) <= 31) |
                    !(Convert.ToInt16(objDate.Substring(5, 2)) >= 1) |
                    !(Convert.ToInt16(objDate.Substring(5, 2)) <= 12) |
                    !(Convert.ToInt16(objDate.Substring(0, 4)) <= 1400) |
                    !(Convert.ToInt16(objDate.Substring(0, 4)) >= 1300))
                    return false;
                return true;
            }
            return false;
        }

        public static string PersianToEnglish(this string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            input = input.Replace("۰", "0");
            input = input.Replace("۱", "1");
            input = input.Replace("۲", "2");
            input = input.Replace("۳", "3");
            input = input.Replace("۴", "4");
            input = input.Replace("۵", "5");
            input = input.Replace("۶", "6");
            input = input.Replace("۷", "7");
            input = input.Replace("۸", "8");
            input = input.Replace("۹", "9");
            return input;
        }

        //public static List<SelectListItem> GetPersianMonths()
        //{
        //    return new List<SelectListItem>
        //        {
        //            new SelectListItem{Text = "فروردين",Value = "1"},
        //            new SelectListItem{Text = "ارديبهشت",Value = "2"},
        //            new SelectListItem{Text = "خرداد",Value = "3"},
        //            new SelectListItem{Text = "تير",Value = "4"},
        //            new SelectListItem{Text = "مرداد",Value = "5"},
        //            new SelectListItem{Text = "شهريور",Value = "6"},
        //            new SelectListItem{Text = "مهر",Value = "7"},
        //            new SelectListItem{Text = "آبان",Value = "8"},
        //            new SelectListItem{Text = "آذر",Value = "9"},
        //            new SelectListItem{Text = "دي",Value = "10"},
        //            new SelectListItem{Text = "بهمن",Value = "11"},
        //            new SelectListItem{Text = "اسفند",Value = "12"}
        //        };
        //}


        #region محاسبه ی اختلاف زمان رخدادی در گذشته با زمان فعلی به فارسی

        const int SECOND = 1;
        const int MINUTE = 60 * SECOND;
        const int HOUR = 60 * MINUTE;
        const int DAY = 24 * HOUR;
        const int MONTH = 30 * DAY;
        public static string RelativeTimeCalculator(this DateTime dateTime)
        {
            var ts = new TimeSpan(DateTime.Now.Ticks - dateTime.Ticks);
            double delta = Math.Abs(ts.TotalSeconds);
            if (delta < 1 * MINUTE)
            {
                return ts.Seconds == 1 ? "لحظه ای قبل" : ts.Seconds + " ثانیه قبل";
            }
            if (delta < 2 * MINUTE)
            {
                return "یک دقیقه قبل";
            }
            if (delta < 45 * MINUTE)
            {
                return PersianFormat.En2Fa(ts.Minutes + " دقیقه قبل");
            }
            if (delta < 90 * MINUTE)
            {
                return "یک ساعت قبل";
            }
            if (delta < 24 * HOUR)
            {
                return PersianFormat.En2Fa(ts.Hours + " ساعت قبل");
            }
            if (delta < 48 * HOUR)
            {
                return "دیروز";
            }
            if (delta < 30 * DAY)
            {
                return PersianFormat.En2Fa(ts.Days + " روز قبل");
            }
            if (delta < 12 * MONTH)
            {
                int months = Convert.ToInt32(Math.Floor((double)ts.Days / 30));
                return months <= 1 ? "یک ماه قبل" : months + " ماه قبل";
            }
            int years = Convert.ToInt32(Math.Floor((double)ts.Days / 365));
            return years <= 1 ? "یک سال قبل" : years + " سال قبل";
        }
        #endregion


    }
}
