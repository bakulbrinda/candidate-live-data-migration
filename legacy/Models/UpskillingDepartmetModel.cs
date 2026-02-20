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
    public class UpskillingDepartmetModel
    {
        public long DepartmentID { get; set; }
        public long CustomerID { get; set; }
        public string DepartmentName { get; set; }
        public long CreatedBy { get; set; }

        public string CreatedByEmail { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int Status { get; set; }
        public string CreatedOnString { get; set; }

        public int EmployeeCount { get; set; }
        public int TestCount { get; set; }

        #region Get All Department Data
        public UpskillingDepartmentWrapperModel IM_GetAllDepartmentM(int PageSize, int Offset, string Search = "")
        {
            int totalRecords = 0;
            UpskillingDepartmentWrapperModel model = new UpskillingDepartmentWrapperModel();

            UpskillingDepartmentDCL DepartmentDAL = new UpskillingDepartmentDCL();

            DataTable AllDepartmentDataTable = DepartmentDAL.IM_GetAllDepartment(UserSession.CustomerId, PageSize, Offset, out totalRecords, Search);

            List<UpskillingDepartmetModel> DepartmentList = new List<UpskillingDepartmetModel>();
            if (AllDepartmentDataTable.Rows.Count > 0)
            {
                DepartmentList = (from department in AllDepartmentDataTable.AsEnumerable()
                                  select new UpskillingDepartmetModel()
                                  {
                                      DepartmentID = Convert.ToInt64(department.Field<long>("DepartmentId").ToString()),
                                      DepartmentName = department.Field<string>("DepartmentName").ToString(),
                                      CreatedByEmail = department.Field<string>("Email").ToString(),
                                      CreatedOn = Convert.ToDateTime(department.Field<DateTime>("CreatedOn")),
                                      CreatedOnString = IMTimeZone.ConvertToIMFormat(IMTimeZone.ConvertUTCToTimeZone(UserSession.TimeZone, Convert.ToDateTime(department.Field<DateTime>("CreatedOn")))) ?? "",
                                  }).ToList<UpskillingDepartmetModel>();
            }
            else
            {
                DepartmentList.Add(new UpskillingDepartmetModel());
            }
            model.UpskillDepartmentModel = DepartmentList;
            model.recordsTotal = totalRecords;
            return model;
        }
        #endregion

        #region Save Department
        public int IM_SaveDepartmentM(string DepartmentName)
        {
            Upskilling_DepartmentMaster Department = new Upskilling_DepartmentMaster();
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    //Department.DepartmentName = DepartmentName;
                    Department.DepartmentName= Regex.Replace(DepartmentName, @"[^a-zA-Z0-9-():_&+ ]+", "").Trim();
                    Department.CustomerId = UserSession.CustomerId;
                    Department.CreatedBy = UserSession.UserId;
                    Department.CreatedOn = DateTime.Now;
                    Department.Status = 1;
                    db.Upskilling_DepartmentMaster.Add(Department);
                    db.SaveChanges();

                    return 1;
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.DAL/UpskillingDepartmentModel.cs/IM_SaveDepartmentM.Exception- CustomerId = " + UserSession.CustomerId + " : " + ex.ToString());
            }
            return 0;
        }
        #endregion

        #region Edit Department Name
        public UpskillingDepartmetModel IM_EditDepartmentM(string DepartmentName, long DepartmentID)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var Department = db.Upskilling_DepartmentMaster.FirstOrDefault(x => x.DepartmentId == DepartmentID);
                    Department.DepartmentName= Regex.Replace(DepartmentName, @"[^a-zA-Z0-9-():_&+ ]+", "").Trim();
                    //Department.DepartmentName = DepartmentName;
                    Department.ModifiedBy = UserSession.UserId;
                    Department.ModifiedOn = DateTime.UtcNow;
                    db.SaveChanges();

                    return this;
                }
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.DAL/UpskillingDepartmentModel.cs/IM_EditDepartmentM.Exception- CustomerId = " + UserSession.CustomerId + " : " + ex.ToString());
            }
            return this;
        }

        #endregion

        #region Delete Department Name
        public UpskillingDepartmetModel IM_DeleteDepartmentM(long DepartmentID)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var Department = db.Upskilling_DepartmentMaster.FirstOrDefault(x => x.DepartmentId == DepartmentID);
                    if (Department != null)
                    {
                        Department.Status = 3;
                        Department.ModifiedBy = UserSession.UserId;
                        Department.ModifiedOn = DateTime.UtcNow;
                        db.SaveChanges();
                        return this;
                    }
                }
                return this;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.DAL/UpskillingDepartmentModel.cs/IM_DeleteDepartmentM.Exception- CustomerId = " + UserSession.CustomerId + " : " + ex.ToString());
            }
            return this;

        }

        #endregion
        #region Delete department count
        public UpskillingDepartmetModel GetDeleteDepartmentCount(long DepartmentId)
        {
            UpskillingDepartmetModel model = new UpskillingDepartmetModel();
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                model.EmployeeCount = db.Upskilling_EmployeeToDepartmentMapping.Count(x => x.DepartmentId == DepartmentId && x.Status == 1);
                model.TestCount = db.Upskilling_TestToDepartmentMapping.Count(x => x.DepartmentId == DepartmentId && x.Status == 1);
            }
            return model;
        }
        #endregion

    }

    public class UpskillingDepartmentWrapperModel
    {

        public int recordsTotal { get; set; }
        public List<UpskillingDepartmetModel> UpskillDepartmentModel { get; set; }

    }

}