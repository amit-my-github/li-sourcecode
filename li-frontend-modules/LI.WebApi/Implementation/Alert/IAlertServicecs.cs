
using LI.Model.BusinessModel.Awareness;
using LI.WebApi.Models.Version1.Search;
using LI.WebApi.Models.Version2.Alert;
using AlertRequest = LI.WebApi.Models.Version2.Alert.AlertRequest;
using AlertResponse = LI.WebApi.Models.Version2.Alert.AlertResponse;

namespace LI.WebApi.Implementation.Alert
{
    /// <summary>
    /// Interface for the alert service.
    /// </summary>
    public interface IAlertService : IImplementationBase
    {
        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <returns>
        /// Returns Alert response
        /// </returns>
        AlertResponse GetAlerts( AlertRequest request);

        /// <summary>
        /// Gets the sent alert views.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="alertViewRequest">The alert view request.</param>
        /// <returns>
        /// Returns Alert views response
        /// </returns>
        AlertViewsResponse GetSentAlertViews(int alertId, AlertViewsRequest alertViewRequest);
        
        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns true if alert authorize.
        /// </returns>
        bool AuthorizeAlertAccess(int alertId);

        /// <summary>
        /// Authenticates the alert replay.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns Authenticate alert replay response
        /// </returns>
        AuthenticateAlertReplayResponse AuthenticateAlertReplay(string viewId);

        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search response
        /// </returns>
        SearchResponse ReplayAlert(string viewId, AlertReplayRequest request);
    }
}
