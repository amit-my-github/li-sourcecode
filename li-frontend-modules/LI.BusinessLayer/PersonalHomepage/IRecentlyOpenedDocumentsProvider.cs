using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.BusinessLayer.PersonalHomepage
{

    /// <summary>
    /// Interface for the recently opened documents provider.
    /// </summary>
    public interface IRecentlyOpenedDocumentsProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the recently opened documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Homepage recently opened documents response
        /// </returns>
        HomepageRecentlyOpenedDocumentsResponse GetRecentlyOpenedDocuments(int userId);

        #endregion
    }
}