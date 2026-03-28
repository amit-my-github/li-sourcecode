using LI.Model.BusinessModel.PersonalHomepage;
namespace LI.ServiceProxy.PersonalHomepage
{

    /// <summary>
    /// Interface for recently opened documents provider service proxy.
    /// </summary>
    public interface IRecentlyOpenedDocumentsProviderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the recently opened documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns recently opened documents 
        /// </returns>
        HomepageRecentlyOpenedDocumentsResponse GetRecentlyOpenedDocuments(int userId);

        #endregion
    }
}