using iMocha.Common;
using iMocha.DAL;
using iMocha.Web.EDCL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace iMocha.Web.Models
{

    public class UpskillingJobRoleModel
    {
        public long JobRoleID { get; set; }
        public long CustomerID { get; set; }
        public string JobRoleName { get; set; }
        public long CreatedBy { get; set; }

        public string CreatedByEmail { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int Status { get; set; }
        public string CreatedOnString { get; set; }
        public int EmployeeCount { get; set; }
        public int TestCount { get; set; }

        #region Get All Job Roles Data
        public UpskillingJobRoleWrapperModel IM_GetAllJobRoleM(int PageSize, int Offset, string Search = "")
        {
            int totalRecords = 0;
            UpskillingJobRoleWrapperModel model = new UpskillingJobRoleWrapperModel();

            UpskillingJobRoleDCL JobRoleDAL = new UpskillingJobRoleDCL();

            DataTable AllDepartmentDataTable = JobRoleDAL.IM_GetAllJobRole(UserSession.CustomerId, PageSize, Offset, out totalRecords, Search);

            List<UpskillingJobRoleModel> JobRoleList = new List<UpskillingJobRoleModel>();
            if (AllDepartmentDataTable.Rows.Count > 0)
            {
                JobRoleList = (from department in AllDepartmentDataTable.AsEnumerable()
                               select new UpskillingJobRoleModel()
                               {
                                   JobRoleID = Convert.ToInt64(department.Field<long>("JobRoleId").ToString()),
                                   JobRoleName = department.Field<string>("JobRoleName").ToString(),
                                   CreatedByEmail = department.Field<string>("Email").ToString(),
                                   CreatedOn = Convert.ToDateTime(department.Field<DateTime>("CreatedOn")),
                                   CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(department.Field<DateTime>("CreatedOn")))) ?? "",
                               }).ToList<UpskillingJobRoleModel>();
            }
            else
            {
                JobRoleList.Add(new UpskillingJobRoleModel());
            }
            model.UpskillingJobRoleModel = JobRoleList;
            model.recordsTotal = totalRecords;
            return model;
        }
        #endregion

        #region Save Department
        public int IM_SaveJobRoleM(string JobRoleName)
        {
            Upskilling_JobRoleMaster JobRole = new Upskilling_JobRoleMaster();
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    //JobRole.JobRoleName = JobRoleName;
                    JobRole.JobRoleName= Regex.Replace(JobRoleName, @"[^a-zA-Z0-9-():_&+ ]+", "").Trim();
                    JobRole.CustomerId = UserSession.CustomerId;
                    JobRole.CreatedBy = UserSession.UserId;
                    JobRole.CreatedOn = DateTime.Now;
                    JobRole.Status = 1;
                    db.Upskilling_JobRoleMaster.Add(JobRole);
                    db.SaveChanges();

                    return 1;
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("InterviewMocha.DAL/UpskillingJobRoleModel.cs/IM_SaveJobRoleM.Exception- CustomerId = " + UserSession.CustomerId + " : " + ex.ToString());
            }
            return 0;
        }
        #endregion

        #region Edit Jobrole Name
        public UpskillingJobRoleModel IM_EditJobRoleM(string JobRoleName, long JobRoleID)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var editrole = db.Upskilling_JobRoleMaster.FirstOrDefault(x => x.JobRoleId == JobRoleID);
                    //editrole.JobRoleName = JobRoleName;
                    editrole.JobRoleName= Regex.Replace(JobRoleName, @"[^a-zA-Z0-9-():_&+ ]+", "").Trim();
                    editrole.ModifiedBy = UserSession.UserId;
                    editrole.ModifiedOn = DateTime.UtcNow;
                    db.SaveChanges();
                    return this;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("InterviewMocha.DAL/UpskillingJobRoleModel.cs/IM_EditJobRoleM.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
            }
            return this;

        }

        #endregion

        #region Delete JobRole Name
        public UpskillingJobRoleModel IM_DeleteJobRoleM(long JobRoleID)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var deleterole = db.Upskilling_JobRoleMaster.FirstOrDefault(x => x.JobRoleId == JobRoleID);
                    deleterole.Status = 3;
                    deleterole.ModifiedBy = UserSession.UserId;
                    deleterole.ModifiedOn = DateTime.UtcNow;
                    db.SaveChanges();
                    return this;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("InterviewMocha.DAL/UpskillingJobRoleModel.cs/IM_DeleteJobRoleM.Exception- CustomerId = " + UserSession.CustomerId + " : " + Ex.ToString());
            }
            return this;

        }

        #endregion

        #region Delete JobRole count
        public UpskillingJobRoleModel GetDeleteJobRoleCount(long JobRoleID)
        {
            UpskillingJobRoleModel model = new UpskillingJobRoleModel();
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                model.EmployeeCount = db.Upskilling_EmployeeToJobRoleMapping.Count(x => x.JobRoleId == JobRoleID && x.Status == 1);
                model.TestCount = db.Upskilling_TestToJobRoleMapping.Count(x => x.JobRoleId == JobRoleID && x.Status == 1);
            }
            return model;
        }
        #endregion

    }

    public class UpskillingJobRoleWrapperModel
    {
        public int recordsTotal { get; set; }
        public List<UpskillingJobRoleModel> UpskillingJobRoleModel { get; set; }

    }
}