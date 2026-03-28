using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sender searcher.
    /// </summary>
    public interface IAlertSenderSearcher : IBusinessBase
    {
      
        #region Methods
        
        /// <summary>
        /// Gets the latest awareness run date of alert type.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sources">The sources.</param>
        /// <returns>
        ///  Returns the latest awareness run date of alert type.
        /// </returns>
        DateTime? GetLatestAwarenessRunDateOfAlertType(int awarenessId, int userId, ICollection<string> sources);

        /// <summary>
        /// Gets the title information from solr.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>
        /// Returns list of title information.
        /// </returns>
        ICollection<string> GetTitleInformationFromSolr(int userId, int awarenessId);

        #endregion
    }
}