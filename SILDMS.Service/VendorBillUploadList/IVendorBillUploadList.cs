using SILDMS.Model.CBPSModule;
using SILDMS.Utillity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.Service.VendorBillUploadList
{
    public interface IVendorBillUploadList
    {


        ValidationResult GetUploadedBill(string benchInfo, string UserID, int page, int itemPerPage, string search,string status, string sortBy, bool reverse, out List<BPS_BillSummery> billList);
    }
}
