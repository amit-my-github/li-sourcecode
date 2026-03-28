using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the i library book management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryBookManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the library book upload essential data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Library book upload essential data
        /// </returns>
        LibraryBookUploadEssentialData GetLibraryBookUploadEssentialData(int userId);

        /// <summary>
        /// Gets the knowhow customer integration data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Knowhow customer integration data
        /// </returns>
        KnowhowCustomerIntegrationData GetKnowhowCustomerIntegrationData(int companyId);

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return library book identifier.</returns>
        long Save(LibraryBookUploadRequest request);

        /// <summary>
        /// Updates the book upload status.
        /// </summary>
        /// <param name="libraryBookId">The library book identifier.</param>
        void UpdateBookUploadStatus(long libraryBookId);

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        string GetPublisherName(int companyId);

        /// <summary>
        /// Updates the library book price.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return response status</returns>
        string UpdateLibraryBookPrice(LibraryBookPriceRequest request);

        #endregion
    }
}
