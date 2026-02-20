using iMocha.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iMocha.DAL
{


    public class LoginDCL
    {
        Database oDB = EnterpriseLibraryContainer.Current.GetInstance<Database>("IMConn");

        #region Login
        /// <summary>
        /// Get login user details, using email and password
        /// </summary>
        /// <param name="Email">Login Email Address</param>
        /// <param name="Password">Password</param>
        /// <returns>table, conatins information about user</returns>
        public DataTable IM_Login(string Email, out int HasTests, out int TotalTest)
        {
            HasTests = 0;
            TotalTest = 0;

            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_AuthenticateUser_PasswordHash"))
            {
                try
                {
                    DataSet LoginDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@Email", DbType.String, Email);
                    oDB.AddOutParameter(ObjCMD, "@HasTests", DbType.Int32, 32);
                    oDB.AddOutParameter(ObjCMD, "@TotalTests", DbType.Int32, 10240000);

                    LoginDataSet = oDB.ExecuteDataSet(ObjCMD);

                    var CheckDBNull = oDB.GetParameterValue(ObjCMD, "@HasTests"); //code updated by gaurav
                    var TotalNoOfTest = oDB.GetParameterValue(ObjCMD, "@TotalTests");

                    if (!(CheckDBNull is DBNull))
                    {
                        HasTests = Convert.ToInt32(CheckDBNull);
                    }

                    if (!(TotalNoOfTest is DBNull))
                    {
                        TotalTest = Convert.ToInt32(TotalNoOfTest);
                    }

                    if (LoginDataSet.Tables.Count > 0 && LoginDataSet.Tables[0].Rows.Count > 0)
                    {
                        return LoginDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/IM_Login.Exception - Email = " + Email + " :" + Ex.ToString());
                }

                return null;
            }
        }

        public DataTable IM_LoginTestReviewer(string Email, string Password)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_AuthenticateTestReviewer"))
            {
                try
                {
                    DataSet LoginDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@EmailId", DbType.String, Email);
                    oDB.AddInParameter(ObjCMD, "@Password", DbType.String, Password);

                    LoginDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (LoginDataSet.Tables.Count > 0 && LoginDataSet.Tables[0].Rows.Count > 0)
                    {
                        return LoginDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/IM_LoginTestReviewer.Exception - Email = " + Email + " & PWD = " + Password + " :" + Ex.ToString());
                }

                return null;
            }
        }

        #endregion

        #region Forgot Password
        /// <summary>
        /// Get password for given Email Address
        /// </summary>
        /// <param name="Email">Login Email Address </param>
        /// <returns>data table, conatins credential detals</returns>
        public DataTable IM_ForgotPassword(string Email)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_AuthenticateUser"))
            {
                try
                {
                    DataSet ForgotPasswordDataset = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@Email", DbType.String, Email);

                    ForgotPasswordDataset = oDB.ExecuteDataSet(ObjCMD);

                    if (ForgotPasswordDataset.Tables.Count > 0 && ForgotPasswordDataset.Tables[0].Rows.Count > 0)
                    {
                        return ForgotPasswordDataset.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/IM_ForgotPassword.Exception - Email = " + Email + " :" + Ex.ToString());
                }

                return new DataTable();
            }
        }

        public DataTable IM_ForgotPasswordTR(string Email)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_ForgotPasswordTestReviewer"))
            {
                try
                {
                    DataSet ForgotPasswordDataset = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@EmailId", DbType.String, Email);

                    ForgotPasswordDataset = oDB.ExecuteDataSet(ObjCMD);

                    if (ForgotPasswordDataset.Tables.Count > 0 && ForgotPasswordDataset.Tables[0].Rows.Count > 0)
                    {
                        return ForgotPasswordDataset.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/IM_ForgotPasswordTR.Exception - Email = " + Email + " :" + Ex.ToString());
                }

                return null;
            }
        }
        #endregion

        #region Google Login

        public DataTable Google_Login(GoogleUserEntity googleUser)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_Google_AuthenticateUser"))
            {
                try
                {
                    DataSet LoginDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@sub", DbType.String, googleUser.sub);
                    oDB.AddInParameter(ObjCMD, "@name", DbType.String, googleUser.name);
                    oDB.AddInParameter(ObjCMD, "@given_name", DbType.String, googleUser.given_name);
                    oDB.AddInParameter(ObjCMD, "@family_name", DbType.String, googleUser.family_name);
                    oDB.AddInParameter(ObjCMD, "@profile", DbType.String, googleUser.profile);
                    oDB.AddInParameter(ObjCMD, "@picture", DbType.String, googleUser.picture);
                    oDB.AddInParameter(ObjCMD, "@email", DbType.String, googleUser.email);
                    oDB.AddInParameter(ObjCMD, "@email_verified", DbType.String, googleUser.email_verified);
                    oDB.AddInParameter(ObjCMD, "@gender", DbType.String, googleUser.gender);
                    oDB.AddInParameter(ObjCMD, "@hd", DbType.String, googleUser.hd);

                    LoginDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (LoginDataSet.Tables.Count > 0 && LoginDataSet.Tables[0].Rows.Count > 0)
                    {
                        return LoginDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/Google_Login.Exception - Email = " + googleUser.email + " :" + Ex.ToString());
                }

                return null;
            }
        }

        public DataTable SaveGoogleUserDetails(long userId, string companyName, string phoneNumber)
        {
            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_Google_UpdateUserDetails"))
            {
                try
                {
                    DataSet LoginDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@UserId", DbType.String, userId);
                    oDB.AddInParameter(ObjCMD, "@CompanyName", DbType.String, companyName);
                    oDB.AddInParameter(ObjCMD, "@PhoneNo", DbType.String, phoneNumber);

                    LoginDataSet = oDB.ExecuteDataSet(ObjCMD);

                    if (LoginDataSet.Tables.Count > 0 && LoginDataSet.Tables[0].Rows.Count > 0)
                    {
                        return LoginDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/SaveGoogleUserDetails.Exception - UserId = " + userId + " :" + Ex.ToString());
                }

                return null;
            }
        }

        #endregion

        public DataTable IM_Login_Passwordless(string Email, out int HasTests, out int TotalTest)
        {
            HasTests = 0;
            TotalTest = 0;

            using (DbCommand ObjCMD = oDB.GetStoredProcCommand("IMMVC_AuthenticateUserPasswordless"))
            {
                try
                {
                    DataSet LoginDataSet = new DataSet();

                    oDB.AddInParameter(ObjCMD, "@Email", DbType.String, Email);
                    oDB.AddOutParameter(ObjCMD, "@HasTests", DbType.Int32, 32);
                    oDB.AddOutParameter(ObjCMD, "@TotalTests", DbType.Int32, 10240000);

                    LoginDataSet = oDB.ExecuteDataSet(ObjCMD);

                    var CheckDBNull = oDB.GetParameterValue(ObjCMD, "@HasTests"); //code updated by gaurav
                    var TotalNoOfTest = oDB.GetParameterValue(ObjCMD, "@TotalTests");

                    if (!(CheckDBNull is DBNull))
                    {
                        HasTests = Convert.ToInt32(CheckDBNull);
                    }

                    if (!(TotalNoOfTest is DBNull))
                    {
                        TotalTest = Convert.ToInt32(TotalNoOfTest);
                    }

                    if (LoginDataSet.Tables.Count > 0 && LoginDataSet.Tables[0].Rows.Count > 0)
                    {
                        return LoginDataSet.Tables[0];
                    }
                }
                catch (Exception Ex)
                {
                    General.ErrorLog("iMocha.DAL/LoginDCL/IM_Login_Passwordless.Exception - Email = " + Email + " :" + Ex.ToString());
                }

                return null;

            }
        }
    }
}
