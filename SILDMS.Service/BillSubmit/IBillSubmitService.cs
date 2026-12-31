using SILDMS.Model.CBPSModule;
using SILDMS.Model.DocScanningModule;
using SILDMS.Utillity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.Service.BillSubmit
{
    public interface IBillSubmitService
    {
        ValidationResult GetPOInfo(string poNumber, string userID, out BPS_POHeader poHeaders);
        ValidationResult AddDocumentInfo(DocumentsInfo _modelDocumentsInfo,
    string _selectedPropID, List<DocMetaValue> _docMetaValues, string action,
    out BPS_NewBillReturnData docPropIdentifyList);

        ValidationResult GetLastBillInfo(string BillTrackNo, out BPS_POHeader list);

        ValidationResult FindScannedDocumentInfoForBill(string UserID, string billReceiveID, out List<DSM_DocProperty> docList);

    }
}
