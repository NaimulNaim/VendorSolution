using SILDMS.Model.CBPSModule;
using SILDMS.Utillity.Localization;
using SILDMS.Utillity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SILDMS.DataAccess.BillSubmitData;
using SILDMS.Model.DocScanningModule;

namespace SILDMS.Service.BillSubmit
{
    public class BillSubmitservice : IBillSubmitService
    {


        private readonly IBillSubmitDataService billSubmitDataService;
        private readonly ILocalizationService _localizationService;
        private string _errorNumber = string.Empty;




        public BillSubmitservice(IBillSubmitDataService _billSubmitDataService, ILocalizationService localizationService)
        {
            billSubmitDataService = _billSubmitDataService;
            _localizationService = localizationService;
        }


        public ValidationResult GetPOInfo(string poNumber, string userID, out BPS_POHeader poHeaders)
        {
            poHeaders = billSubmitDataService.GetPOInfo(poNumber, userID, out _errorNumber);
            if (_errorNumber.Length > 0)
            {
                return new ValidationResult(_errorNumber, _localizationService.GetResource(_errorNumber));
            }
            return ValidationResult.Success;
        }

        public ValidationResult AddDocumentInfo(DocumentsInfo _modelDocumentsInfo,
        string _selectedPropID, List<DocMetaValue> _docMetaValues, string action,
        out BPS_NewBillReturnData docPropIdentifyList)
        {
            docPropIdentifyList = billSubmitDataService.AddDocumentInfo
                (_modelDocumentsInfo, _selectedPropID, _docMetaValues, action, out _errorNumber);

            if (_errorNumber.Length > 0)
            {
                return new ValidationResult(_errorNumber,
                    _localizationService.GetResource(_errorNumber));
            }

            return ValidationResult.Success;
        }


        public ValidationResult FindScannedDocumentInfoForBill(string UserID, string billReceiveID, out List<DSM_DocProperty> docList)
        {
            docList = billSubmitDataService.FindScannedDocumentInfoForBill(UserID, billReceiveID, out _errorNumber);
            if (_errorNumber.Length > 0)
            {
                return new ValidationResult(_errorNumber, _localizationService.GetResource(_errorNumber));
            }
            return ValidationResult.Success;
        }

        public ValidationResult GetLastBillInfo(string BillTrackNo, out BPS_POHeader list)
        {
            list = billSubmitDataService.GetLastBillInfo
                (BillTrackNo, out _errorNumber);

            if (_errorNumber.Length > 0)
            {
                return new ValidationResult(_errorNumber,
                    _localizationService.GetResource(_errorNumber));
            }

            return ValidationResult.Success;
        }


    }
}
