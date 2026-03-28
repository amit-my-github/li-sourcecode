using LI.Core.Common.Constants;
using LI.Resources.Localization;
using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Filters;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Alert;
using LI.WebApi.Models.Version1.Search;
using LI.WebApi.Models.Version2.Alert;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version2.Alert
{
    /// <summary>
    /// Alerts v2 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version2 + "/alerts")]
    [DefaultAuthorization]
    public class AlertsV2Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The alert service
        /// </summary>
        private IAlertService _alertService;
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertService AlertService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_alertService == null)
                {
                    _alertService = ObjectFactory.Container.GetInstance<IAlertService>();
                }
                _alertService.Controller = this;
                return _alertService;
            }
            set { _alertService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Provides list of alerts
        /// </summary>
        /// <param name="alertRequest">The alert request.</param>
        /// <returns>Returns list of alerts</returns>
        [Route("")]
        [ValidateModel]
        [ResponseType(typeof (AlertResponse))]
        public IHttpActionResult Get([FromUri]AlertRequest alertRequest)
        {
            return Ok(AlertService.GetAlerts(alertRequest));
        }

        /// <summary>
        /// Provides list of alert's viewId
        /// </summary>
        /// <param name="id">The alert identifier.</param>
        /// <param name="alertViewRequest">The alert view request.</param>
        /// <returns>
        /// Returns list of alert's viewId
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("{id}/views")]
        [ValidateModel]
        [ResponseType(typeof(AlertViewsResponse))]
        public IHttpActionResult GetViewIds(int id, [FromUri]AlertViewsRequest alertViewRequest)
        {
            if (AlertService.AuthorizeAlertAccess(id))
            {
                return Ok(AlertService.GetSentAlertViews(id, alertViewRequest));
            }
            return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = TextResourceManager.GetResource(TextResourceKeys.NoAccess, CultureCode) }));
        }

        /// <summary>
        /// Provides replay alert information.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="alertReplayRequest">The search request.</param>
        /// <returns>
        /// Returns replay alert information
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("replay/{viewId}")]
        [ValidateModel]
        [ResponseType(typeof(SearchResponse))]
        public IHttpActionResult GetReplayAlert(string viewId, [FromUri]AlertReplayRequest alertReplayRequest)
        {
            var response = AlertService.AuthenticateAlertReplay(viewId);
            if (response != null)
            {
                if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Ok(AlertService.ReplayAlert(viewId, alertReplayRequest));
                }
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = TextResourceManager.GetResource(TextResourceKeys.NoAccess, CultureCode) }));
            }
            return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.BadRequest, new AuthorizationError { Message = TextResourceManager.GetResource(TextResourceKeys.InvalidData, CultureCode) }));
        }

        #endregion
    }
}