using SILDMS.DataAccess.VendorBillUploadList;
using SILDMS.Model.CBPSModule;
using SILDMS.Utillity;
using SILDMS.Utillity.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.Service.VendorBillUploadList
{
    public class VendorBillUploadList : IVendorBillUploadList
    {

        private readonly IVendorBillUploadListDataService vendorBillUploadList;
        private readonly ILocalizationService _localizationService;
        private string _errorNumber = string.Empty;


        public VendorBillUploadList(IVendorBillUploadListDataService _vendorBillUploadList, ILocalizationService localizationService)
        {
            vendorBillUploadList = _vendorBillUploadList;
            _localizationService = localizationService;
        }
        public ValidationResult GetUploadedBill(string benchInfo, string UserID, int page, int itemPerPage, string search,string status, string sortBy, bool reverse, out List<BPS_BillSummery> billList)
        {
            billList = vendorBillUploadList.GetUploadedBill(benchInfo, UserID, page, itemPerPage, search,status, sortBy, reverse); ;
            return ValidationResult.Success;
        }

     
    }
}
