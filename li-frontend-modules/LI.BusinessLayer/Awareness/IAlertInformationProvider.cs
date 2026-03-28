using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the i alert information provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertInformationProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <param name="searchInfo">The search information.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns alert search information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IDictionary<string, ICollection<string>> GetAlertSearchInformation(string searchInfo, string searchType);

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier alert mapping.
        /// </returns>
        ICollection<DossierAlertMappingDetails> GetDossierAlertMapping(int alertId, int userId);

        /// <summary>
        /// Gets the alert identifier by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns alert identifier associated with view identifier
        /// </returns>
        int? GetAlertIdByViewId(string viewId);

        #endregion
    }
}