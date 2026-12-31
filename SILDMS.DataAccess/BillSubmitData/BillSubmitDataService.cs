using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using Microsoft.Practices.EnterpriseLibrary.Data;
using SILDMS.Model.CBPSModule;
using SILDMS.Model.DocScanningModule;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using System.Globalization;

namespace SILDMS.DataAccess.BillSubmitData
{
    public class BillSubmitDataService : IBillSubmitDataService
    {
        private readonly string spStatusParam = "@p_Status";

        public BPS_POHeader GetPOInfo(string poNumber, string userID, out string errorNumber)
        {
            errorNumber = string.Empty;
            var poHeaders = new BPS_POHeader();
            var docPropertyList = new List<DSM_DocProperty>();
            var docPropertyIdentifyList = new List<DSM_DocPropIdentify>();

            var factory = new DatabaseProviderFactory();
            var db = factory.CreateDefault() as SqlDatabase;
            using (var dbCommandWrapper = db.GetStoredProcCommand("CBPS_GetPOInfoForBillSubmit"))
            {
                db.AddInParameter(dbCommandWrapper, "@PONo", SqlDbType.VarChar, poNumber);
                db.AddInParameter(dbCommandWrapper, "@UserID", SqlDbType.VarChar, userID);
                db.AddOutParameter(dbCommandWrapper, spStatusParam, DbType.String, 10);

                var ds = db.ExecuteDataSet(dbCommandWrapper);

                if (!db.GetParameterValue(dbCommandWrapper, spStatusParam).IsNullOrZero())
                {
                    errorNumber = db.GetParameterValue(dbCommandWrapper, spStatusParam).PrefixErrorCode();
                }
                else
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt1 = ds.Tables[0];
                        poHeaders = dt1.AsEnumerable().Select(reader => new BPS_POHeader
                        {
                            PONo = reader.GetString("PONo"),
                            POType = reader.GetString("POType"),
                            PODate = reader.GetDateTime("PODate").ToString("dd/MM/yyyy"),
                            VendorID = reader.GetString("VendorID"),
                            VendorCode = reader.GetString("VendorCode"),
                            VendorName = reader.GetString("VendorName"),
                            CompanyCode = reader.GetString("CompanyCode"),
                            CompanyName = reader.GetString("CompanyName"),

                            OwnerLevelID = reader.GetString("OwnerLevelID"),
                            LevelName = reader.GetString("LevelName"),
                            OwnerID = reader.GetString("OwnerID"),
                            OwnerName = reader.GetString("OwnerName"),
                            DocCategoryCode = reader.GetString("DocCategoryCode"),
                            DocCategoryID = reader.GetString("DocCategoryID"),
                            DocCategoryName = reader.GetString("DocCategoryName"),
                            DocTypeID = reader.GetString("DocTypeID"),
                            DocTypeName = reader.GetString("DocTypeName"),
                            isSelected = reader.GetInt32("ImpCount") > 0 ? true : false
                        }).FirstOrDefault();
                    }
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        DataTable dt1 = ds.Tables[1];
                        docPropertyList = dt1.AsEnumerable().Select(reader => new DSM_DocProperty
                        {
                            DocPropertyID = reader.GetString("DocPropertyID"),
                            DocPropertyName = reader.GetString("DocPropertyName"),
                            DocClassification = reader.GetString("DocClassification"),
                            isSelected = false

                        }).ToList();

                        poHeaders.DocProperties = docPropertyList;

                    }
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        DataTable dt1 = ds.Tables[2];
                        docPropertyIdentifyList = dt1.AsEnumerable().Select(reader => new DSM_DocPropIdentify
                        {
                            DocPropertyID = reader.GetString("DocPropertyID"),
                            DocPropertyName = reader.GetString("DocPropertyName"),
                            DocPropIdentifyID = reader.GetString("DocPropIdentifyID"),
                            IdentificationAttribute = reader.GetString("IdentificationAttribute")
                        }).ToList();

