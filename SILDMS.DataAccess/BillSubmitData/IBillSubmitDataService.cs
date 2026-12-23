using SILDMS.Model.CBPSModule;
using SILDMS.Model.DocScanningModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.DataAccess.BillSubmitData
{
    public interface IBillSubmitDataService
    {
        BPS_POHeader GetPOInfo(string poNumber, string userID, out string errorNumber);

        BPS_NewBillReturnData AddDocumentInfo(DocumentsInfo _modelDocumentsInfo,
    string _selectedPropID, List<DocMetaValue> _docMetaValues,
    string _action, out string _errorNumber);
    }
}
