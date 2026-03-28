using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the awareness last send date provider.
    /// </summary>
    public interface IAwarenessLastSendDateProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets awareness last send date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// collection of awareness last send date.
        /// </returns>
        ICollection<AwarenessLastSendDate> GetDates(AwarenessLastSendDateRequest request);
        
        /// <summary>
        /// Gets the last check date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns last check date in universal format
        /// </returns>
        DateTime? GetLastCheckDate(int alertId);

        /// <summary>
        /// Gets the last send date from solr.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the last send date from solr.
        /// </returns>
        ICollection<AwarenessLastSendDate> GetLastSendDateFromSolr(ICollection<int> awarenessIds, int userId);

        #endregion
    }
}