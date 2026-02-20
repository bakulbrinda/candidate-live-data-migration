using iMocha.Common;
using iMocha.Web.EDCL;
using OpenAI_API.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel;
using System.Linq;
using System.Web;

namespace iMocha.Web.Models
{
    public class PerformanceCategoryModel
    {
        //-------------Report Performance Category Model added by vijay -----------
        public long TestId { get; set; }

        public int? CEFRAIWriting { get; set; }
        public int? CEFRAISpeaking { get; set; }
        public List<PerformanceCategory> PerformanceCategoryList { get; set; }
        public int? SkillEarnedvalidity { get; set; }
        public int? EmployeeViewReport { get; set; }
        public int? SkillStrength { get; set; }
        public int? SkillWeakness { get; set; }
        public List<CEFRAISpeakingWeightageParameter> CEFRAISpeakingWeightageParameters { get; set; }
        public List<CEFRAIWritingWeightageParameter> CEFRAIWritingWeightageParameters { get; set; }

        public PerformanceCategoryModel()
        {
            TestId = 0;
            PerformanceCategoryList = new List<PerformanceCategory>();
        }

        public int CheckPerformanceCategoryType(long TestId)
        {
            try
            {

                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;
                    return db.TestSettings.FirstOrDefault(x => x.TestId == TestId).PerformanceCategory ?? 0;
                }

            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/CheckPerformanceCategoryType().Exception - TestId = " + TestId + " : " + Ex.ToString());
            }
            return 0;
        }
        public int CheckCutOffForTest(long TestId)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;
                    return db.CustTests.FirstOrDefault(x => x.TestId == TestId).CutOff ?? 0;
                }

            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/CheckCutOffForTest().Exception - TestId = " + TestId + " : " + Ex.ToString());
            }
            return 0;
        }
        public int SavePerformanceCategoryForTest(PerformanceCategoryModel model)
        {
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    var CEFR = db.TestSettings.FirstOrDefault(x => x.TestId == model.TestId);
                    CEFR.CEFRAIWriting = model.CEFRAIWriting;
                    CEFR.CEFRAISpeaking = model.CEFRAISpeaking;
                    CEFR.SkillEarnedValidity = model.SkillEarnedvalidity;
                    CEFR.EmployeeViewReport = model.EmployeeViewReport;
                    CEFR.SkillStrength = model.SkillStrength;
                    CEFR.SkillWeakness = model.SkillWeakness;
                    CEFR.ModifiedOn = DateTime.Now;
                    CEFR.ModifiedBy = UserSession.UserId;
                    db.SaveChanges();

                    ////Add Or Update CEFRAiSpeaking & CEFRAiWriting Parameters
                    addUpdateCEFRAiSpeakingParams(model, db);
                    addUpdateCEFRAiWritingParams(model, db);

                    var reportPerformanceCatList = db.ReportPerformanceCategories.Where(x => x.TestId == model.TestId).ToList();
                    //var skillEarnedValidity = db.TestSettings.AsNoTracking().Where(x => x.TestId == model.TestId).FirstOrDefault();
                    //skillEarnedValidity.SkillEarnedValidity = model.SkillEarnedvalidity;
                    //skillEarnedValidity.EmployeeViewReport = model.EmployeeViewReport;
                    //db.SaveChanges();
                    if (reportPerformanceCatList.Count!= 0)
                    {
                        //--------------case 1 -------------
                        if (reportPerformanceCatList.Count == model.PerformanceCategoryList.Count())
                        {
                            for (int i = 0; i < reportPerformanceCatList.Count; i++)
                            {

                                reportPerformanceCatList[i].PerformanceCategory = model.PerformanceCategoryList[i].name;
                                reportPerformanceCatList[i].Color = model.PerformanceCategoryList[i].color;
                                reportPerformanceCatList[i].MinPercentage = model.PerformanceCategoryList[i].minpercentage;
                                reportPerformanceCatList[i].MaxPercentage = model.PerformanceCategoryList[i].maxpercentage;
                                reportPerformanceCatList[i].ModifiedBy = UserSession.UserId;
                                reportPerformanceCatList[i].ModifiedOn = DateTime.UtcNow;
                                reportPerformanceCatList[i].Status = 1;
                                reportPerformanceCatList[i].Description = model.PerformanceCategoryList[i].Description;

                            }
                            db.SaveChanges();
                            var ModifiedOn1 = db.CustTests.FirstOrDefault(x => x.TestId == model.TestId);
                            ModifiedOn1.ModifiedOn = DateTime.Now;
                            ModifiedOn1.ModifiedBy = UserSession.UserId;
                            db.SaveChanges();
                            return 1;
                        }
                        //--------------case 2-------------
                        if (reportPerformanceCatList.Count > model.PerformanceCategoryList.Count)
                        {
                            for (int i = 0; i < model.PerformanceCategoryList.Count; i++)
                            {

                                reportPerformanceCatList[i].PerformanceCategory = model.PerformanceCategoryList[i].name;
                                reportPerformanceCatList[i].Color = model.PerformanceCategoryList[i].color;
                                reportPerformanceCatList[i].MinPercentage = model.PerformanceCategoryList[i].minpercentage;
                                reportPerformanceCatList[i].MaxPercentage = model.PerformanceCategoryList[i].maxpercentage;
                                reportPerformanceCatList[i].ModifiedBy = UserSession.UserId;
                                reportPerformanceCatList[i].ModifiedOn = DateTime.UtcNow;
                                reportPerformanceCatList[i].Status = 1;
                                reportPerformanceCatList[i].Description = model.PerformanceCategoryList[i].Description;
                            }

                            for (int i = model.PerformanceCategoryList.Count; i < reportPerformanceCatList.Count; i++)
                            {
                                reportPerformanceCatList[i].ModifiedBy = UserSession.UserId;
                                reportPerformanceCatList[i].ModifiedOn = DateTime.UtcNow;
                                reportPerformanceCatList[i].Status = 3;
                            }
                            db.SaveChanges();
                            var ModifiedOn2 = db.CustTests.FirstOrDefault(x => x.TestId == model.TestId);
                            ModifiedOn2.ModifiedOn = DateTime.Now;
                            ModifiedOn2.ModifiedBy = UserSession.UserId;
                            db.SaveChanges();
                            return 1;
                        }
                        //--------------case 3-------------
                        if (reportPerformanceCatList.Count < model.PerformanceCategoryList.Count)
                        {
                            for (int i = 0; i < reportPerformanceCatList.Count; i++)
                            {

                                reportPerformanceCatList[i].PerformanceCategory = model.PerformanceCategoryList[i].name;
                                reportPerformanceCatList[i].Color = model.PerformanceCategoryList[i].color;
                                reportPerformanceCatList[i].MinPercentage = model.PerformanceCategoryList[i].minpercentage;
                                reportPerformanceCatList[i].MaxPercentage = model.PerformanceCategoryList[i].maxpercentage;
                                reportPerformanceCatList[i].ModifiedBy = UserSession.UserId;
                                reportPerformanceCatList[i].ModifiedOn = DateTime.UtcNow;
                                reportPerformanceCatList[i].Status = 1;
                                reportPerformanceCatList[i].Description = model.PerformanceCategoryList[i].Description;
                            }

                            for (int i = reportPerformanceCatList.Count; i < model.PerformanceCategoryList.Count; i++)
                            {

                                ReportPerformanceCategory rpc = new ReportPerformanceCategory();
                                rpc.TestId = model.TestId;
                                rpc.PerformanceCategory = model.PerformanceCategoryList[i].name;
                                rpc.Color = model.PerformanceCategoryList[i].color;
                                rpc.MinPercentage = model.PerformanceCategoryList[i].minpercentage;
                                rpc.MaxPercentage = model.PerformanceCategoryList[i].maxpercentage;
                                rpc.CreatedBy = UserSession.UserId;
                                rpc.CreatedOn = DateTime.UtcNow;
                                rpc.Status = 1;
                                rpc.Description = model.PerformanceCategoryList[i].Description;
                                db.ReportPerformanceCategories.Add(rpc);
                            }

                            db.SaveChanges();
                            var ModifiedOn3 = db.CustTests.FirstOrDefault(x => x.TestId == model.TestId);
                            ModifiedOn3.ModifiedOn = DateTime.Now;
                            ModifiedOn3.ModifiedBy = UserSession.UserId;
                            db.SaveChanges();
                            return 1;
                        }

                    }
                    else
                    {
                        var testSetting = db.TestSettings.FirstOrDefault(x => x.TestId == model.TestId);
                        testSetting.PerformanceCategory = 1;

                        foreach (var obj in model.PerformanceCategoryList)
                        {

                            ReportPerformanceCategory rpc = new ReportPerformanceCategory();
                            rpc.TestId = model.TestId;
                            rpc.PerformanceCategory = obj.name;
                            rpc.Color = obj.color;
                            rpc.MinPercentage = obj.minpercentage;
                            rpc.MaxPercentage = obj.maxpercentage;
                            rpc.CreatedBy = UserSession.UserId;
                            rpc.CreatedOn = DateTime.UtcNow;
                            rpc.Status = 1;
                            rpc.Description = obj.Description;
                            db.ReportPerformanceCategories.Add(rpc);

                        }
                    }

                    db.SaveChanges();
                    var ModifiedOn = db.CustTests.FirstOrDefault(x => x.TestId == model.TestId);
                    ModifiedOn.ModifiedOn = DateTime.Now;
                    ModifiedOn.ModifiedBy = UserSession.UserId;
                    db.SaveChanges();
                    return 1;
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/SavePerformanceCategoryForTest().Exception - TestId = " + model.TestId + " : " + Ex.ToString());
            }
            return 0;
        }

        /// <summary>
        /// Add Update CEFR AiSpeaking Params
        /// </summary>
        /// <param name="model"></param>
        /// <param name="db"></param>
        private static void addUpdateCEFRAiSpeakingParams(PerformanceCategoryModel model, SEOVellyEntities db)
        {
            if (model.CEFRAISpeakingWeightageParameters != null && model.CEFRAISpeakingWeightageParameters.Any())
            {
                var dbExistingParams = db.CEFRAISpeakingWeightageParameters.Where(x => x.TestId == model.TestId && x.Status == 1);
                foreach (var item in model.CEFRAISpeakingWeightageParameters)
                {
                    var param = dbExistingParams?.FirstOrDefault(x => x.ParameterName.ToLower() == item.ParameterName.ToLower());
                    if (param != null) ////update existingone
                    {
                        param.ParameterValue = item.ParameterValue;
                        param.ParameterName = item.ParameterName;
                        param.ModifiedBy = UserSession.UserId;
                        param.ModifiedOn = DateTime.Now;
                        param.Status = 1;
                    }
                    else
                    {
                        db.CEFRAISpeakingWeightageParameters.Add(item);////Add new 
                    }
                }
                db.SaveChanges();
            }
        }

        /// <summary>
        /// add Update CEFR AiWriting Params
        /// </summary>
        /// <param name="model"></param>
        /// <param name="db"></param>
        private static void addUpdateCEFRAiWritingParams(PerformanceCategoryModel model, SEOVellyEntities db)
        {
            if (model.CEFRAIWritingWeightageParameters != null && model.CEFRAIWritingWeightageParameters.Any())
            {
                var dbExistingParams = db.CEFRAIWritingWeightageParameters.Where(x => x.TestId == model.TestId && x.Status == 1);
                foreach (var item in model.CEFRAIWritingWeightageParameters)
                {
                    var param = dbExistingParams?.FirstOrDefault(x => x.ParameterName.ToLower() == item.ParameterName.ToLower());
                    if (param != null) ////update existingone
                    {
                        param.ParameterValue = item.ParameterValue;
                        param.ParameterName = item.ParameterName;
                        param.ModifiedBy = UserSession.UserId;
                        param.ModifiedOn = DateTime.Now;
                        param.Status = 1;
                    }
                    else
                    {
                        db.CEFRAIWritingWeightageParameters.Add(item);////Add new 
                    }
                }
                db.SaveChanges();
            }
        }

        public List<PerformanceCategory> GetAllPerformanceCategoryList(long TestId, int CategoryType = 1)
        {

            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;
                    var skillEarnedValidity = db.TestSettings.AsNoTracking().Where(x => x.TestId == TestId).FirstOrDefault();
                    if (skillEarnedValidity != null)
                    {
                        this.SkillEarnedvalidity = skillEarnedValidity.SkillEarnedValidity;
                        this.EmployeeViewReport= skillEarnedValidity.EmployeeViewReport;
                        this.SkillStrength=skillEarnedValidity.SkillStrength ?? 75;
                        this.SkillWeakness = skillEarnedValidity.SkillWeakness ?? 50;
                    }
                    if (CategoryType == 1)
                    {
                        var reportPerformanceCatList = db.ReportPerformanceCategories.Where(x => x.TestId == TestId && x.Status == 1)
                            .Select(x => new PerformanceCategory() { name = x.PerformanceCategory, color = x.Color, minpercentage = x.MinPercentage ?? 0, maxpercentage = x.MaxPercentage ?? 0, Description = x.Description })
                            .OrderBy(x => x.minpercentage)
                            .ToList();

                        return reportPerformanceCatList;
                    }

                    if (CategoryType == 0)
                    {
                        List<PerformanceCategory> reportPerformanceCatList = new List<PerformanceCategory>();
                        PerformanceCategory cat1 = new PerformanceCategory();
                        cat1.name = "Beginner";
                        cat1.color = "f86771";
                        cat1.minpercentage = 0;
                        cat1.maxpercentage = 25;
                        reportPerformanceCatList.Add(cat1);
                        PerformanceCategory cat2 = new PerformanceCategory();
                        cat2.name = "Intermediate";
                        cat2.color = "ffc067";
                        cat2.minpercentage = 26;
                        cat2.maxpercentage = 50;
                        reportPerformanceCatList.Add(cat2);
                        PerformanceCategory cat3 = new PerformanceCategory();
                        cat3.name = "Experienced";
                        cat3.color = "28c8f1";
                        cat3.minpercentage = 51;
                        cat3.maxpercentage = 75;
                        reportPerformanceCatList.Add(cat3);
                        PerformanceCategory cat4 = new PerformanceCategory();
                        cat4.name = "Proficient";
                        cat4.color = "9fd290";
                        cat4.minpercentage = 76;
                        cat4.maxpercentage = 100;
                        reportPerformanceCatList.Add(cat4);

                        return reportPerformanceCatList;
                    }

                    if (CategoryType == 2)
                    {
                        int CutOff = CheckCutOffForTest(TestId);
                        List<PerformanceCategory> reportPerformanceCatList = new List<PerformanceCategory>();
                        PerformanceCategory cat1 = new PerformanceCategory();
                        cat1.name = "Fail";
                        cat1.color = "f86771";
                        cat1.minpercentage = 0;
                        cat1.maxpercentage = CutOff - 1;
                        reportPerformanceCatList.Add(cat1);
                        PerformanceCategory cat2 = new PerformanceCategory();
                        cat2.name = "Pass";
                        cat2.color = "9fd290";
                        cat2.minpercentage = CutOff;
                        cat2.maxpercentage = 100;
                        reportPerformanceCatList.Add(cat2);

                        return reportPerformanceCatList;
                    }
                }

            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/GetAllPerformanceCategoryList().Exception - TestId = " + TestId + " : " + Ex.ToString());
            }
            return new List<PerformanceCategory>();
        }

        public PerformanceCategoryModel GetAllPerformanceCategory(long TestId, int CategoryType = 1)
        {
            PerformanceCategoryModel model = new PerformanceCategoryModel();
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;
                    var skillEarnedValidity = db.TestSettings.Where(x => x.TestId == TestId).FirstOrDefault();
                    if (skillEarnedValidity != null)
                    {
                        model.SkillEarnedvalidity = skillEarnedValidity.SkillEarnedValidity;
                        model.EmployeeViewReport = skillEarnedValidity.EmployeeViewReport;
                    }
                    if (CategoryType == 1)
                    {
                        model.PerformanceCategoryList = db.ReportPerformanceCategories.Where(x => x.TestId == TestId && x.Status == 1).Select(x => new PerformanceCategory() { name = x.PerformanceCategory, color = x.Color, minpercentage = x.MinPercentage ?? 0, maxpercentage = x.MaxPercentage ?? 0 }).OrderBy(e => e.minpercentage).ToList();
                        return model;
                    }

                    if (CategoryType == 0)
                    {

                        PerformanceCategory cat1 = new PerformanceCategory();
                        cat1.name = "Beginner";
                        cat1.color = "f86771";
                        cat1.minpercentage = 0;
                        cat1.maxpercentage = 25;
                        model.PerformanceCategoryList.Add(cat1);
                        PerformanceCategory cat2 = new PerformanceCategory();
                        cat2.name = "Intermediate";
                        cat2.color = "ffc067";
                        cat2.minpercentage = 26;
                        cat2.maxpercentage = 50;
                        model.PerformanceCategoryList.Add(cat2);
                        PerformanceCategory cat3 = new PerformanceCategory();
                        cat3.name = "Experienced";
                        cat3.color = "28c8f1";
                        cat3.minpercentage = 51;
                        cat3.maxpercentage = 75;
                        model.PerformanceCategoryList.Add(cat3);
                        PerformanceCategory cat4 = new PerformanceCategory();
                        cat4.name = "Proficient";
                        cat4.color = "9fd290";
                        cat4.minpercentage = 76;
                        cat4.maxpercentage = 100;
                        model.PerformanceCategoryList.Add(cat4);

                        return model;
                    }

                    if (CategoryType == 2)
                    {
                        int CutOff = CheckCutOffForTest(TestId);
                        PerformanceCategoryModel reportPerformanceCatList = new PerformanceCategoryModel();
                        PerformanceCategory cat1 = new PerformanceCategory();
                        cat1.name = "Fail";
                        cat1.color = "f86771";
                        cat1.minpercentage = 0;
                        cat1.maxpercentage = CutOff - 1;
                        reportPerformanceCatList.PerformanceCategoryList.Add(cat1);
                        PerformanceCategory cat2 = new PerformanceCategory();
                        cat2.name = "Pass";
                        cat2.color = "9fd290";
                        cat2.minpercentage = CutOff;
                        cat2.maxpercentage = 100;
                        reportPerformanceCatList.PerformanceCategoryList.Add(cat2);

                        return model;
                    }

                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/GetAllPerformanceCategoryList().Exception - TestId = " + TestId + " : " + Ex.ToString());
            }
            return new PerformanceCategoryModel();
        }
        public bool IM_GetAIQuetionType(long TestId)
        {
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                db.Configuration.AutoDetectChangesEnabled = false;
                var data = db.CustTestSections.AsNoTracking().Where(x => x.TestId == TestId && (x.SectionTypeId == 6 || x.SectionTypeId == 7) && x.Status == 1);
                return data.Any();
            }
        }
        public PerformanceCategoryModel IM_GetCEFRSetting(long TestId)
        {
            PerformanceCategoryModel Model = new PerformanceCategoryModel();
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                db.Configuration.AutoDetectChangesEnabled = false;
                var data = db.TestSettings.AsNoTracking().FirstOrDefault(x => x.TestId == TestId);
                Model.CEFRAIWriting = data.CEFRAIWriting ?? 0;
                Model.CEFRAISpeaking = data.CEFRAISpeaking ?? 0;
                return Model;
            }
        }

        public bool IsTestWithAIQuestionType(long TestId, int SectionTypeId)
        {
            using (SEOVellyEntities db = new SEOVellyEntities())
            {
                db.Configuration.AutoDetectChangesEnabled = false;
                var data = db.CustTestSections.AsNoTracking().Where(x => x.TestId == TestId && (x.SectionTypeId == SectionTypeId) && x.Status == 1);
                return data == null ? false : data.Any();
            }
        }

        public List<CEFRAISpeakingWeightageParameter> GetCEFRAiSpeakingWeightageParameters(long TestId)
        {
            List<CEFRAISpeakingWeightageParameter> parameters = new List<CEFRAISpeakingWeightageParameter>();
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;
                    parameters = db.CEFRAISpeakingWeightageParameters.Where(x => x.TestId == TestId && x.Status == 1).ToList();

                    if (parameters == null || parameters.Any() == false) //// Set default 
                    {
                        parameters.Add(new CEFRAISpeakingWeightageParameter() { CEFRAISpeakingWeightageParameterId = 0, ParameterValue = 15, ParameterName = "Phonological Control" });
                        parameters.Add(new CEFRAISpeakingWeightageParameter() { CEFRAISpeakingWeightageParameterId = 0, ParameterValue = 20, ParameterName = "Grammar" });
                        parameters.Add(new CEFRAISpeakingWeightageParameter() { CEFRAISpeakingWeightageParameterId = 0, ParameterValue = 15, ParameterName = "Comprehension" });
                        parameters.Add(new CEFRAISpeakingWeightageParameter() { CEFRAISpeakingWeightageParameterId = 0, ParameterValue = 30, ParameterName = "Vocabulary Score" });
                        parameters.Add(new CEFRAISpeakingWeightageParameter() { CEFRAISpeakingWeightageParameterId = 0, ParameterValue = 20, ParameterName = "Fluency" });
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/GetAllPerformanceCategoryList().Exception - TestId = " + TestId + " : " + Ex.ToString());
            }

            return parameters;
        }

        public List<CEFRAIWritingWeightageParameter> GetCEFRAiWritingWeightageParameters(long TestId)
        {
            List<CEFRAIWritingWeightageParameter> parameters = new List<CEFRAIWritingWeightageParameter>();
            try
            {
                using (SEOVellyEntities db = new SEOVellyEntities())
                {
                    db.Configuration.AutoDetectChangesEnabled = false;
                    parameters = db.CEFRAIWritingWeightageParameters.Where(x => x.TestId == TestId && x.Status == 1).ToList();

                    if (parameters == null || parameters.Any() == false)  //// Set default 
                    {
                        parameters.Add(new CEFRAIWritingWeightageParameter() { CEFRAIWritingWeightageParameterId = 0, ParameterValue = 10, ParameterName = "Vocabulary" });
                        parameters.Add(new CEFRAIWritingWeightageParameter() { CEFRAIWritingWeightageParameterId = 0, ParameterValue = 20, ParameterName = "Grammar" });
                        parameters.Add(new CEFRAIWritingWeightageParameter() { CEFRAIWritingWeightageParameterId = 0, ParameterValue = 30, ParameterName = "Comprehension" });
                        parameters.Add(new CEFRAIWritingWeightageParameter() { CEFRAIWritingWeightageParameterId = 0, ParameterValue = 10, ParameterName = "Orthographic Control" });
                        parameters.Add(new CEFRAIWritingWeightageParameter() { CEFRAIWritingWeightageParameterId = 0, ParameterValue = 20, ParameterName = "Coherence & Cohesion" });
                        parameters.Add(new CEFRAIWritingWeightageParameter() { CEFRAIWritingWeightageParameterId = 0, ParameterValue = 10, ParameterName = "Thematic Development" });
                    }
                }
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Web/Models/PerformanceCategoryModel.cs/GetCEFRAiWritingParameters().Exception - TestId = " + TestId + " : " + Ex.ToString());
            }
            return parameters;
        }

    }
    public class PerformanceCategory
    {
        public string name { get; set; }
        public int minpercentage { get; set; }
        public int maxpercentage { get; set; }
        public string color { get; set; }
        public long badge { get; set; }
        public int? SkillEarnedvalidity { get; set; }
        public string Description { get; set; }

    }
}