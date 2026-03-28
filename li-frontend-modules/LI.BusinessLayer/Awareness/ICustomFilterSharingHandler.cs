using LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the custom filter sharing handler.
    /// </summary>
    public interface ICustomFilterSharingHandler : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the shared custom filter details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the shred custom filter details</returns>
        SharedCustomFilterResponse GetSharedCustomFilterDetails(int profileId, int companyId, int userId);

        /// <summary>
        /// Saves the shared custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return the status</returns>
        string SaveSharedCustomFilter(SharedCustomFilterRequest requestData);

        #endregion
    }
}
