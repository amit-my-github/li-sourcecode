using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert management.
    /// </summary>
    public interface IAlertManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the alerts.
        /// </summary>
        /// <param name="deleteAlertRequest">The delete alert request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        string DeleteAlerts(DeleteAlertRequest deleteAlertRequest);

        /// <summary>
        /// Gets the subscription for alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>It returns valid response status of alert.</returns>
        string GetSubscriptionForAlert(AlertEmailSubscriptionRequest requestData);

        /// <summary>
        /// Alerts the email subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>It returns valid response status of alert.</returns>s
        string AlertEmailSubscription(AlertEmailSubscriptionRequest requestData);

        #endregion
    }
}
