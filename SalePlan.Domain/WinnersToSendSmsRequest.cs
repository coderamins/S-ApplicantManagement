using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class WinnersToSendSmsRequest
    {
        public int SalePlanId { get; set; }
        public int Winnertype { get; set; }
        public int WinSmsStep { get; set; }
        public int pagesize { get; set; }
        public int pageno { get; set; }
        public int smsStepType { get; set; }
        public string Message { get; set; }
        public bool sendToNotDeposit { get; set; }
    }
}
