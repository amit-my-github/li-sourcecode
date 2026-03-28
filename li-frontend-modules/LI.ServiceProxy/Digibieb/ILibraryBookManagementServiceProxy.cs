using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;

namespace LI.ServiceProxy.Digibieb
{
    /// <summary>
    /// Interface for the i library book management service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface ILibraryBookManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns law areas.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        LibraryBookUploadEssentialData GetLibraryBookUploadEssentialData(int userId);

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        long Save(LibraryBookUploadRequest request);

        /// <summary>
        /// Gets the knowhow customer integration.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Knowhow customer integration data
        /// </returns>
        KnowhowCustomerIntegrationData GetKnowhowCustomerIntegration(int companyId);

        /// <summary>
        /// Updates the book upload status.
        /// </summary>
        /// <param name="libraryBookId">The library book identifier.</param>
        void UpdateBookUploadStatus(long libraryBookId);

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return publisher name</returns>
        string GetPublisherName(int companyId);

        /// <summary>
        /// Updates the library book price.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        string UpdateLibraryBookPrice(LibraryBookPriceRequest requestData);

        #endregion
    }
}
