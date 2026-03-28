using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.Logging.Log4NetLogger;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace LI.Web.Core.Attributes
{
    /// <summary>
    /// Custom Authorization Attribute Class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        #region Methods

        /// <summary>
        /// Called when a process requests authorization.
        /// </summary>
        /// <param name="filterContext">The filter context, which encapsulates information for using <see cref="T:System.Web.Mvc.AuthorizeAttribute" />.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException(nameof(filterContext));
            }
            var skipAuthorization = filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true);
            if (skipAuthorization)
            {
                return;
            }

            var requestUri = filterContext.HttpContext.Request.Url;
            if (requestUri == null) return;
            var isAjaxCall = string.Equals("XMLHttpRequest", filterContext.HttpContext.Request.Headers["x-requested-with"], StringComparison.OrdinalIgnoreCase);
            var redirectUrl = CheckUserLogin(filterContext);
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                if (isAjaxCall)
                {
                    var location = string.Format(CultureInfo.InvariantCulture, "{0}?{1}=S", WebsiteUrlManager.WebsiteBaseAddress + LogOffUrl, GeneralQueryStringKey.HomeLogOff);
                    filterContext.HttpContext.Response.Headers["Location"] = location;
                    filterContext.Result = new HttpStatusCodeResult((int)System.Net.HttpStatusCode.Unauthorized);
                    return;
                }
                filterContext.Result = new RedirectResult(redirectUrl);
                return;
            }

            IsValidUniversityLogon(filterContext.HttpContext);
            CommonFunction.LogUserVisit(false, false, WebsiteUrlManager.GetHttpsUrl(requestUri.AbsoluteUri));
            if (requestUri.AbsoluteUri.IndexOf("/logging/", StringComparison.OrdinalIgnoreCase) == -1)
            {
                CommonFunction.UpdateLastActivity();
            }
            IsValidMultipleSessionsToken(filterContext.HttpContext, isAjaxCall);
        }

        /// <summary>
        /// Checks the user login.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string CheckUserLogin(AuthorizationContext filterContext)
        {
            var returnUrl = string.Empty;
            var context = filterContext.HttpContext;
            if (context.Request.Url != null)
            {
                var url = WebsiteUrlManager.GetHttpsUrl(context.Request.Url.AbsoluteUri);
                var directLinkPage = DirectLinkPage.FirstOrDefault(linkPage => url.IndexOf("/" + linkPage, StringComparison.OrdinalIgnoreCase) != -1);
                var returnUrlQs = !string.IsNullOrWhiteSpace(directLinkPage) ? string.Format(CultureInfo.InvariantCulture, "&returnurl={0}", HttpUtility.UrlEncode(url)) : string.Empty;
                var externalLinkPage = ExternalLinks.FirstOrDefault(linkPage => url.IndexOf("/" + linkPage, StringComparison.OrdinalIgnoreCase) != -1);
                if (!string.IsNullOrWhiteSpace(externalLinkPage) && !SessionManager.UserId.HasValue)
                {
                    string ssoQueryString = GetSsoQueryString(ref url);
                    returnUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}{3}", "~/", GeneralQueryStringKey.ReturnUrl, HttpUtility.UrlEncode(url), ssoQueryString);
                }
                else if (!SessionManager.UserId.HasValue)
                {
                    CommonFunction.LogUserSecurityEvent(EventType.SessionExpiryLogOff);
                    returnUrl = string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=S{2}", LogOffUrl, GeneralQueryStringKey.HomeLogOff, returnUrlQs);
                }
                else if (context.Request.Url.ToString().ToLower(CultureInfo.CurrentCulture).IndexOf("changepassword", StringComparison.Ordinal) == -1 && filterContext.Controller.TempData[GeneralTempDataKeyName.ChangePasswordDone] != null)
                {
                    filterContext.Controller.TempData.Remove(GeneralTempDataKeyName.ChangePasswordDone);
                    returnUrl = string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=S{2}", LogOffUrl, GeneralQueryStringKey.HomeLogOff, returnUrlQs);
                }
                else if (!SessionFixationValidator.IsValidToken(context))
                {
                    if (!string.IsNullOrWhiteSpace(context.Request.RawUrl))
                    {
                        url = WebsiteUrlManager.GetHttpsUrl(context.Request.RawUrl);
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(context.Request.Url.AbsoluteUri))
                        {
                            url = WebsiteUrlManager.GetHttpsUrl(context.Request.Url.AbsoluteUri);
                        }
                    }
                    var message = "[UserId]: " + SessionManager.UserId + ", [CookieToken]: " + (CookieManager.SessionFixationToken ?? string.Empty) + ", [SessionToken]: " + (SessionManager.SessionFixationToken ?? string.Empty) + ", [URL]: " + url + " forcefully logout. Cookie token not match with session token.";
                    ApplicationLogManager.Logger.Warn(message);
                    returnUrl = string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=S", LogOffUrl, GeneralQueryStringKey.HomeLogOff);
                }
            }
            return returnUrl;
        }

        /// <summary>
        /// Gets the sso query string.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns sso query string
        /// </returns>
        private static string GetSsoQueryString(ref string url)
        {
            var ssoQueryString = string.Empty;
            if (IsKeyExist(url, GeneralQueryStringKey.SsoEmail))
            {
                var ssoEmail = HttpUtility.ParseQueryString(url).GetValues(GeneralQueryStringKey.SsoEmail);
                url = UrlProvider.RemoveQueryStringByKey(url.Trim(), GeneralQueryStringKey.SsoEmail);
                if (ssoEmail != null && ssoEmail.Length > 0)
                {
                    ssoQueryString = string.Format(CultureInfo.InvariantCulture, "&{0}={1}", GeneralQueryStringKey.SsoEmail, HttpUtility.UrlEncode(ssoEmail[0]));
                }
            }
            else if (IsKeyExist(url, GeneralQueryStringKey.Sso))
            {
                var sso = HttpUtility.ParseQueryString(url).GetValues(GeneralQueryStringKey.Sso);
                url = UrlProvider.RemoveQueryStringByKey(url.Trim(), GeneralQueryStringKey.Sso);
                if (sso != null && sso.Length > 0)
                {
                    ssoQueryString = string.Format(CultureInfo.InvariantCulture, "&{0}={1}", GeneralQueryStringKey.Sso, HttpUtility.UrlEncode(sso[0]));
                }
            }
            return ssoQueryString;
        }

        /// <summary>
        /// Determines whether [is valid university logon] [the specified context].
        /// </summary>
        /// <param name="context">The context.</param>
        private static void IsValidUniversityLogon(HttpContextBase context)
        {
            if (!string.Equals(SessionManager.CompanyType, CompanyType.University, StringComparison.Ordinal)) return;

            if (!string.IsNullOrWhiteSpace(SessionManager.UserStatus) && SessionManager.UserStatus.IsEqualWithoutCase(UserStatusCode.Released) && !(SessionManager.IsIgnoreSso.HasValue && SessionManager.IsIgnoreSso.Value))
            {
                CommonFunction.ForceLogOff(context);
            }
        }

        /// <summary>
        /// Determines whether specified key exist in url or not .
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>return True if key exist otherwise return false </returns>
        private static bool IsKeyExist(string url, string key)
        {
            var uri = new System.Uri(url);
            var queryItems = HttpUtility.ParseQueryString(uri.Query);
            return queryItems.HasKeys() && queryItems.AllKeys.Contains(key);
        }

        /// <summary>
        /// Determines whether multiple session has valid token or not.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="isAjaxCall">if set to true it is an ajax call</param>
        private static void IsValidMultipleSessionsToken(HttpContextBase context, bool isAjaxCall)
        {
            if (!isAjaxCall && !CommonFunction.IsValidMultipleSessionsToken())
            {
                CommonFunction.ForceLogOff(context);
            }
        }

        /// <summary>
        /// Gets the direct link page.
        /// </summary>
        /// <value>
        /// The direct link page.
        /// </value>
        private static IEnumerable<string> DirectLinkPage => new List<string>
        {
            "Dossiers",
            "Awareness",
            "PersonalHome",
            "DossierResult",
            "Permalink",
            "ReplayAlerts",
            "Sources",
            "Pdf",
            "ShareViaLink",
            "search",
            "userprofile",
            "library",
            "websitetouroverview",
            "feedback",
            "helpcenter/topics",
            "bookshop/orderconfirmation"
        };

        /// <summary>
        /// Gets the external links pages.
        /// </summary>
        /// <value>
        /// The external links pages.
        /// </value>
        private static IEnumerable<string> ExternalLinks => new List<string>
        {
            "Permalink",
            "ReplayAlerts"
        };

        /// <summary>
        /// Gets the log off URL.
        /// </summary>
        /// <value>
        /// The log off URL.
        /// </value>
        private static string LogOffUrl => "usermenu/logoff";

        #endregion
    }
}