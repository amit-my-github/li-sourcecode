using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the company access rights provider.
    /// </summary>
    public interface IDigibiebAccessRightsProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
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
        /// Returns digibieb access code based on publisher name
        /// </returns>
        ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodesByPublisher(string name, int companyId, string searchText);

        /// <summary>
        /// Gets the publisher by ISBN.
        /// </summary>
        /// <param name="isbnNumber">The ISBN.</param>
        /// <returns>
        /// Returns publisher name
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        string GetPublisherByIsbn(string isbnNumber);

    }
}