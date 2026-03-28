using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Awareness.SourceSearch;

namespace LI.BusinessLayer.Awareness.SourceSearch
{
    /// <summary>
    /// Interface for the alert data provider.
    /// </summary>
    public interface IAlertDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the sources by alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources by alert
        /// </returns>
        SourcesByAlertResponse GetSourcesByAlert(SourcesByAlertRequest request);

        /// <summary>
        /// Gets the last view identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        LastViewIdResponse GetLastViewId(int alertId, int userId);

        #endregion
    }
}
