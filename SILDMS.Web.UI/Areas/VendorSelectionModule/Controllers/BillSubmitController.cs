using SILDMS.Model.CBPSModule;
using SILDMS.Model.DocScanningModule;
using SILDMS.Service.AutoValueSetup;
using SILDMS.Service.BillSubmit;
using SILDMS.Service.MultiDocScan;
using SILDMS.Service.OwnerProperIdentity;
using SILDMS.Utillity;
using SILDMS.Utillity.Localization;
using SILDMS.Web.UI.Areas.SecurityModule.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SILDMS.Web.UI.Areas.VendorSelectionModule.Controllers
{
    public class BillSubmitController : Controller
    {
        // GET: VendorSelectionModule/BillSubmit
        public ActionResult Index()
        {
            return View();
        }


        private readonly ILocalizationService _localizationService;
        private readonly IBillSubmitService _billSubmitService;

        private readonly IOwnerProperIdentityService _ownerProperIdentityService;

        private readonly IMultiDocScanService _multiDocScanService;
        private readonly IAutoValueSetupService _autoValueSetupService;

        private ValidationResult respStatus = new ValidationResult();
        private string outStatus = string.Empty;
        private string action = "";
        private readonly string UserID = string.Empty;

        public BillSubmitController(IMultiDocScanService multiDocScanService,
            IAutoValueSetupService autoValueSetupService,
            ILocalizationService localizationService,
            IBillSubmitService billSubmitService,
            IOwnerProperIdentityService ownerProperIdentityService)
        {
            _multiDocScanService = multiDocScanService;
            _localizationService = localizationService;
            _billSubmitService = billSubmitService;
            _ownerProperIdentityService = ownerProperIdentityService;
            _autoValueSetupService = autoValueSetupService;


            UserID = SILAuthorization.GetUserID();
        }


        [Authorize]
        public async Task<dynamic> GetPOInfo(string poNumber)
        {
            BPS_POHeader poHeaders = new BPS_POHeader();
            respStatus = await Task.Run(() => _billSubmitService.GetPOInfo(poNumber, UserID, out poHeaders));

            return Json(new { respStatus, poHeaders }, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public async Task<dynamic> GetIdentificationAttributesForDocProperties(string _SelectedPropID)
        {
            List<DSM_DocPropIdentify> docPropIdentifies = new List<DSM_DocPropIdentify>();
            await Task.Run(() => _ownerProperIdentityService.GetIdentificationAttributesForDocProperties(
                UserID, _SelectedPropID, out docPropIdentifies));

            return Json(docPropIdentifies, JsonRequestBehavior.AllowGet);
        }


        public async Task<dynamic> AddDocumentInfo(DocumentsInfo _modelDocumentsInfo,
          string _selectedPropID, List<DocMetaValue> _docMetaValues)
        {
            BPS_NewBillReturnData objDocPropIdentifies = null;

            if (ModelState.IsValid)
            {
                action = "add";
                _modelDocumentsInfo.SetBy = UserID;
                _modelDocumentsInfo.ModifiedBy = _modelDocumentsInfo.SetBy;
                _modelDocumentsInfo.UploaderIP = GetIPAddress.LocalIPAddress();

                //var _docPropIdentifyIDs = string.Join(",", _docMetaValues.Select(x => x.DocPropIdentifyID));

                _modelDocumentsInfo.ConfigureColumnIds = _autoValueSetupService.GetConfigureColumnList
                    ("/cbpsModule/BillReceive", _modelDocumentsInfo.OwnerID,
                        null, null, null, null);


                respStatus.Message = "Success";

                respStatus = await Task.Run(() => _billSubmitService.AddDocumentInfo(
                    _modelDocumentsInfo, _selectedPropID, _docMetaValues, action,
                    out objDocPropIdentifies));


                var DistinctDocIDs1 = (from s in objDocPropIdentifies.DocInfo
                                       group s by new
                                       {
                                           s.DocumentID
                                       }
                                           into g
                                       select new
                                       {
                                           DocPropID = g.Select(p => p.DocPropertyID).FirstOrDefault(),
                                           DocPropertyName = g.Select(p => p.DocPropertyName).FirstOrDefault(),
                                           DocumentID = g.Select(p => p.DocumentID).FirstOrDefault(),
                                           BillTrackingNo = g.Select(p => p.BillTrackingNo).FirstOrDefault(),
                                           BillReceiveID = g.Select(p => p.BillReceiveID).FirstOrDefault(),
                                           BoothName = g.Select(p => p.BoothName).FirstOrDefault(),
                                           ReceivedBy = g.Select(p => p.ReceivedBy).FirstOrDefault(),
                                           FileCodeName = g.Select(p => p.FileCodeName).FirstOrDefault(),
                                           ServerIP = g.Select(p => p.ServerIP).FirstOrDefault(),
                                           ServerPort = g.Select(p => p.ServerPort).FirstOrDefault(),
                                           FtpUserName = g.Select(p => p.FtpUserName).FirstOrDefault(),
                                           FtpPassword = g.Select(p => p.FtpPassword).FirstOrDefault(),
                                           FileServerUrl = g.Select(x => x.FileServerUrl).FirstOrDefault(),
                                           NumberOfMissingDocuments = g.Select(x => x.NumberOfMissingDocuments).FirstOrDefault()
                                       }).ToList();

                List<DSM_DocProperty> proplList = new List<DSM_DocProperty>();
                string[] docPropIDs = _selectedPropID.Split(',');

                foreach (var item in docPropIDs)
                {
                    DSM_DocProperty objDocProperty = new DSM_DocProperty();
                    objDocProperty.DocPropertyID = item;

                    proplList.Add(objDocProperty);
                }


                var DistinctDocIDs = (from p in proplList
                                      join d in DistinctDocIDs1 on p.DocPropertyID equals d.DocPropID
                                      select new
                                      {
                                          DocPropID = d.DocPropID,
                                          DocPropertyName = d.DocPropertyName,
                                          DocumentID = d.DocumentID,
                                          BillTrackingNo = d.BillTrackingNo,
                                          BillReceiveID = d.BillReceiveID,
                                          BoothName = d.BoothName,
                                          ReceivedBy = d.ReceivedBy,
                                          FileCodeName = d.FileCodeName,
                                          ServerIP = d.ServerIP,
                                          ServerPort = d.ServerPort,
                                          FtpUserName = d.FtpUserName,
                                          FtpPassword = d.FtpPassword,
                                          FileServerUrl = d.FileServerUrl,
                                          NumberOfMissingDocuments = d.NumberOfMissingDocuments

                                      }).ToList();

                foreach (var item in DistinctDocIDs)
                {
                    try
                    {
                        FolderGenerator.MakeFTPDir(objDocPropIdentifies.DocInfo.FirstOrDefault().ServerIP,
                            objDocPropIdentifies.DocInfo.FirstOrDefault().ServerPort,
                            item.FileServerUrl,
                            objDocPropIdentifies.DocInfo.FirstOrDefault().FtpUserName,
                            objDocPropIdentifies.DocInfo.FirstOrDefault().FtpPassword);
                    }
                    catch (Exception e)
                    {


                    }

                }

                return Json(new
                {
                    Message = respStatus.Message,
                    ResponseCode = respStatus.ErrorCode,
                    DistinctID = DistinctDocIDs,
                    HeaderInfo = objDocPropIdentifies.DocHeaderInfo
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                respStatus = new ValidationResult("E404", _localizationService.GetResource("E404"));
                return Json(new { Message = respStatus.Message, respStatus }, JsonRequestBehavior.AllowGet);
            }


        }


        [HttpPost]
        public JsonResult Upload(string serverIP, string serverPort, string userName,
      string password, string[] folders, string[] documentIds)
        {
            // Web.config > appSettings: <add key="AllowedFtpServers" value="10.0.0.5" />
            var allowed = (ConfigurationManager.AppSettings["ServerIP"] ?? "").Split(',');
            int port;
            if (!allowed.Contains(serverIP) || !int.TryParse(serverPort, out port))
                return Fail("Ftp Server is not allowed or not assigned");

            if (folders == null || documentIds == null || Request.Files.Count == 0 ||
                folders.Length != Request.Files.Count || documentIds.Length != Request.Files.Count)
                return Fail("Upload details are incomplete.");

            try
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (!".pdf".Equals(Path.GetExtension(file.FileName), StringComparison.OrdinalIgnoreCase))
                        return Fail("Only PDF files are allowed.");

                    if (!Regex.IsMatch(documentIds[i] ?? "", @"^[A-Za-z0-9_-]+$")
                        || (folders[i] ?? "..").Contains(".."))
                        return Fail("Invalid document path.");

                    var url = string.Format("ftp://{0}:{1}/{2}/{3}.pdf",
                        serverIP, port, folders[i].Trim('/'), documentIds[i]);

                    var request = (FtpWebRequest)WebRequest.Create(url);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(userName, password);

                    using (var stream = request.GetRequestStream())
                    {
                        file.InputStream.CopyTo(stream);
                    }
                    using (request.GetResponse()) { }
                }
                return Json(new { Success = true });
            }
            catch (Exception)
            {
                // log the exception with your usual logger
                return Fail("Failed to communicate with FTP server.");
            }
        }

        private JsonResult Fail(string message)
        {
            return Json(new { Success = false, Message = message });
        }
    

}
}