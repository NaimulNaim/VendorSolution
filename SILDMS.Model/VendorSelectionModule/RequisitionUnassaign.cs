using SILDMS.Model.CBPSModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.Model.VendorSelectionModule
{
    public class RequisitionUnassaign
    {
        public string TotalSCM { get; set; }
        public string TotalSCMCHQ { get; set; }
        public string TotalSCMDU { get; set; }
        public string TotalSCMPU { get; set; }
        public string TotalTSD { get; set; }
        public string TotalTSDCHQ { get; set; }
        public string TotalTSDDU { get; set; }
        public string TotalTSDPU { get; set; }

        public string TotASSNSCMCHQ { get; set; }
        public string TotASSNSCMDU { get; set; }
        public string TotASSNSCMPU { get; set; }
        public string TotASSNTSDCHQ { get; set; }
        public string TotASSNTSDDU { get; set; }
        public string TotASSNTSDPU { get; set; }

        public string TotSCM { get; set; }
        public string TotTSD { get; set; }

        public string TechInvToRespTotal { get; set; }
        public string FinanInvToRespTotal { get; set; }
        public string RunInvTotal { get; set; }
        public List<DashBoardInvitationTecnicalList> InvitationTecnicalList { get; set; }
        public List<DashBoardInvitationFinanList> InvitationFinanList { get; set; }
        public List<DashBoardInvitationRunninglList> InvitationRunninglList { get; set; }
        public string TotalPayableAmount { get; set; }
        public string VendorCode { get; set; }


        public string BillTrackingNo { get; set; }
        public string InvoiceCurrency { get; set; }
        public decimal? InvoiceAmt { get; set; }
        public decimal? NetPayment { get; set; }
        public string ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeDatestring { get; set; }
        public string BankName { get; set; }
        public decimal? TDSPayment { get; set; }
        public decimal? VDSPayment { get; set; }
        public string PayType { get; set; }
        public string EFTNo { get; set; }
        public DateTime? EFTDate { get; set; }
        public string EFTDatestring { get; set; }
        public string TotalBill { get; set; }
    }
}
