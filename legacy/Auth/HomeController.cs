using iMocha.Common;
using iMocha.Web.Models;
using iMocha.Web.Models.HubSpot;
using iMocha.Web.Models.SSO;
using iMocha.Web.Models.UserPermission;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.UI;

namespace iMocha.Web.Controllers
{
	public static class ViewExtensions
	{
		public static string RenderToString(this PartialViewResult partialView)
		{
			var httpContext = HttpContext.Current;

			if (httpContext == null)
			{
				throw new NotSupportedException("An HTTP context is required to render the partial view to a string");
			}

			var controllerName = httpContext.Request.RequestContext.RouteData.Values["controller"].ToString();

			var controller = (ControllerBase)ControllerBuilder.Current.GetControllerFactory().CreateController(httpContext.Request.RequestContext, controllerName);

			var controllerContext = new ControllerContext(httpContext.Request.RequestContext, controller);

			var view = ViewEngines.Engines.FindPartialView(controllerContext, partialView.ViewName).View;

			var sb = new StringBuilder();

			using (var sw = new StringWriter(sb))
			{
				using (var tw = new HtmlTextWriter(sw))
				{
					view.Render(new ViewContext(controllerContext, view, partialView.ViewData, partialView.TempData, tw), tw);
				}
			}

			return sb.ToString();
		}
	}
	public class HomeController : Controller
	{
		// GET: Home
		public ActionResult Index(string Url)
		{
			string redirectUrl = !string.IsNullOrWhiteSpace(Request.QueryString["redirectUrl"]) ? HttpUtility.UrlDecode(Request.QueryString["redirectUrl"]) : string.Empty;

			List<string> redirectParts = new List<string>();

			if (!string.IsNullOrWhiteSpace(redirectUrl))
			{
				// Remove leading/trailing slashes and replace multiple slashes with a single slash
				redirectUrl = Regex.Replace(redirectUrl.Trim('/'), "/+", "/");
				// Split the URL into parts
				redirectParts = redirectUrl.Split('/').ToList();
			}
			if (TryRetrieveLoginModelFromCookies(out LoginModel login))
			{
				LoginModel Model = new LoginModel();
				Model = login.IM_Login();

				if (Model != null && Model.Status == 1)
				{
					try
					{
						var h = new HBContactModel();
						var result = h.CreateUpdateCurrentLoginContactAsync();
					}
					catch (Exception ex)
					{
						General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Login.Exception (Hubspot) - Email = " + login.EmailId + " : " + ex.ToString());
					}

					Model.EmailId = login.EmailId;
					Model.RememberMe = login.RememberMe;

					login.SetPermissions(UserSession.UserId);

					////////----reviewer redirect to the pending for review tab
					if (!UserPermissionSessionModel.CREATE_TEST && UserSession.RoleId == 9 && UserPermissionSessionModel.REVIEW_REPORT && !UserPermissionSessionModel.ASSIGN_REVIEWER)
					{
						if (UserSession.LastSignedin == 0)
						{
							return RedirectToAction("ChangePassword", "MySettings");
						}
						else
						{
							return RedirectToAction("PendingForReview", "ReviewReports");
						}

					}
					if (UserSession.AccountType == 2)
					{

						if (UserSession.LastSignedin == 0)
						{
							return RedirectToAction("ChangePassword", "MySettings");
						}
						else
						{
							//Redirect to the specified controller and action
							if (redirectParts.Count > 0)
								return RedirectToAction(redirectParts[1], redirectParts[0]);

							return RedirectToAction("Index", "Analytics");
						}

					}

					if (UserSession.RoleId == 3 || UserSession.RoleId == 7 || UserSession.RoleId == 13)
					{

						if (UserSession.LastSignedin == 0)
						{
							return RedirectToAction("ChangePassword", "MySettings");
						}
						else
						{
							return PartialView("_Home");
						}

					}

					else
					{
						if (Model.HasTests == 0)
						{

							if (UserSession.LastSignedin == 0)
							{
								return RedirectToAction("ChangePassword", "MySettings");
							}
							else
							{
								return RedirectToAction("Index", "ReadyToUseTest");
							}

						}
						else
						{
							//code added by gaurav
							if (Session["Url"] != null && Session["Url"].ToString() != "")
							{
								return RedirectPermanent(Session["Url"].ToString());
							}
							else
							{

								if (UserSession.LastSignedin == 0)
								{
									return RedirectToAction("ChangePassword", "MySettings");
								}
								else
								{
									return RedirectToAction("Index", "Analytics");
								}

							}
						}
					}
				}
				else
				{
					if (Model == null)
					{
						Model = new LoginModel();
						Model.Status = 5;
					}

					return View("index", Model);
				}
				//return RedirectToActionPermanent("Login", new LoginModel
				//{
				//    EmailId = cookieObject.e,
				//    Password = cookieObject.p,
				//    RememberMe = 1
				//});
			}

			if (!string.IsNullOrEmpty(Url) && Url.Contains("interviewmocha.com"))      //&& Url.Contains("interviewmocha.com")
			{
				Session["Url"] = HttpUtility.UrlDecode(Url);
			}

			if (UserSession.UserId > 0)
			{
				//--- Changed by vijay UserPermissionSessionModel.CREATE_EDIT_COPY_TEST to UserPermissionSessionModel.CREATE_TEST---
				if (UserSession.AccountType == 2)
				{
					//Redirect to the specified controller and action
					if (redirectParts.Count > 0)
						return RedirectToAction(redirectParts[1], redirectParts[0]);

					return RedirectToAction("Index", "Analytics");
				}
				if (UserSession.RoleId == 3 || UserSession.RoleId == 7 || UserSession.RoleId == 13)
				{
					return PartialView("_Home");
				}
				else
				{
					if (UserPermissionSessionModel.CREATE_TEST)
					{
						// If user already login and want to login again from other tab with same browser                        
						return RedirectToAction("Index", "Analytics");
					}
					else
					{
						return RedirectToAction("Index", "ReadyToUseTest");
					}
				}
			}
			return View(new LoginModel());
		}

