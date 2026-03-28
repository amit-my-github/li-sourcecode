using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sender management.
    /// </summary>
    public interface IAlertSenderManagement : IBusinessBase
    {
        #region Member variables

        /// <summary>
        ///  The thread sleep time in milliseconds and it is used for set thread sleep time interval
        /// </summary>
        int ThreadSleepTime { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the specified view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        void Update(string viewId);

        /// <summary>
        /// Checks whether the alert is eligible to be processed or not.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if the alert is eligible; else returns false.
        /// </returns>
        bool CheckAlertEligibility(int alertId, int userId, int subSiteId);

        /// <summary>
        /// Updates the awareness document.
        /// </summary>
        /// <param name="request">The request.</param>
        void UpdateAwarenessDocument(UpdateAwarenessDocumentRequest request);

        #endregion
    }
}