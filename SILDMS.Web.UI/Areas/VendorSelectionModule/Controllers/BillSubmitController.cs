using Microsoft.Practices.EnterpriseLibrary.Data;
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
using System.Data.SqlClient;
using System.Data;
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



        public async Task<dynamic> FindScannedDocumentInfoForBill(string billReceiveID)
        {
            List<DSM_DocProperty> docList = new List<DSM_DocProperty>();
            await Task.Run(() => _billSubmitService.FindScannedDocumentInfoForBill(UserID, billReceiveID, out docList));

            return Json(docList, JsonRequestBehavior.AllowGet);
        }


        public async Task<dynamic> GetLastBillInfo(string BillReceiveID)
        {
            BPS_POHeader list = new BPS_POHeader();



            respStatus.Message = "Success";
            respStatus = await Task.Run(() => _billSubmitService.GetLastBillInfo(
                BillReceiveID, out list));


            return Json(new
            {
                list,
                respStatus.Message,
                ResponseCode = respStatus.ErrorCode
            }, JsonRequestBehavior.AllowGet);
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







        // Paste these members inside your BillSubmitController class.
        // Add at the top of the file if missing:
        // using System.Collections.Generic; using System.Data; using System.Data.SqlClient; using System.Linq;
        // using Microsoft.Practices.EnterpriseLibrary.Data;   (same namespaces your data class uses)

      
        private static DataTable Exec(string proc, out DataSet ds, params object[] nameValue)
        {
            var db = new DatabaseProviderFactory().CreateDefault();
            using (var cmd = db.GetStoredProcCommand(proc))
            {
                for (int i = 0; i < nameValue.Length; i += 2)
                {
                    var p = cmd.CreateParameter();
                    p.ParameterName = (string)nameValue[i];
                    p.Value = nameValue[i + 1] ?? DBNull.Value;
                    cmd.Parameters.Add(p);
                }
                ds = db.ExecuteDataSet(cmd);
                return ds.Tables.Count > 0 ? ds.Tables[0] : null;
            }
        }

        private static List<Dictionary<string, object>> Rows(DataTable t)
        {
            return t.Rows.Cast<DataRow>()
                .Select(r => t.Columns.Cast<DataColumn>()
                    .ToDictionary(c => c.ColumnName, c => r[c] == DBNull.Value ? null : r[c]))
                .ToList();
        }

        private JsonResult SafeFail(Exception ex)
        {
            var sql = ex as SqlException;
            System.Diagnostics.Trace.TraceError(ex.ToString());   // use your own logger
            return Json(new { Success = false, Message = sql != null && sql.Number >= 50000 ? sql.Message : "Something went wrong." },
                JsonRequestBehavior.AllowGet);
        }

        // TODO: check that UserID may access this bill in the four actions below

        [Authorize, HttpGet]
        public JsonResult GetBillForEdit(string trackingNo)
        {
            try
            {
                DataSet ds;
                var header = Exec("CBPS_Bill_GetForEdit", out ds, "@TrackingNo", trackingNo);
                return Json(new { Success = true, Header = Rows(header)[0], Documents = Rows(ds.Tables[1]) },
                    JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return SafeFail(ex); }
        }

        [Authorize, HttpPost]
        public JsonResult AddPendingDocuments(string billReceiveId, string[] docPropertyIds)
        {
            try
            {
                DataSet ds;
                var docs = docPropertyIds.Select(id => Rows(Exec("CBPS_BillDoc_AddPending", out ds,
                    "@BillReceiveID", billReceiveId, "@DocPropertyID", id,
                    "@SetBy", UserID, "@UploaderIP", GetIPAddress.LocalIPAddress()))[0]).ToList();

                foreach (var doc in docs)
                {
                    try
                    {
                        FolderGenerator.MakeFTPDir(Convert.ToString(doc["ServerIP"]), Convert.ToString(doc["ServerPort"]),
                            Convert.ToString(doc["FileServerUrl"]), Convert.ToString(doc["FtpUserName"]),
                            Convert.ToString(doc["FtpPassword"]));
                    }
                    catch (Exception) { /* folder already exists */ }
                }
                return Json(new { Success = true, Documents = docs });
            }
            catch (Exception ex) { return SafeFail(ex); }
        }

        public class BillEditModel
        {
            public string BillReceiveID { get; set; }
            public string InvoiceNo { get; set; }
            public decimal InvoiceAmt { get; set; }
            public DateTime InvoiceDate { get; set; }
            public string Mushak { get; set; }
            public decimal MushakAmount { get; set; }
            public DateTime? MushakDate { get; set; }
            public string InvoicingPartyCode { get; set; }
            public string InvoicingPartyName { get; set; }
            public string Remarks { get; set; }
        }

        [Authorize, HttpPost]
        public JsonResult UpdateBill(BillEditModel model, string newIds, string removeIds)
        {
            try
            {
                if (!ModelState.IsValid || model.InvoiceAmt <= 0 || model.InvoiceDate > DateTime.Today
                    || model.MushakDate > DateTime.Today)
                    return Fail("Please check the amount and dates.");

                DataSet ds;
                var slip = Exec("CBPS_Bill_Update", out ds,
                    "@BillReceiveID", model.BillReceiveID, "@InvoiceNo", model.InvoiceNo,
                    "@InvoiceAmt", model.InvoiceAmt, "@InvoiceDate", model.InvoiceDate,
                    "@Mushak", model.Mushak, "@MushakAmount", model.MushakAmount,
                    "@MushakDate", model.MushakDate, "@InvoicingPartyCode", model.InvoicingPartyCode,
                    "@InvoicingPartyName", model.InvoicingPartyName, "@Remarks", model.Remarks,
                    "@NewIds", newIds ?? "", "@RemoveIds", removeIds ?? "", "@UserName", UserID);
                return Json(new { Success = true, Header = Rows(slip).FirstOrDefault() });
            }
            catch (Exception ex) { return SafeFail(ex); }
        }


        [Authorize, HttpGet]
        public ActionResult ViewDocument(string billId, string documentId)
        {
            DataSet ds;
            var t = Exec("CBPS_BillDoc_GetFile", out ds, "@BillReceiveID", billId, "@DocumentID", documentId);
            if (t.Rows.Count == 0) return HttpNotFound();
            var r = t.Rows[0];

            var url = string.Format("ftp://{0}:{1}/{2}/{3}.{4}", r["ServerIP"], r["ServerPort"],
                r["FileServerUrl"].ToString().Trim('/'), documentId, r["FileExtension"]);

            using (var client = new WebClient())
            {
                client.Credentials = new NetworkCredential(r["FtpUserName"].ToString(), r["FtpPassword"].ToString());
                return File(client.DownloadData(url), "application/pdf");
            }
        }

        public JsonResult DeleteBill(string trackingNo)
        {
            try
            {
                DataSet ds;
                Exec("CBPS_Bill_Delete", out ds, "@TrackingNo", trackingNo, "@UserName", UserID);
                return Json(new { Success = true });
            }
            catch (Exception ex) { return SafeFail(ex); }
        }


    }
}