		[Route("reset-password")]
		public ActionResult ResetPassword()
		{
			return View();
		}

		[Route("verify-user")]
		public ActionResult VerifyUser()
		{
			return View();
		}

		public ActionResult VerifyThankYou()
		{
			return View();
		}

		public ActionResult Google()
		{
			string securityToken = ImGoogleAuthenticationModel.GenerateAntiForgeryStateToken();
			string url = ImGoogleAuthenticationModel.GetAuthenticationRequestUrl(securityToken);

			return RedirectPermanent(url);
		}

		public ActionResult GoogleSuccess()
		{
			if (Request == null) return Json("0", JsonRequestBehavior.AllowGet);



			var state = Request.QueryString["state"] != null ? Request.QueryString["state"].Trim() : string.Empty;

			var code = Request.QueryString["code"] != null ? Request.QueryString["code"].Trim() : string.Empty;
			var token = Request.QueryString["token"] != null ? Request.QueryString["token"].Trim() : string.Empty;
			var error = Request.QueryString["error"] != null ? Request.QueryString["error"].Trim() : string.Empty;

			if (!string.IsNullOrEmpty(code))
			{
				IMTokenResponce tokenResponce = ImGoogleAuthenticationModel.ExchangeCodeForAccessTokenAndIDToken(code);

				if (tokenResponce?.access_token == null)
				{

					return RedirectPermanent("/Home");
				}

				GoogleUserEntity googleUser = ImGoogleAuthenticationModel.ObtainUserInformationByIDToken(tokenResponce);


				var isvalidUser = ImGoogleAuthenticationModel.AuthenticateIMUser(googleUser);
				LoginModel Model = new LoginModel();
				if (isvalidUser)
				{
					var usermaster = ImGoogleAuthenticationModel.GetUserByEmail(googleUser);

					string PWd = IMEncryptDecrypt.Decrypt(usermaster.Password);

					var LoginM = new LoginModel()
					{
						EmailId = usermaster.Email,
						Password = PWd
					};


					try
					{
						Model = LoginM.IM_Login();

						if (Model != null && Model.Status == 1)
						{
							try
							{
								var h = new HBContactModel();

								var result = h.CreateUpdateCurrentLoginContactAsync();

							}
							catch (Exception ex)
							{
								General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Login.Exception (Hubspot) - Email = " + LoginM.EmailId + " : " + ex.ToString());
							}

							Model.EmailId = LoginM.EmailId;
							Model.RememberMe = LoginM.RememberMe;

							LoginM.SetPermissions(UserSession.UserId);

							//If user has selected the option of remember me
							if (Model.RememberMe == 1)
							{
								var cookieValue = RememberMeObject.GetRememberMeCookieValue(LoginM.EmailId, LoginM.Password, "local");

								var cookie = Request.Cookies["n"] != null ? Request.Cookies["n"] : new HttpCookie("n");

								cookie.Value = cookieValue;
								cookie.Expires = DateTime.Now.AddDays(15);
								Response.Cookies.Add(cookie);
							}
							if (UserSession.AccountType == 2)
							{
								return RedirectToAction("Index", "Analytics");
							}
							if (UserSession.RoleId == 3 || UserSession.RoleId == 7 || UserSession.RoleId == 13)
							{
								return RedirectToAction("Index", "Dashboard");
							}
							else
							{
								if (!UserPermissionSessionModel.CREATE_TEST)
								{
									return RedirectToAction("Tests", "MyTests");
								}

								if (Model.HasTests == 0)
								{
									return RedirectToAction("Index", "ReadyToUseTest");
								}
								else
								{
									//code added by gaurav
									if (Session["Url"] != null && Session["Url"].ToString() != "")
									{
										return RedirectPermanent(Session["Url"].ToString());
									}
									else
									{
										return RedirectToAction("Index", "Analytics");
									}
								}
							}
						}
						else
						{
							if (Model == null)
							{
								Model = new LoginModel();
								Model.Status = 5;
							}

							return View("index", Model);
						}
					}
					catch (Exception Ex)
					{
						General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Login.Exception - Email = " + LoginM.EmailId + " & PWd = " + LoginM.Password + " : " + Ex.ToString());
					}
					Model.Status = 5;
					return View("index", Model);
				}

				Model.Status = 5;
				return View("index", Model);
			}

			if (!string.IsNullOrEmpty(error))
			{
				return RedirectPermanent("/Home");
			}

			return RedirectPermanent("/Home");
		}

