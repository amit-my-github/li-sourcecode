using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the content API publisher access repository.
    /// </summary>
    public interface IContentApiPublisherAccessRepository
    {
        #region Methods
        
        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return granted publishers collection for specific company.
        /// </returns>
        ICollection<string> GetPublishers(int companyId);

        /// <summary>
        /// Deletes the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeletePublishers(int companyId);

        /// <summary>
        /// Saves the publishers.
        /// </summary>
        /// <param name="contentApiPublishers">The content API publishers.</param>
        void SavePublishers(ICollection<ContentApiPublisherAccess> contentApiPublishers);

        /// <summary>
        /// Gets the publisher access by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        ICollection<string> GetPublisherAccessByUserId(int userId);

        /// <summary>
        /// Cleanups the content API publisher access.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void CleanupContentApiPublisherAccess(ICollection<int> companyIds);

        #endregion
    }
}
