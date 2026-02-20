using iMocha.Common;
using iMocha.Web.EDCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace iMocha.Web.Models
{
    public class CandidateStatusModel
    {

        //-----Added by vijay on 11/6/2019 ------------
        public int InitilizeUserSessionListOfCS(long UserId, long CustomerId)
        {
            try
            {

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var CandidateStatusList = db.CandidateStatusMasters.AsNoTracking().Where(x => x.CustomerId == CustomerId && x.Status == 1).Select(y => new CandidateStatusSession { CandidateStatusId = y.CandidateStatusId, CandidateStatus = y.CandidateStatus }).ToList();

                    if (CandidateStatusList != null)
                    {
                        UserSession.CandidateStatus = CandidateStatusList;
                    }
                    else
                    {
                        UserSession.CandidateStatus = new List<CandidateStatusSession>();
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/CandidateStatusModel.cs/GetListOfCSToInitilizeUserSession.Exception- UserId = " + UserId + " : " + Ex.ToString());
            }
            return 0;
        }
        public int CheckCandidateStatusUsedOrNot(long UserId, long CustomerId, CandidateStatusWrapperModel CandidateStatusWrapperM)
        {
            try
            {

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var CandidateTest = db.CandidateTests.AsNoTracking().Any(x => x.CustomerId == CustomerId && x.CandidateStatusId == CandidateStatusWrapperM.CandidateStatusId);
                    var isCandStsInRemoteInterviewSessions = db.RemoteInterviewSessions.AsNoTracking().Any(x => x.CustomerId == CustomerId && x.CandidateStatusId == CandidateStatusWrapperM.CandidateStatusId);
                    if (CandidateTest || isCandStsInRemoteInterviewSessions)//change done for issue 1178
                    {
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/CandidateStatusModel.cs/CheckCandidateStatusUsedOrNot.Exception- UserId = " + UserId + " : " + Ex.ToString());
            }
            return 0;
        }
        public int SaveCandidateStatus(long UserId, long CustomerId, List<CandidateStatusWrapperModel> CandidateStatusWrapperMList)
        {
            try
            {

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var CandidateStatusInDb = db.CandidateStatusMasters.Where(x => x.CustomerId == CustomerId && x.Status == 1);

                    //-----------First mark all candidate status as deleted ------------
                    foreach (var CandidateStatusM in CandidateStatusInDb)
                    {
                        CandidateStatusM.ModifiedBy = UserId;
                        CandidateStatusM.ModifiedOn = DateTime.UtcNow;
                        CandidateStatusM.Status = 3;
                    }

                    foreach (var CandidateStatusWrapperM in CandidateStatusWrapperMList)
                    {
                        var CandidateStatus = CandidateStatusInDb.FirstOrDefault(x => x.CandidateStatusId == CandidateStatusWrapperM.CandidateStatusId);


                        if (CandidateStatus != null)
                        {
                            //------- added candidate status is already present mark it as active-----------
                            CandidateStatus.CandidateStatus = CandidateStatusWrapperM.CandidateStatus;
                            CandidateStatus.ModifiedBy = UserId;
                            CandidateStatus.ModifiedOn = DateTime.UtcNow;
                            CandidateStatus.Status = 1;
                        }
                        else
                        {
                            //------- added candidate status is not present then add new status-----------
                            CandidateStatusMaster CandidateStatusM = new CandidateStatusMaster();
                            CandidateStatusM.CustomerId = CustomerId;
                            CandidateStatusM.CandidateStatus = CandidateStatusWrapperM.CandidateStatus;
                            CandidateStatusM.CreatedBy = UserId;
                            CandidateStatusM.CreatedOn = DateTime.UtcNow;
                            CandidateStatusM.Status = 1;
                            db.CandidateStatusMasters.Add(CandidateStatusM);
                        }
                    }

                    db.SaveChanges();
                    //-----------Initialize user session variable candidat status list-----
                    InitilizeUserSessionListOfCS(UserId, CustomerId);
                    return 1;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web.Models/CandidateStatusModel.cs/SaveCandidateStatus.Exception- UserId = " + UserId + " : " + Ex.ToString());
            }
            return 0;
        }

    }

    public class CandidateStatusWrapperModel
    {
        public long CandidateStatusId { get; set; }
        public string CandidateStatus { get; set; }
    }

}