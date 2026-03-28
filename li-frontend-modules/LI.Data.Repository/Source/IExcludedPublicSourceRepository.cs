using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the excluded public source repository.
    /// </summary>
    public interface IExcludedPublicSourceRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the excluded public sources.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns excluded public sources.</returns>
        ICollection<int> GetExcludedPublicSources(int companyId, int subSiteId);

        /// <summary>
        /// Deletes the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void Delete(int companyId, int subSiteId);

        /// <summary>
        /// Deletes by publisher sso details identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void Delete(ICollection<int> companyIds);

        /// <summary>
        /// Adds the specified publication title ids.
        /// </summary>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void Add(ICollection<int> publicationTitleIds, int companyId, int subSiteId);

        /// <summary>
        /// Get excluded publisher source details
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns>
        /// Returns excluded public source details
        /// </returns>
        ICollection<ExcludedPublicSourceDTO> GetExcludedPublicSourceDetails(int companyId);

        #endregion
    }
}
