using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.Model.CBPSModule
{
    public class BPS_BillSummery
    {
       

        public string BillTrackingNo { get; set; }
        public string CompanyCode { get; set; }
        public string InvPartyCode { get; set; }
        public string Remarks { get; set; }
        public string PONo { get; set; }
        public decimal InvoiceAmt { get; set; }
        public string InvoiceDate { get; set; }
        public string BillSubmitDate { get; set; }
        public string InvoiceNo { get; set; }
        public string Status { get; set; }

        public string totalPages { get; set; }
        public decimal InvoiceAmtTotal { get; set; }
    }
}
