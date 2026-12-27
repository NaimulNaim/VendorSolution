using SILDMS.Model.CBPSModule;
using SILDMS.Service.VendorBillUploadList;
using SILDMS.Utillity;
using SILDMS.Utillity.Localization;
using SILDMS.Web.UI.Areas.SecurityModule.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SILDMS.Web.UI.Areas.VendorSelectionModule.Controllers
{
    public class VendorBillUploadListController : Controller
    {
        // GET: VendorSelectionModule/VendorBillUploadList


        private readonly IVendorBillUploadList _iVendorBillUploadList;
        private ValidationResult _respStatus;
        private readonly ILocalizationService _localizationService;
        private readonly string _userId;




        public VendorBillUploadListController(IVendorBillUploadList IVendorBillUploadList)
        {
            _iVendorBillUploadList = IVendorBillUploadList;
            _respStatus = new ValidationResult();
            _userId = SILAuthorization.GetUserID();
        }
        public ActionResult Index()
        {
            return View();
        }



        public async Task<dynamic> GetUploadedBill(string benchInfo = null, int page = 1, int itemsPerPage = 5, string search = null, string sortBy = "BillRecDate", bool reverse = true)
        {
            var bills = new List<BPS_BillSummery>();
            await Task.Run(() => _iVendorBillUploadList.GetUploadedBill(benchInfo, _userId, page, itemsPerPage, search, sortBy, reverse, out bills));
            return Json(new { result = bills, totalItems = bills.First().totalPages, InvoiceAmtTotal = bills.First().InvoiceAmtTotal }, JsonRequestBehavior.AllowGet);
        }

       


    }
}