                        poHeaders.DocPropIdentifies = docPropertyIdentifyList;
                    }
                }
            }
            return poHeaders;
        }

        public BPS_NewBillReturnData AddDocumentInfo(DocumentsInfo _modelDocumentsInfo,
        string _selectedPropID, List<DocMetaValue> _docMetaValues,
        string _action, out string _errorNumber)
        {
            BPS_NewBillReturnData returnData = new BPS_NewBillReturnData();

            List<DSM_DocPropIdentify> docInfo = new List<DSM_DocPropIdentify>();
            BPS_POHeader headerInfo = new BPS_POHeader();

            //try
            //{
            DataTable docMetaDataTable = new DataTable();
            docMetaDataTable.Columns.Add("DocPropertyID");
            docMetaDataTable.Columns.Add("MetaValue");
            docMetaDataTable.Columns.Add("Remarks");
            docMetaDataTable.Columns.Add("DocPropIdentifyID");

            foreach (var item in _docMetaValues)
            {
                DataRow objDataRow = docMetaDataTable.NewRow();

                objDataRow[0] = item.DocPropertyID;
                objDataRow[1] = item.MetaValue;
                objDataRow[2] = item.Remarks;
                objDataRow[3] = item.DocPropIdentifyID;
                docMetaDataTable.Rows.Add(objDataRow);
            }

            DataTable docPropertyIDDataTable = new DataTable();
            docPropertyIDDataTable.Columns.Add("DocPropertyID");

            string[] docPropIDs = _selectedPropID.Split(',');
            foreach (var item in docPropIDs)
            {
                DataRow objDataRow = docPropertyIDDataTable.NewRow();
                objDataRow[0] = item;

                docPropertyIDDataTable.Rows.Add(objDataRow);
            }


            _errorNumber = String.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            SqlDatabase db = factory.CreateDefault() as SqlDatabase;

            using (DbCommand dbCommandWrapper = db.GetStoredProcCommand("CBPS_SetBillSubmitDocumentsInfo"))
            {
                db.AddInParameter(dbCommandWrapper, "@OwnerLevelID", SqlDbType.NVarChar, _modelDocumentsInfo.OwnerLevelID);
                db.AddInParameter(dbCommandWrapper, "@OwnerID", SqlDbType.NVarChar, _modelDocumentsInfo.OwnerID);
                db.AddInParameter(dbCommandWrapper, "@DocCategoryID ", SqlDbType.NVarChar, _modelDocumentsInfo.DocCategoryID);
                db.AddInParameter(dbCommandWrapper, "@DocTypeID", SqlDbType.NVarChar, _modelDocumentsInfo.DocTypeID);
                db.AddInParameter(dbCommandWrapper, "@FileOriginalName", SqlDbType.NVarChar, "");
                db.AddInParameter(dbCommandWrapper, "@FileCodeName", SqlDbType.NVarChar, "");
                db.AddInParameter(dbCommandWrapper, "@FileExtension", SqlDbType.NVarChar, "");
                db.AddInParameter(dbCommandWrapper, "@UploaderIP", SqlDbType.NVarChar, _modelDocumentsInfo.UploaderIP);
                db.AddInParameter(dbCommandWrapper, "@SetBy", SqlDbType.NVarChar, _modelDocumentsInfo.SetBy);
                db.AddInParameter(dbCommandWrapper, "@ModifiedBy", SqlDbType.NVarChar, _modelDocumentsInfo.ModifiedBy);
                db.AddInParameter(dbCommandWrapper, "@ConfColumnIds", SqlDbType.NVarChar, _modelDocumentsInfo.ConfigureColumnIds);
                db.AddInParameter(dbCommandWrapper, "@Status", SqlDbType.Int, 1);
                db.AddInParameter(dbCommandWrapper, "@Doc_MetaType", SqlDbType.Structured, docMetaDataTable);
                db.AddInParameter(dbCommandWrapper, "@Doc_PropertyType", SqlDbType.Structured, docPropertyIDDataTable);
                db.AddOutParameter(dbCommandWrapper, spStatusParam, SqlDbType.VarChar, 10);

                db.AddInParameter(dbCommandWrapper, "@BillReceiveID", SqlDbType.NVarChar,
                    _modelDocumentsInfo.BillReceiveID);

                db.AddInParameter(dbCommandWrapper, "@BoothID", SqlDbType.NVarChar, _modelDocumentsInfo.BoothID);

                db.AddInParameter(dbCommandWrapper, "@PONo", SqlDbType.NVarChar, _modelDocumentsInfo.PONo);

                //db.AddInParameter(dbCommandWrapper, "@BillTrackingNo", SqlDbType.NVarChar,
                //    _modelDocumentsInfo.BillTrackingNo);

                db.AddInParameter(dbCommandWrapper, "@InvoicingParty", SqlDbType.NVarChar,
                    _modelDocumentsInfo.InvoicingPartyCode);

                db.AddInParameter(dbCommandWrapper, "@InvoiceNo", SqlDbType.NVarChar, _modelDocumentsInfo.InvoiceNo);

                db.AddInParameter(dbCommandWrapper, "@InvoiceDate", SqlDbType.DateTime, Convert.ToDateTime(_modelDocumentsInfo.InvoiceDate));//null ? (DateTime?)null : DateTime.ParseExact(_modelDocumentsInfo.InvoiceDate, "dd/MM/yyyy", null));
                                                                                                                                             // DMSUtility.FormatDate(_modelDocumentsInfo.InvoiceDate.ToString()));

                db.AddInParameter(dbCommandWrapper, "@InvoiceAmount", SqlDbType.NVarChar,
                    _modelDocumentsInfo.InvoiceAmt);

                db.AddInParameter(dbCommandWrapper, "@InvoiceCurrency", SqlDbType.NVarChar,
                    _modelDocumentsInfo.InvoiceCurrency);

                db.AddInParameter(dbCommandWrapper, "@PreferedPayMode", SqlDbType.NVarChar,
                    _modelDocumentsInfo.PreferedPayMode);

                db.AddInParameter(dbCommandWrapper, "@BillSubmittedBy", SqlDbType.NVarChar,
                    _modelDocumentsInfo.BillSubmittedBy);

                db.AddInParameter(dbCommandWrapper, "@BillSubmitDate", SqlDbType.DateTime,
                      _modelDocumentsInfo.BillSubmitDate == null ? (DateTime?)null : DateTime.ParseExact(_modelDocumentsInfo.BillSubmitDate, "dd/MM/yyyy", null));
                //  DMSUtility.FormatDate(_modelDocumentsInfo.BillSubmitDate.ToString()));

                db.AddInParameter(dbCommandWrapper, "@BearerContactNo", SqlDbType.NVarChar,
                    _modelDocumentsInfo.BearerContactNo);

                db.AddInParameter(dbCommandWrapper, "@ProcessGroupID", SqlDbType.NVarChar,
                    _modelDocumentsInfo.ProcessGroupID);
                db.AddInParameter(dbCommandWrapper, "@Remarks", SqlDbType.NVarChar,
                    _modelDocumentsInfo.Remarks);

                db.AddInParameter(dbCommandWrapper, "@Mushak", SqlDbType.NVarChar,
                 _modelDocumentsInfo.Mushak);

                db.AddInParameter(dbCommandWrapper, "@MushakAmount", SqlDbType.Decimal,
                     _modelDocumentsInfo.MushakAmount);

                if (string.IsNullOrEmpty(_modelDocumentsInfo.MushakDate))
                    db.AddInParameter(dbCommandWrapper, "@MushakDate", SqlDbType.DateTime, null);
                else
                    db.AddInParameter(dbCommandWrapper, "@MushakDate", SqlDbType.DateTime, Convert.ToDateTime(_modelDocumentsInfo.MushakDate));

                try
                {
                    DataSet ds = db.ExecuteDataSet(dbCommandWrapper);




                    if (!db.GetParameterValue(dbCommandWrapper, spStatusParam).IsNullOrZero())
                    {
                        _errorNumber = db.GetParameterValue(dbCommandWrapper, spStatusParam).PrefixErrorCode();

                    }
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            DataTable dt1 = ds.Tables[0];
                            docInfo = dt1.AsEnumerable().Select(reader => new DSM_DocPropIdentify
                            {
                                BillTrackingNo = reader.GetString("BillTrackingNo"),
                                BillReceiveID = reader.GetString("BillReceiveID"),
                                DocMetaID = reader.GetString("DocMetaID"),
                                DocumentID = reader.GetString("DocumentID"),
                                DocPropIdentifyID = reader.GetString("DocPropIdentifyID"),
                                DocPropertyID = reader.GetString("DocPropertyID"),
                                DocCategoryID = reader.GetString("DocCategoryID"),
                                DocTypeID = reader.GetString("DocTypeID"),
                                FileCodeName = reader.GetString("FileCodeName"),
                                OwnerID = reader.GetString("OwnerID"),
                                IdentificationCode = reader.GetString("IdentificationCode"),
                                DocPropertyName = reader.GetString("DocPropertyName"),
                                AttributeGroup = reader.GetString("AttributeGroup"),
                                IdentificationAttribute = reader.GetString("IdentificationAttribute"),
                                MetaValue = reader.GetString("MetaValue"),
                                Remarks = reader.GetString("Remarks"),
                                FileServerUrl = reader.GetString("FileServerUrl"),
                                ServerIP = reader.GetString("ServerIP"),
                                ServerPort = reader.GetString("ServerPort"),
                                FtpUserName = reader.GetString("FtpUserName"),
                                FtpPassword = reader.GetString("FtpPassword"),
                                BoothName = reader.GetString("BoothName"),
                                ReceivedBy = reader.GetString("ReceivedBy"),
                                NumberOfMissingDocuments = reader.GetInt32("NumberOfMissingDocuments")
                            }).ToList();
                        }
                    }


                    if (ds.Tables.Count > 1)
                    {
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            DataTable dt1 = ds.Tables[1];
                            headerInfo = dt1.AsEnumerable().Select(reader => new BPS_POHeader
                            {
                                BillReceiveID = reader.GetString("BillReceiveID"),
                                BillTrackingNo = reader.GetString("BillTrackingNo"),
                                PONo = reader.GetString("PONo"),
                                VendorType = reader.GetString("VendorType"),
                                InvoicingParty = reader.GetString("InvoicingParty"),
                                InvoiceNo = reader.GetString("InvoiceNo"),
                                InvoiceAmt = reader.GetString("InvoiceAmt"),
                                InvoiceCurrency = reader.GetString("InvoiceCurrency"),
                                PreferedPayMode = reader.GetString("PreferedPayMode"),
                                BillSubmitDate = reader.GetDateTime("BillSubmitDate").ToString("dd/MM/yyyy"),
                                InvoiceDate = reader.GetDateTime("InvoiceDate").ToString("dd/MM/yyyy"),
                                CompanyName = reader.GetString("CompanyName"),
                                OwnerName = reader.GetString("OwnerName"),
                                BillReceivedBy = reader.GetString("BillReceivedBy"),
                                BillReceivedAt = reader.GetString("BillReceivedAt"),
                                PurchaseGroup = reader.GetString("PurchaseGroup"),
                                BoxNumber = reader.GetString("BoxNumber")
                            }).FirstOrDefault();

                        }
                    }
                    returnData.DocInfo = docInfo;
                    returnData.DocHeaderInfo = headerInfo;
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
            //}
            //catch (Exception ex)
            //{
            //    _errorNumber = "E404";
            //}



            return returnData;
        }

        public BPS_POHeader GetLastBillInfo(string BillReceiveID, out string _errorNumber)
        {
            BPS_POHeader docPropIdentifyList = new BPS_POHeader();
            try
            {
                _errorNumber = String.Empty;
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                SqlDatabase db = factory.CreateDefault() as SqlDatabase;

                using (DbCommand dbCommandWrapper = db.GetStoredProcCommand("CBPS_GetLastBillInfo"))
                {

                    db.AddOutParameter(dbCommandWrapper, spStatusParam, SqlDbType.VarChar, 10);

                    db.AddInParameter(dbCommandWrapper, "@BillReceiveID", SqlDbType.NVarChar, BillReceiveID);

                    DataSet ds = db.ExecuteDataSet(dbCommandWrapper);

                    if (!db.GetParameterValue(dbCommandWrapper, spStatusParam).IsNullOrZero())
                    {
                        _errorNumber = db.GetParameterValue(dbCommandWrapper, spStatusParam).PrefixErrorCode();

                    }
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            DataTable dt1 = ds.Tables[0];
                            docPropIdentifyList = dt1.AsEnumerable().Select(reader => new BPS_POHeader
                            {
                                BillTrackingNo = reader.GetString("BillTrackingNo"),
                                PONo = reader.GetString("PONo"),
                                VendorType = reader.GetString("VendorType"),
                                InvoicingParty = reader.GetString("InvoicingParty"),
                                InvoiceNo = reader.GetString("InvoiceNo"),
                                InvoiceAmt = reader.GetString("InvoiceAmt"),
                                InvoiceCurrency = reader.GetString("InvoiceCurrency"),
                                PreferedPayMode = reader.GetString("PreferedPayMode"),
                                BillSubmitDate = reader.GetDateTime("BillSubmitDate").ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                                InvoiceDate = reader.GetDateTime("InvoiceDate").ToString("dd/MM/yyyy"),
                                CompanyName = reader.GetString("CompanyName"),
                                OwnerName = reader.GetString("OwnerName"),
                                BillReceivedBy = reader.GetString("BillReceivedBy"),
                                BillReceivedAt = reader.GetString("BillReceivedAt"),
                                PurchaseGroup = reader.GetString("PurchaseGroup"),
                                InvoiceDocNo = reader.GetString("ReferenceNo"),
                                FiscalYear = reader.GetString("FiscalYear"),
                                BoxNumber = reader.GetString("BoxNumber")
                            }).FirstOrDefault();

                        }
                    }


                }
            }
            catch (Exception)
            {
                _errorNumber = "E404";
            }
            return docPropIdentifyList;
        }



        public List<DSM_DocProperty> FindScannedDocumentInfoForBill(string UserID, string billReceiveID, out string errorNumber)
        {
            errorNumber = string.Empty;
            List<DSM_DocProperty> docList = new List<DSM_DocProperty>();


            var factory = new DatabaseProviderFactory();
            var db = factory.CreateDefault() as SqlDatabase;

            using (var dbCommandWrapper = db.GetStoredProcCommand("CBPS_GetScannedDocumentInfoForBill"))
            {
                db.AddInParameter(dbCommandWrapper, "@UserID", SqlDbType.VarChar, UserID);
                db.AddInParameter(dbCommandWrapper, "@BillReceiveID", SqlDbType.VarChar, billReceiveID);
                db.AddOutParameter(dbCommandWrapper, spStatusParam, DbType.String, 10);

                var ds = db.ExecuteDataSet(dbCommandWrapper);

                if (!db.GetParameterValue(dbCommandWrapper, spStatusParam).IsNullOrZero())
                {
                    errorNumber = db.GetParameterValue(dbCommandWrapper, spStatusParam).PrefixErrorCode();
                }
                else
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt1 = ds.Tables[0];
                        docList = dt1.AsEnumerable().Select(reader => new DSM_DocProperty
                        {
                            DocPropertyID = reader.GetString("DocPropertyID"),
                            DocPropertyName = reader.GetString("DocPropertyName")
                        }).ToList();
                    }
                }
            }
            return docList;
        }

    }
}
