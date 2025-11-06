using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class LotteryWinnersViewModel
    {
        public bool updated;

        public int reserve_capacity { get; set; }

        public dynamic SRL { get; set; }
        public string NATIONAL_ID { get; set; }
        public string mobileno { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public  string Vin { get; set; }
        public string car { get; set; }
        public string FLEXIFIELD1 { get; set; }
        public int car_row { get; set; }
        public decimal Winn_Pk { get; set; }
        public int winner_type { get; set; }
        public int winner_type2 { get; set; }
        public long annc_row { get; set; }
        public long annc_car_row { get; set; }
        public int rownum { get; set; }
        public int prority { get; set; }
        public int saleplan_id { get; set; }
        public int selection_stage { get; set; }
        public int count_to_update { get; set; }
        public object count { get; set; }
        public int disabled_cap { get; set; }
        public int main_capacity { get; set; }
        public int otherCnt { get; set; }
        public long crcl_row { get; set; }
        public int CityId { get; set; }
        public int ProvinceId { get; set; }
        public string Message { get; set; }
        public int TotalCount { get; set; }
        public int javani { get; set; }
        public string tracking_code { get; set; }           
    }

    public class LotteryWinnersList
    {
        public List<LotteryWinnersViewModel> List { get; set; }
        public int sum_main_capacity => List.Sum(l => l.main_capacity);
        public int sum_reserve_capacity => List.Sum(l => l.reserve_capacity);
        public int sum_disabled_cap => List.Sum(l => l.disabled_cap);
        public int sum_other => List.Sum(l => l.otherCnt);
        public int sum_all => sum_main_capacity+ sum_reserve_capacity+sum_disabled_cap+ sum_other;
        public int Total_Count { get; set; }
        public int depositedCount { get; set; }
    }
}
