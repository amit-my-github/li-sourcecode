using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the custom filter manager.
    /// </summary>
    public interface ICustomFilterManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void Delete(int customFilterId);

        /// <summary>
        /// Saves the alert custom filter mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="preSelectionIdentifiers">The pre selection identifier ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        void SaveAlertCustomFilterMapping(SaveAlertRequest request, ICollection<int> preSelectionIdentifiers, int alertId);

        /// <summary>
        /// Deletes the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        string DeleteCustomFilter(DeleteCustomFilterRequest requestData);

        /// <summary>
        /// Gets the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Custom filter profile data
        /// </returns>
        CustomFilterProfile GetCustomFilterProfileData(int customFilterId, int userId);

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string UpdateCustomFilterProfileData(CustomFilterRequest requestData);

        #endregion
    }
}