		public ActionResult GoogleUser()
		{
			return View();
		}

		public JsonResult SaveGoogleUser(string companyName, string phoneNumber)
		{
			bool redirect = false;

			redirect = ImGoogleAuthenticationModel.SaveGoogleUserDetails(UserSession.UserId, companyName, phoneNumber);

			return Json(redirect, JsonRequestBehavior.AllowGet);
		}

		public ActionResult TestReviewer()
		{
			return View(new LoginModel());
		}

		[HttpPost]
		[ValidateInput(false)]
		public ActionResult EmailPasswordLogin(LoginModel LoginM)
		{
			LoginModel Model = new LoginModel();
			LoginM.EmailId = LoginModel.GetEmailAddress(LoginM.Identifier);

			try
			{

				Model = LoginM.IM_Login();
				//Get user IP address for verify country
				IPModel iPModel = new IPModel();
				iPModel.PopulateCountrySession(Request);

				Model.ProcessState();
				TempData["TrackMixpanelType"] = UserSession.AccountType;
				TempData["TrackSignUpStatus"] = UserSession.SignUpStatus;
				if (Model != null && Model.Status == 1)
				{
					try
					{
						var h = new HBContactModel();

						var result = h.CreateUpdateCurrentLoginContactAsync();

					}
					catch (Exception ex)
					{
						General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Login.Exception (Hubspot) - Email = " + LoginM.EmailId + " : " + ex.ToString());
					}

					//Model.EmailId = LoginM.EmailId;
					Model.RememberMe = LoginM.RememberMe;

					LoginM.SetPermissions(UserSession.UserId);
					UserSession.ShowProductUpdatePopup = true;
					if (UserSession.SignUpStatus == 0)
					{
						return RedirectToAction("Index", "Home");
					}
					//If user has selected the option of remember me
					if (Model.RememberMe == 1)
					{
						var cookieValue = RememberMeObject.GetRememberMeCookieValue(LoginM.EmailId, LoginM.Password, "local");

						var cookie = Request.Cookies["n"] != null ? Request.Cookies["n"] : new HttpCookie("n");

						cookie.Value = cookieValue;
						cookie.Expires = DateTime.Now.AddDays(15);
						Response.Cookies.Add(cookie);
					}
					
					///// Group passwaord policy setting change
					if (UserSession.EnforcePasswordChange == 1 && UserSession.IsEnforcePasswordChangeHistoryEnable == 1 && UserSession.ExpectedPasswordExpireDate.Value != null && DateTime.Now.Date > UserSession.ExpectedPasswordExpireDate.Value.Date && !string.IsNullOrWhiteSpace(UserSession.PasswordExpiredLinkId))
					{
						///PasswordPolicySettings/ChangeExpiredPassword?id=AmolJaiswal
						return RedirectToAction("ChangeExpiredPassword", "UserVerification", new { id = UserSession.PasswordExpiredLinkId });
					}

					////////----reviewer redirect to the pending for review tab
					if (!UserPermissionSessionModel.CREATE_TEST && UserSession.RoleId == 9 && UserPermissionSessionModel.REVIEW_REPORT && !UserPermissionSessionModel.ASSIGN_REVIEWER)
					{
						if (UserSession.LastSignedin == 0)
						{
							return RedirectToAction("ChangePassword", "MySettings");
						}
						else
						{
							return RedirectToAction("PendingForReview", "ReviewReports");
						}
					}
					if (UserSession.AccountType == 2)
					{

						if (UserSession.LastSignedin == 0)
						{
							return RedirectToAction("ChangePassword", "MySettings");
						}
						else
						{
							if (UserSession.AccountType == 1)
							{
								return RedirectToAction("Index", "Home");
							}
							return RedirectToAction("Index", "Dashboard");
						}

					}

					if (UserSession.RoleId == 3 || UserSession.RoleId == 7 || UserSession.RoleId == 13)
					{
						if (UserSession.LastSignedin == 0)
						{
							return RedirectToAction("ChangePassword", "MySettings");
						}
						else
						{
							if (UserSession.AccountType == 1)
							{
								return RedirectToAction("Index", "Home");
							}
							return RedirectToAction("Index", "Dashboard");
						}
					}

					else
					{
						if (Model.HasTests == 0)
						{
							if (UserSession.LastSignedin == 0)
							{
								return RedirectToAction("ChangePassword", "MySettings");
							}
							else
							{
								return RedirectToAction("Index", "ReadyToUseTest");
							}

						}
						else
						{
							//code added by gaurav
							if (Session["Url"] != null && Session["Url"].ToString() != "")
							{
								return RedirectPermanent(Session["Url"].ToString());
							}
							else
							{

								if (UserSession.LastSignedin == 0)
								{
									return RedirectToAction("ChangePassword", "MySettings");
								}
								else
								{
									if (UserSession.AccountType == 1)
									{
										return RedirectToAction("Index", "Home");
									}
									return RedirectToAction("Index", "Dashboard");
								}
							}
						}
					}
				}
				else
				{
					if (Model == null)
					{
						Model = new LoginModel();
						Model.Status = 5;
						Model.State = LoginStates.Error;
					}

					Model.EmailId = LoginM.EmailId;
					Model.Identifier = LoginM.Identifier;

					return View("index", Model);
				}
			}
			catch (Exception Ex)
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Login.Exception - Email = " + LoginM.EmailId + " & PWd = " + LoginM.Password + " : " + Ex.ToString());
			}

