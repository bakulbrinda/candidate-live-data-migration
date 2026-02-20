using iMocha.Common;
using iMocha.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace iMocha.Web.Models
{
    public class CandidateDetailReportModel
    {
        #region Properties

        public long TestInvitationId { get; set; }
       
        public Dictionary<string, string> CandidateDetail;

        // Status : Success = 1 | Error = 0
        public int Status { get; set; }
        #endregion

        #region Constructor
        public CandidateDetailReportModel()
        {            
            CandidateDetail = new Dictionary<string, string>();
        }
        #endregion

        #region Method
        //method to upadate :get data from azure table
        public CandidateDetailReportModel IM_GetCandidateDetailForTestInvitationId()
        {
            try
            {
                if (this.TestInvitationId > 0)
                {
                    ReportDCL ReportDC = new ReportDCL();
                    DataTable CandidateDetailDataTable = new DataTable();

                    CandidateDetailDataTable = ReportDC.IM_GetCandidateDetailForTestInvitationId(this.TestInvitationId);

                    if (CandidateDetailDataTable != null)
                    {
                        CandidateDetailReportModel CandidateDetailReportM = new CandidateDetailReportModel();

                        foreach (DataColumn Col in CandidateDetailDataTable.Columns)
                        {
                            if (CandidateDetailDataTable.Rows[0][Col.ColumnName].ToString() != "-1" && CandidateDetailDataTable.Rows[0][Col.ColumnName].ToString() != "-1.00" && CandidateDetailDataTable.Rows[0][Col.ColumnName].ToString().Trim() != "")
                            {
                                CandidateDetailReportM.CandidateDetail.Add(Col.ColumnName, CandidateDetailDataTable.Rows[0][Col.ColumnName].ToString());
                            }
                        }
                        return CandidateDetailReportM;
                    }                 
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/CandidateDetailReportModel.cs/IM_GetCandidateDetailForTestInvitationId.Exception - TestInvitationId = " + this.TestInvitationId + " : " + Ex.ToString());
            }
            return null;
        }

        public CandidateDetailReportModel IM_DownloadResume()
        {
            try
            {

                if (this.CandidateDetail.Count() > 0 && this.CandidateDetail.ContainsKey("ResumePath") && this.CandidateDetail["ResumePath"] != "")
                {
                    string ResumePath = this.CandidateDetail["ResumePath"];

                    IMAzureBlob AzureBlob = new IMAzureBlob();
                    MemoryStream ResumeFileStream = new MemoryStream();

                    if (ResumePath.IndexOf('/') != -1)
                    {
                        string r = ResumePath;
                        int i = r.LastIndexOf('/');
                        ResumePath = r.Substring(i + 1);
                    }

                    bool IsDownloaded = AzureBlob.DownloadBlob("imresume", ResumePath, out ResumeFileStream);

                    if (IsDownloaded && ResumeFileStream.Length > 0)
                    {
                        string FileExtention = ResumePath.Substring(ResumePath.LastIndexOf('.'));

                        switch (FileExtention.ToUpper())
                        {
                            case ".PDF":
                                HttpContext.Current.Response.ContentType = "application/pdf";

                                break;
                            case ".DOCX":
                                HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                                break;
                            case ".DOC":
                                HttpContext.Current.Response.ContentType = "application/msword";
                                break;
                            case ".TXT":
                                HttpContext.Current.Response.ContentType = "text/plain";
                                break;
                            default:
                                HttpContext.Current.Response.ContentType = "text/plain";
                                break;
                        }

                                        
                        string ExportFileName = this.CandidateDetail["EmailId"] != "" ? this.CandidateDetail["EmailId"] + FileExtention : ResumePath;
                        HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment; filename=" + ExportFileName);
                        HttpContext.Current.Response.BinaryWrite(ResumeFileStream.ToArray());
                        HttpContext.Current.Response.End();

                        CandidateDetailReportModel Model = new CandidateDetailReportModel();
                        Model.Status = 1; // Success

                        return Model;
                    }
                }               
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/CandidateDetailReportModel.cs/IM_DownloadResume.Exception - ResumePath: "+this.CandidateDetail["ResumePath"]+ " : " + Ex.ToString());
            }

            return new CandidateDetailReportModel(); // Error
        }
        #endregion
    }
}