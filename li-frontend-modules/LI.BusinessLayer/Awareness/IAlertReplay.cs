using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert replay.
    /// </summary>
    public interface IAlertReplay : IBusinessBase
    {
        #region Methods


        /// <summary>
        /// Gets the awareness time created date.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns Alert replay information
        /// </returns>
        AlertReplayInfo GetAwarenessDetail(string viewId);
        
        /// <summary>
        /// Gets the latest awareness box document time created.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns latest awareness-box document time created date</returns>
        DateTime? GetLatestAwarenessBoxDocumentTimeCreated(string viewId);

        /// <summary>
        /// Gets the alert identifier by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns alert identifier</returns>
        int? GetAlertIdByViewId(string viewId);

        /// <summary>
        /// Gets the sources by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns sources</returns>
        ICollection<string> GetSourcesByViewId(string viewId);
        
        /// <summary>
        /// Gets the documents for dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns the document ids with respect to user identifier, alert identifier and view identifier.</returns>
        ICollection<string> GetDocumentsForDossier(int userId, string viewId);

        #endregion
    }
}