using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient.Results;
using System;

namespace LI.BusinessLayer.Awareness
{

    /// <summary>
    /// Interface for the awareness sent provider.
    /// </summary>
    public interface IAwarenessSentProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the alerts sent details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startRow">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns list of alert sent
        /// </returns>
        AwarenessSentResponse GetAlertsSentDetails(int awarenessId, int userId, int startRow, int pageSize);

        /// <summary>
        /// Gets the old awareness last sent date time.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns last sent alert checked date time
        /// </returns>
        DateTime? GetOldAwarenessLastTimeChecked(int userId, int alertId);

        /// <summary>
        /// Gets the awareness last time checked.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns last time checked timestamp.
        /// </returns>
        DateTime? GetAwarenessLastTimeChecked(string viewId);

        /// <summary>
        /// Gets the awareness sent from solr.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="start">The start.</param>
        /// <param name="rows">The rows.</param>
        /// <returns>
        /// Returns solr result with alert details
        /// </returns>
        SolrResult GetAwarenessSentFromSolr(int awarenessId, int userId, int start, int rows);

        /// <summary>
        /// Gets the unsent view identifier of alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns unsent view identifier based on alert and user and source, if not exist and allow auto create combination
        /// </returns>
        string GetUnsentViewIdOfAlert(AwarenessSentRequest request);

        /// <summary>
        /// Gets the latest view identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Awareness sent details
        /// </returns>
        AwarenessSentDTO GetLatestViewId(int userId, int alertId);

        /// <summary>
        /// Gets the last document added date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Return latest document added date in awareness box.
        /// </returns>
        DateTime? GetLastDocumentAddedDate(int alertId);

        /// <summary>
        /// Gets the latest view identifier for alert.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns latest view identifier.</returns>
        string GetLatestViewIdForAlert(int awarenessId, int userId);
        
        #endregion
    }
}