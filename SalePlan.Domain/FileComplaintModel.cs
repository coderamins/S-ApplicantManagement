using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApplicantManagement.Domain
{
   public class FileComplaintModel
    {
        public string FileNo { get; set; }
        public string WfNumber { get; set; }
        public string NationalID { get; set; }
        public HttpPostedFileBase[] Attached_Files { get; set; }

    }
}