			Model.State = LoginStates.Error;
			return View("index", Model);
		}

		[HttpPost]
		public ActionResult Login(LoginModel LoginM)
		{
			SSOConfigModel sso = SSOConfigModel.GetConfigByEmail(LoginM.EmailId);
			if (!sso.doesUserExist)
			{
				return Json(new
				{
					Success = false,
					Error = "Account not found. Contact your admin for more details."
				});
			}
			var accountVerified = LoginModel.CheckAccountVerified(LoginM.EmailId);
			if (accountVerified == 0)
			{
				return Json(new
				{
					Success = false,
					Error = "Your account is not activated yet, please activate the account"
				});
			}
			else
			{
				if (sso.isSSOEnabled) return Json(new
				{
					Success = true,
					SSOLogin = true,
					SSOUrl = sso.GetSSOUrl(),
				});

				LoginM.Identifier = LoginModel.GetIdentifier(LoginM.EmailId);

				return Json(new
				{
					Success = true,
					SSOLogin = false,
					View = PartialView("_PasswordLogin", LoginM).RenderToString(),
				});
			}
		}

		public ActionResult SingleSessionLogin()
		{
			LoginModel Model = new LoginModel();
			if (Request.Cookies["n"] != null)
			{
				Response.Cookies["n"].Expires = DateTime.Now.AddDays(-1);
			}

			Model.Status = 9;
			return View("index", Model);
		}

