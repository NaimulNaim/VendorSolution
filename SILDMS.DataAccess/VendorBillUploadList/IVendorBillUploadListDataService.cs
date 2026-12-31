using SILDMS.Model.CBPSModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.DataAccess.VendorBillUploadList
{
    public interface IVendorBillUploadListDataService
    {
        List<BPS_BillSummery> GetUploadedBill(string benchInfo, string UserID, int page, int itemPerPage, string search,string status, string sortBy, bool reverse);
    }
}
