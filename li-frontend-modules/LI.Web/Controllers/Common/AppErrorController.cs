using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Application error controller class
    /// </summary>
    [AllowAnonymous]
    public class AppErrorController : BaseController
    {
        #region Actions

        /// <summary>
        /// Default action method for Application error page.
        /// </summary>
        /// <returns>Error view</returns>
        public ActionResult Index(string type, string errorDetail, string errorId)
        {
            var appErrorViewModel = new AppErrorViewModel {MessageType = MessageType.Error, ErrorId = errorId, BrowserInformationViewModel = GetBrowserInformation(Request), ErrorType = type, ErrorSubtype = errorDetail};
            if (!string.IsNullOrWhiteSpace(type))
            {
                if (string.Equals(type, GeneralQueryStringValue.InvalidQueryString, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.InvalidQueryStringMain;
                    appErrorViewModel.MessageSub = TextResources.InvalidQueryStringSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.HomeSsoMandatoryFieldMissing, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.HomeSsoMandatoryFieldsMissingMain;
                    appErrorViewModel.MessageSub = TextResources.HomeSsoMandatoryFieldsMissingSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.HomeSsoInvalidCompanyCode, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.HomeSsoInvalidCompanyCodeMain;
                    appErrorViewModel.MessageSub = TextResources.HomeSsoInvalidCompanyCodeSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.HomeSsoLogOnError, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.Equals(errorDetail, GeneralQueryStringValue.HomeSsoAccessDeniedError, StringComparison.OrdinalIgnoreCase))
                    {
                        appErrorViewModel.MessageMain = TextResources.AccessDenied;
                        appErrorViewModel.MessageSub = TextResources.AccessDenied;
                    }
                    else if (string.Equals(errorDetail, GeneralQueryStringValue.HomeSsoInvalidEmployeeError, StringComparison.OrdinalIgnoreCase))
                    {
                        appErrorViewModel.MessageMain = TextResources.HomeSsoInvalidEmployeeErrorMain;
                        appErrorViewModel.MessageSub = TextResources.HomeSsoInvalidEmployeeErrorSub;
                    }
                    else
                    {
                        appErrorViewModel.MessageMain = TextResources.HomeSsoLogOnErrorMain;
                        appErrorViewModel.MessageSub = TextResources.HomeSsoLogOnErrorMain;
                    }

                }
                else if (string.Equals(type, GeneralQueryStringValue.SsoUnknownCompany, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.HomeSsoUnknownCompanyMain;
                    appErrorViewModel.MessageSub = TextResources.HomeSsoUnknownCompanySub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.SamlPublisherSsoError, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.SamlPublisherSsoPublisherSamlSsoErrorMain;
                    appErrorViewModel.MessageSub = TextResources.SamlPublisherSsoPublisherSamlSsoErrorSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.InvalidPermalinkUrl, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.PermalinkInvalidUrlErrorMain;
                    appErrorViewModel.MessageSub = TextResources.PermalinkInvalidUrlErrorSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.NotFoundOrNoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.DocumentNotFoundOrNoAccessErrorMain;
                    appErrorViewModel.MessageSub = TextResources.DocumentNotFoundOrNoAccessErrorSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.ReplayAlertDataUnavailable, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.ReplayAlertsDataUnavailableMain;
                    appErrorViewModel.MessageSub = TextResources.ReplayAlertsDataUnavailableSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.ReplayAlertDenied, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.ReplayAlertsNoAccessMain;
                    appErrorViewModel.MessageSub = TextResources.ReplayAlertsNoAccessSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.NoAccess;
                    appErrorViewModel.MessageSub = TextResources.NoAccessErrorSub;
                }
                else if (string.Equals(type, GeneralQueryStringValue.SsoEmailDomainInvalid, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.SsoEmailDomainInvalidErrorMain;
                    appErrorViewModel.MessageSub = TextResources.SsoEmailDomainInvalidErrorSub;
                }
                else if (string.Equals(type, ErrorCode.AutoLoginInvalidRequest, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.AutoLoginInvalidRequestMainMessage;
                    appErrorViewModel.MessageSub = TextResources.AutoLoginInvalidRequestDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.AutoLoginInvalidToken, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.AutoLoginInvalidTokenMainMessage;
                    appErrorViewModel.MessageSub = TextResources.AutoLoginInvalidTokenDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.AutoLoginTokenExpired, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.AutoLoginTokenExpiredMainMessage;
                    appErrorViewModel.MessageSub = TextResources.AutoLoginTokenExpiredDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.AutoLoginInvalidTargetUrl, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.AutoLoginInvalidTargetUrlMainMessage;
                    appErrorViewModel.MessageSub = TextResources.AutoLoginInvalidTargetUrlDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.UnauthorizedAttemptOfAutoLoginRequest, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.UnauthorizedAutoLoginMainMessage;
                    appErrorViewModel.MessageSub = TextResources.UnauthorizedAutoLoginDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.OrderConfirmationInvalidRequest, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.InvalidOrderConfirmationRequestMainMessage;
                    appErrorViewModel.MessageSub = TextResources.InvalidOrderConfirmationRequestDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.OrderConfirmationRequestedDataHasBeenAltered, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.UnauthenticOrderConfirmationRequestMainMessage;
                    appErrorViewModel.MessageSub = TextResources.UnauthenticOrderConfirmationRequestDetailMessage;
                }
                else if (string.Equals(type, ErrorCode.SsoAutoCreateNotAllowedToAlumniCompanyUser, StringComparison.OrdinalIgnoreCase))
                {
                    appErrorViewModel.MessageMain = TextResources.SsoAutoCreateNotAllowedToAlumniCompanyUserMainMessage;
                    appErrorViewModel.MessageSub = TextResources.SsoAutoCreateNotAllowedToAlumniCompanyUserDetailMessage;
                }
            }
            else
            {
                appErrorViewModel.ShowHomepageLink = true;
                appErrorViewModel.MessageMain = TextResources.ErrorPageTitle;
            }

            return View(appErrorViewModel);
        }

        /// <summary>
        /// Gets the browser information.
        /// </summary>
        /// <returns>
        /// Returns browser information.
        /// </returns>
        public static BrowserInformationViewModel GetBrowserInformation(HttpRequestBase request)
        {
            if (request == null) return null;
            var ipV4Addresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), request.UserHostAddress);
            var browserInfoViewModel = new BrowserInformationViewModel
            {
                BrowserName = BrowserManager.BrowserName,
                MajorVersion = BrowserManager.MajorVersion,
                Version = BrowserManager.Version,
                UserAgent = BrowserManager.UserAgent,
                IpAddresses = ipV4Addresses != null && ipV4Addresses.Count > 0 ? string.Join(", ", ipV4Addresses) : "-",
                HttpXForwardedForServerVariable = !string.IsNullOrWhiteSpace(request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable]) ? request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable] : "-",
                IsSsoLogOn = SessionManager.IsSsoLogOn.HasValue && SessionManager.IsSsoLogOn.Value ? TextResources.Yes : TextResources.No
            };
            return browserInfoViewModel;
        }

        #endregion
    }
}