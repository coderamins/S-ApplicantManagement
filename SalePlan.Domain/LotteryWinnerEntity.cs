using ApplicantManagement.Domain.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class LotteryWinnerEntity
    {
        public int SALEPLAN_ID { get; set; }
        public string NATIONAL_ID { get; set; }
        public long ANNC_ROW { get; set; }
        public int ANNC_CAR_ROW { get; set; }
        public int CAR_ROW { get; set; }
        public int PROVINCE_ID { get; set; }
        public int CITY_ID { get; set; }
        public int WINNER_TYPE { get; set; }
        public long PRORITY { get; set; }
        public string CAR_TYPE { get; set; }
        public int WINNER_TYPE2 { get; set; }
        public string MOBILE { get; set; }
        public string TRACKING_CODE { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string CAR_TYPE_DESC { get; set; }
        public string CRCL_ROW { get; set; }
        public int JAVANI { get; set; }
        public int SALETOTALID { get; set; } = 8;
        public string INVITATIONDATE { get; set; } =  DateTime.Now.ToPersianDate();
    }
}
