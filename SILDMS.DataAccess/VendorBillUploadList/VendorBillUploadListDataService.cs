using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using SILDMS.Model.CBPSModule;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Web.UI;

namespace SILDMS.DataAccess.VendorBillUploadList
{
    public class VendorBillUploadListDataService : IVendorBillUploadListDataService
    {



        public List<BPS_BillSummery> GetUploadedBill(string benchInfo, string UserID, int page, int itemPerPage, string search,string status, string sortBy, bool reverse)
        {
            List<BPS_BillSummery> billList = new List<BPS_BillSummery>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            SqlDatabase db = factory.CreateDefault() as SqlDatabase;
            using (DbCommand dbCommandWrapper = db.GetStoredProcCommand("CBPS_GetVendorBillUploadList"))
            {
                db.AddInParameter(dbCommandWrapper, "@UserID", SqlDbType.NVarChar, UserID);
                db.AddInParameter(dbCommandWrapper, "@page", SqlDbType.Int, page);
                db.AddInParameter(dbCommandWrapper, "@itemsPerPage", SqlDbType.Int, itemPerPage);
                db.AddInParameter(dbCommandWrapper, "@search", SqlDbType.NVarChar, search);
                db.AddInParameter(dbCommandWrapper, "@status", SqlDbType.NVarChar, status);
                db.AddInParameter(dbCommandWrapper, "@SortColumn", SqlDbType.NVarChar, sortBy);
                db.AddInParameter(dbCommandWrapper, "@SortDirection", SqlDbType.VarChar, reverse ? "DESC" : "ASC");

                DataSet ds = db.ExecuteDataSet(dbCommandWrapper);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt1 = ds.Tables[0];

                        billList = dt1.AsEnumerable().Select(reader => new BPS_BillSummery
                        {
                            BillTrackingNo = reader.GetString("BillTrackingNo"),
                            Remarks = reader.GetString("Remarks"),
                            PONo = reader.GetString("PONo"),
                            InvoiceAmt = reader.GetToDecimal("InvoiceAmt"),
                            InvoiceDate = reader.GetDateTime("InvoiceDate").ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                            BillSubmitDate = reader.GetDateTime("BillSubmitDate").ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                            InvoiceNo = reader.GetString("InvoiceNo"),
                            Status = reader.GetString("status"),
                            totalPages = reader.GetString("totalItem"),
                            InvoiceAmtTotal = reader.GetToDecimal("InvoiceAmtTotal"),
                        }).ToList();

                    }
                }
            }

            return billList;
        }
    }
}
