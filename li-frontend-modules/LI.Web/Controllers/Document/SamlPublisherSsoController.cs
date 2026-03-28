using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using StructureMap;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Saml publisher sso controller class
    /// </summary>
    [AllowAnonymous]
    public class SamlPublisherSsoController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The authentication service proxy
        /// </summary>
        private IAuthenticationServiceProxy _authenticationService;

        /// <summary>
        /// The logging manager 
        /// </summary>
        private ILoggingManager _logManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the authentication service proxy.
        /// </summary>
        /// <value>
        /// The authentication service proxy.
        /// </value>
        public IAuthenticationServiceProxy AuthenticationService
        {
            get
            {
                return _authenticationService ?? (_authenticationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _authenticationService = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        #endregion

        #region Actions


        /// <summary>
        /// Default action method for saml publisher sso page.
        /// </summary>
        /// <param name="sid">The sso id.</param>
        /// <param name="resume">The resume.</param>
        /// <returns>Redirect back to PF if success; otherwise on error/login page</returns>
        public ActionResult Index(string sid, string resume)
        {
            ActionResult ssoActionResult = View();
            var authenticatePublisherSso = new AuthenticatePublisherSsoRequest();
            if (SessionManager.UserId.HasValue)
            {
                authenticatePublisherSso.UserId = SessionManager.UserId.Value;
            }
            else
            {
                var cookiesData = CommonFunction.CookiesData;
                if (cookiesData.Item1)
                {
                    authenticatePublisherSso.UserId = cookiesData.Item3;
                }
            }
            if (!string.IsNullOrWhiteSpace(sid) && Convert.ToInt32(sid, CultureInfo.InvariantCulture) > 0)
            {
                authenticatePublisherSso.SsoId = Convert.ToInt32(sid, CultureInfo.InvariantCulture);
            }

            if (authenticatePublisherSso.UserId > 0)
            {
                if (authenticatePublisherSso.SsoId > 0)
                {
                    var authenticatePublisherSsoResponse = AuthenticationService.AuthenticatePublisherSso(authenticatePublisherSso);
                    if (authenticatePublisherSsoResponse != null)
                    {
                        if (!string.IsNullOrWhiteSpace(resume))
                        {
                            var resumeUrl = resume.Trim();
                            if (!resume.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !resume.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                            {
                                resumeUrl = AppSettingManager.PingFederateIdPBaseUrl + resume;
                            }
                            OpenTokenManager.WriteToken(authenticatePublisherSsoResponse.AgentConfigFilePath, authenticatePublisherSsoResponse.UserInfo, HttpContext, resumeUrl, true);
                        }
                        else
                        {
                            LogManager.LogErrorMessage(TextResources.SamlPublisherSsoCommonMessage + TextResources.SamlPublisherSsoCommonMessageQuerystringNotFound.Replace(ResourcePlaceholderKey.SsoId, authenticatePublisherSso.SsoId.ToString(CultureInfo.InvariantCulture)), HttpContext);
                            ssoActionResult = RedirectToErrorPage();
                        }
                    }
                    else
                    {
                        LogManager.LogErrorMessage(TextResources.SamlPublisherSsoCommonMessage + TextResources.SamlPublisherSsoCommonMessageSsoDetailsNotFound.Replace(ResourcePlaceholderKey.SsoId, authenticatePublisherSso.SsoId.ToString(CultureInfo.InvariantCulture)), HttpContext);
                        ssoActionResult = RedirectToErrorPage();
                    }
                }
                else
                {
                    LogManager.LogErrorMessage(TextResources.SamlPublisherSsoCommonMessage + TextResources.SamlPublisherSsoCommonMessageSsoIdNotFound, HttpContext);
                    ssoActionResult = RedirectToErrorPage();
                }
            }
            else
            {
                ssoActionResult = RedirectToAction("Index", "Home", new {returnurl = Request.Url != null ? WebsiteUrlManager.GetHttpsUrl(Request.Url.AbsoluteUri) : string.Empty});
            }
            return ssoActionResult;
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Redirects to error page.
        /// </summary>
        /// <returns>
        /// Returns error view 
        /// </returns>
        private ActionResult RedirectToErrorPage()
        {
            return RedirectToAction("Index", "AppError",
                                    new
                                    {
                                        log = "0",
                                        type = GeneralQueryStringValue.SamlPublisherSsoError
                                    });
        }

        #endregion
    }
}