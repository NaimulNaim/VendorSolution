using SILDMS.Model.VendorSelectionModule;
using SILDMS.Service.VendorDashboard;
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
    public class ChequeDetailsController : Controller
    {
        // GET: VendorSelectionModule/ChequeDetails

        private readonly IVendorDashboardV2Service _iVendordashboardV2Service;
        private ValidationResult _respStatus;
        private readonly ILocalizationService _localizationService;
        private readonly string _userId;
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DisbursedCheque()
        {
            return View();
        }


        public ChequeDetailsController(IVendorDashboardV2Service IVendorDashboardV2Service)
        {
            _iVendordashboardV2Service = IVendorDashboardV2Service;
            _respStatus = new ValidationResult();
            _userId = SILAuthorization.GetUserID();
        }

        public async Task<dynamic> GetPaymentDetails(string VendorCode)
        {
            List<RequisitionUnassaign> pd = new List<RequisitionUnassaign>();

            await Task.Run(() =>
                _iVendordashboardV2Service.GetVendorPaymentDetails(VendorCode, _userId, out pd)
            );

            return Json(new { totalList = pd }, JsonRequestBehavior.AllowGet);
        }


        public async Task<dynamic> GetPaymentDetailsAfterDisbursement()
        {
            List<RequisitionUnassaign> pd = new List<RequisitionUnassaign>();
          
            await Task.Run(() =>
                _iVendordashboardV2Service.GetPaymentDetailsAfterDisbursement(_userId, out pd)
            );

            return Json(new { totalList = pd }, JsonRequestBehavior.AllowGet);
        }

    }
}