		//[HttpPost]
		//public JsonResult SendVerificationLink(LoginModel LoginM)
		//{
		//    int IsSent = LoginM.SendVerificationMail();
		//    return Json(IsSent, JsonRequestBehavior.AllowGet);
		//}

		public ActionResult LoginTestReviewer(LoginModel LoginM)
		{
			LoginModel Model = new LoginModel();
			try
			{
				Model = LoginM.IM_LoginTestReviewer();
				Model.EmailId = LoginM.EmailId;

				if (Model != null && Model.Status == 1)
				{
					return RedirectToAction("Index", "TR");
				}
				else
				{
					if (Model == null)
					{
						Model = new LoginModel();
						Model.Status = 5;
					}

					return View("TestReviewer", Model);
				}
			}
			catch (Exception Ex)
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/LoginTestReviewer.Exception - Email = " + LoginM.EmailId + " & PWd = " + LoginM.Password + " : " + Ex.ToString());
			}


			Model.Status = 5;
			return View("TestReviewer", Model);
		}

		public ActionResult LoginFromSite(string id)
		{
			LoginModel Model = new LoginModel();
			try
			{
				Model = Model.IM_LoginFromSite(id);

				if (Model != null && Model.Status == 1)
				{
					string EncryptStr = HttpUtility.UrlDecode(id);
					string DecodedStr = IMEncryptDecrypt.Decrypt(EncryptStr);
					string Session = "";
					if (DecodedStr != "error")
					{
						string str = DecodedStr.Split('&').Last();
						Session = str.Split('=').Last();
					}
					try
					{
						//Update Hubspot contact                        
						HBContactModel.CreateUpdateCurrentLoginContact();
					}
					catch (Exception ex)
					{
						General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/LoginFromSite.Exception (Hubspot) - UserId = " + UserSession.UserId + " : " + ex.ToString());
					}

					if (Model.HasTests == 0)
					{
						if (UserSession.AccountType == 2)
						{
							return RedirectToAction("Index", "Analytics");
						}

						if (UserSession.RoleId == 3 || UserSession.RoleId == 7 || UserSession.RoleId == 13)
						{
							return RedirectToAction("Index", "Dashboard");
						}
						else
						{
							return RedirectToAction("Index", "ReadyToUseTest");
						}
					}

				}
				else
				{
					if (Model == null)
					{
						Model = new LoginModel();
						Model.Status = 5;
					}

					return View("index", Model);
				}
			}
			catch (Exception Ex)
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/LoginFromSite.Exception - id = " + id + " : " + Ex.ToString());
			}

			Model.Status = 5;
			return View("index", Model);
		}



		[HttpPost]
		public JsonResult ForgotPasswordTR(LoginModel LoginM)
		{
			try
			{
				string RequestStatus = LoginM.IM_ForgotPasswordTR();

				return Json(RequestStatus, JsonRequestBehavior.AllowGet);
			}
			catch (Exception Ex)
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/ForgotPasswordTR.Exception - Email = " + LoginM.EmailId + " & PWd = " + LoginM.Password + " : " + Ex.ToString());
			}

			return Json("Some Error occured...please try again", JsonRequestBehavior.AllowGet);
		}

		public ActionResult Logout()
		{
			try
			{
				LoginModel Model = new LoginModel();


				Model = Model.IM_Logout();

				if (Model != null)
				{
					if (Request.Cookies["n"] != null)
					{
						Response.Cookies["n"].Expires = DateTime.Now.AddDays(-1);
					}

					if (Request.Url != null && Request.Url.Authority.Contains("interviewmocha")) Response.Redirect("https://www.interviewmocha.com");
				}
			}
			catch (Exception Ex)
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Logout.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
			}

			return View("Index", new LoginModel());
		}

		public ActionResult LogoutTestReviewer()
		{
			try
			{
				LoginModel Model = new LoginModel();

				Model = Model.IM_Logout();

				if (Model != null)
				{

					Response.Redirect("http://www.imocha.com");
				}
			}
			catch (Exception Ex)
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/Logout.Exception - UserId = " + UserSession.UserId + " : " + Ex.ToString());
			}

			return View("Index", new LoginModel());
		}

		[HttpPost]
		public JsonResult RemoveSession()
		{

			return Json("");
		}


		public ActionResult ForgotPassword()
		{
			return View();
		}

		public ActionResult Maintenance()
		{
			return View();
		}

		[HttpPost]
		public ActionResult SetScheduleCloseSession(int value)
		{
			UserSession.SheduleDemoClose = value;
			return new HttpStatusCodeResult(200);
		}


		#region TalentManagement Login
		/// <summary>
		/// Handles the TM login process by decrypting the provided key, checking the session, 
		/// creating or updating the Talent Management cookie, and redirecting to the specified URL.
		/// </summary>
		/// <param name="key">The encrypted key used to retrieve login details and redirection information.</param>
		/// <returns>An <see cref="ActionResult"/> that redirects to the "Index" action of the "Home" controller with the redirection URL.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the format of the encrypted key is invalid or if there is a mismatch in the session details.</exception>
		[AllowAnonymous]
		[Route("home/tm-login")]
		public ActionResult TalentManagementLogin(string key)
		{
			// Decrypt Key and Read the Values to login and Redirect
			string keyValues = DecryptTalentManagementKey(key);

			string[] readRedirectionDetails = keyValues.Split('|');

			if (readRedirectionDetails.Length != 3)
				throw new InvalidOperationException("The format of the encrypted key is invalid or if there is a mismatch in the session details.");

			string email = Convert.ToString(readRedirectionDetails[0]);
			string passWord = Convert.ToString(readRedirectionDetails[1]);
			string redirectUrl = Convert.ToString(readRedirectionDetails[2]);

			// Check for Existing session 
			if (!string.IsNullOrWhiteSpace(UserSession.LoginEmailId))
			{
				if (UserSession.LoginEmailId != email)
				{
					// Clearing Session and Removing Existing Cookie
					LoginModel loginModel = new LoginModel();
					loginModel.IM_Logout();

					CreateTalentManagementCookie(email, passWord);
					return RedirectToAction("Index", "Home", new { redirectUrl });
				}
				else if (UserSession.LoginEmailId == email && Request.Cookies["n"] == null)
				{
					CreateTalentManagementCookie(email, passWord);
					return RedirectToAction("Index", "Home", new { redirectUrl });
				}
				else
				{
					return RedirectToAction("Index", "Home", new { redirectUrl });
				}
			}
			else
			{
				CreateTalentManagementCookie(email, passWord);
				return RedirectToAction("Index", "Home", new { redirectUrl });
			}
		}
		public ActionResult ActivateAccount(string guid, string exp)
		{
			UserPermissionModel PermissionModel = new UserPermissionModel();

			string decryptedDt = IMEncryptDecrypt.Decrypt(exp);

			ViewBag.SetLinkValidity = PermissionModel.ActivateAccount(guid, decryptedDt);

			if (!string.IsNullOrEmpty(guid))
				ViewBag.Guid = guid;

			return View();
		}

		[HttpPost]
		public ActionResult ActivateAccount(SetPasswordModel Model)
		{
			string redirectUrl = string.Empty;

			if (Model != null)
			{
				GetRequstedAccountDetails accountDetails = new GetRequstedAccountDetails();
				UserPermissionModel PermissionModel = new UserPermissionModel();
				accountDetails = PermissionModel.SetPasswordForUser(Model);
				LoginModel loginModel = new LoginModel();

				var permissionModel = new UserPermissionModel();


				if (loginModel != null)
				{
					loginModel.Password = Model.Password;
					loginModel.PasswordHash = accountDetails.PasswordHash;
					loginModel.EmailId = accountDetails.VerifiedEmailId;
					loginModel = loginModel.IM_Login();
					try
					{
						var h = new HBContactModel();
						var result = h.CreateUpdateCurrentLoginContactAsync();
					}
					catch (Exception ex)
					{
						General.ErrorLog("iMocha.Web/Controllers/HomeController.cs/ActivateAccount.Exception (Hubspot) - Email = " + loginModel.EmailId + " : " + ex.ToString());
					}
					UserSession.ShowProductUpdatePopup = true;
					loginModel.SetPermissions(UserSession.UserId);

					permissionModel.SendMailToFreeUser(accountDetails.VerifiedEmailId, UserSession.UserName);
					redirectUrl = Url.Action("Index", "Home");

				}
			}
			return Json(new { success = true, redirectUrl = redirectUrl });
		}

		[Route("login-with-token")]
		public ActionResult RecruitmentToAppLogin(string token, string redirectUrl)
		{
			if (string.IsNullOrWhiteSpace(token))
				return RedirectToAction("E500", "Error", new RouteValueDictionary { { "errorCode", 11 } });

			LoginModel loginModel = new LoginModel();
			LoginResult result = new LoginResult();
			result = loginModel.HandleLoginFromToken(token);
			if (result.Success)
			{
				var finalUrl = !string.IsNullOrWhiteSpace(redirectUrl)
				? redirectUrl : "/dashboard";

				return Redirect(finalUrl);
			}
			return RedirectToAction("Index", "Home");
		}

		/// <summary>
		/// Attempts to retrieve a login model from cookies.
		/// </summary>
		/// <param name="loginModel">The retrieved login model, if successful.</param>
		/// <returns>True if a valid login model was retrieved; otherwise, false.</returns>
		/// <exception cref="InvalidOperationException">Thrown when an exception occurs during the process.</exception>
		[NonAction]
		private bool TryRetrieveLoginModelFromCookies(out LoginModel loginModel)
		{
			loginModel = null;

			try
			{
				// Check for "tm" cookie
				HttpCookie cookie = Request.Cookies["tm"];
				if (cookie != null)
				{
					string cookieValue = cookie.Value;
					RememberMeObject cookieObject = RememberMeObject.DecryptRememberMeCookieValue(cookieValue);
					loginModel = new LoginModel
					{
						EmailId = cookieObject.e,
						Password = IMEncryptDecrypt.Decrypt(cookieObject.p)
					};
					// Expire the cookie
					Response.Cookies["tm"].Expires = DateTime.Now.AddDays(-1);
					return true;
				}

				// Check for "n" cookie
				cookie = Request.Cookies["n"];
				if (cookie != null)
				{
					string cookieValue = cookie.Value;
					RememberMeObject cookieObject = RememberMeObject.DecryptRememberMeCookieValue(cookieValue);
					loginModel = new LoginModel
					{
						EmailId = cookieObject.e,
						Password = cookieObject.p,
						RememberMe = 1
					};
					return true;
				}
			}
			catch (Exception exception)
			{
				General.ErrorLog($"iMocha.Web/Controller/Home/TryRetrieveLoginModelFromCookies.Exception - Email = {UserSession.LoginEmailId} UserId = {UserSession.UserId} Exception = {exception}");
				throw new InvalidOperationException($"Error retrieving login model from cookies:", exception);
			}

			return false;
		}

		/// <summary>
		/// Decrypts the provided key using the encryption service.
		/// Throws an exception if the decrypted key is invalid or an error occurs during decryption.
		/// </summary>
		/// <param name="key">The encrypted key to decrypt.</param>
		/// <returns>The decrypted key if successful.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the decrypted key is invalid or an error occurs.</exception>
		[NonAction]
		private string DecryptTalentManagementKey(string key)
		{
			string decryptedKey = IMEncryptDecrypt.Decrypt(key);

			if (string.IsNullOrWhiteSpace(decryptedKey) || decryptedKey == "error")
			{
				General.ErrorLog("InterviewMocha.WebRole/Controllers/HomeController.cs/DecryptKey.Exception - The format of the encrypted key is invalid.");
				throw new InvalidOperationException("The format of the encrypted key is invalid.");
			}
			return decryptedKey;
		}

		/// <summary>
		/// Creates a Talent Management cookie with the specified email and password.
		/// </summary>
		/// <param name="email">The email to be stored in the cookie.</param>
		/// <param name="password">The password to be stored in the cookie.</param>
		/// <exception cref="InvalidOperationException">Thrown when the cookie creation fails.</exception>
		[NonAction]
		private void CreateTalentManagementCookie(string email, string password)
		{
			try
			{
				// Creating Cookie
				string cookieValue = RememberMeObject.GetRememberMeCookieValue(email, password, "local");
				HttpCookie cookie = Request.Cookies["tm"] ?? new HttpCookie("tm")
				{
					HttpOnly = true,
					Secure = true
				};
				cookie.Value = cookieValue;
				cookie.Expires = DateTime.Now.AddDays(1);
				Response.Cookies.Add(cookie);
			}
			catch (Exception exception)
			{
				General.ErrorLog($"InterviewMocha.WebRole/Controllers/HomeController.cs/CreateTalentManagementCookie.Exception - Email = {email}, Exception = {exception}");
				throw new InvalidOperationException("Failed to create Talent Management cookie.");
			}
		}
		#endregion TalentManagement Login
	}
}