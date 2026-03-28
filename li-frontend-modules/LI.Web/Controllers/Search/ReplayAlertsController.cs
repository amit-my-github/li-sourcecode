using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Awareness;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Controllers;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using StructureMap;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.Search
{
    /// <summary>
    /// Replay alerts controller class
    /// </summary>
    public class ReplayAlertsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The alert service proxy
        /// </summary>
        private IAlertServiceProxy _alertServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get { return _alertServiceProxy ?? (_alertServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _alertServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action for replay alerts controller
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Redirect to result page
        /// </returns>
        [QueryStringChecksumValidator(RouteDataLookup = true, RouteDataKeys = new[] { "viewid" })]
        public ActionResult Index(string viewId)
        {
            ActionResult replayAlertActionResult;
            viewId = CommonFunction.RemoveUnsafeCharacters(viewId);
            if (!string.IsNullOrWhiteSpace(viewId))
            {
                SubSiteManager.ChangeSubSiteBySegmentData(RouteData, RouteDataKeys.Site);
                var request = new AuthenticateAlertReplayRequest
                {
                    ViewId = viewId,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                };
                request.UserRoles.AddRange(SessionManager.UserRoles);
                var response = AlertService.AuthenticateAlertReplay(request);
                if (response != null)
                {
                    if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        replayAlertActionResult = GetReplayAlertActionResult(viewId, response);
                    }
                    else
                    {
                        var message = "[UserId]: " + SessionManager.UserId + " [ViewId]: " + viewId + " Replay alert access denied";
                        ApplicationLogManager.Logger.Warn(message);
                        replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.ReplayAlertDenied));
                    }
                }
                else
                {
                    var message = "[UserId]: " + SessionManager.UserId + " [ViewId]: " + viewId + " Replay alert data unavailable";
                    ApplicationLogManager.Logger.Warn(message);
                    replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.ReplayAlertDataUnavailable));
                }
            }
            else
            {
                var message = "[UserId]: " + SessionManager.UserId + " [ViewId]: " + viewId + " Invalid replay alert query string value";
                ApplicationLogManager.Logger.Warn(message);
                replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.InvalidQueryString));
            }
            return replayAlertActionResult;
        }

        /// <summary>
        /// Gets the replay alert action result.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="response">The response.</param>
        /// <returns>Returns the replay alert action result.</returns>
        private ActionResult GetReplayAlertActionResult(string viewId, AuthenticateAlertReplayResponse response)
        {
            ActionResult replayAlertActionResult;
            if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/DossierResults?stype={0}&viewid={1}", Core.General.WebConstants.SearchType.ReplayAlert, viewId));
            }
            else if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.Library, StringComparison.OrdinalIgnoreCase))
            {
                replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/administrator/library/order?viewId={0}", viewId));
            }
#pragma warning disable IDE0045 // Convert to conditional expression
            else if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
#pragma warning restore IDE0045 // Convert to conditional expression
            {
                replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/sources?viewId={0}", viewId));
            }
            else
            {
                replayAlertActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/search?viewId={0}", viewId));
            }
            return replayAlertActionResult;
        }

        #endregion
    }
}