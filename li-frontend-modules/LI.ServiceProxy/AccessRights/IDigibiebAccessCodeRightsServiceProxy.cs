using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.ServiceProxy.AccessRights
{

    /// <summary>
    /// Interface for the digibieb access code rights service proxy.
    /// </summary>
    public interface IDigibiebAccessCodeRightsServiceProxy : IServiceProxyBase
    {
        #region Methods
       
        
        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns all publishers
        /// </returns>
        ICollection<AccessRightPublisher> GetPublishers(int companyId);

        /// <summary>
        /// Gets the digibieb access codes by publisher.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns digibieb access code bassed on publisher name
        /// </returns>
        ICollection<AccessCode> GetDigibiebAccessCodesByPublisher(string name, int companyId, string searchText);

        /// <summary>
        /// Saves the digibieb access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveDigibiebAccessCodes(SaveCompanyAccessRightRequest requestData);

        /// <summary>
        /// Imports the access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return status with Non-license and non-Isbn data
        /// </returns>
        ImportDigibiebAccessResponse ImportAccess(ImportDigibiebAccessRequest requestData);

        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveLibraryBookCollectionAccess(LibraryBookCollectionAccessSaveRequest requestData);

        /// <summary>
        /// Gets the publisher by isbn.
        /// </summary>
        /// <param name="isbnNumber">The isbn number.</param>
        /// <returns>
        /// Returns publisher name
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        string GetPublisherByIsbn(string isbnNumber);

        #endregion
    }
}