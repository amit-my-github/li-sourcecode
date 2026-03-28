using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News language mapping repository interface
    /// </summary>
    public interface INewsLanguageMappingRepository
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
        /// Saves the specified news language mappings.
        /// </summary>
        /// <param name="newsLanguageMappings">The news language mappings.</param>
        void Save(ICollection<NewsLanguageMapping> newsLanguageMappings);

        /// <summary>
        /// Deletes the by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        void DeleteByNewsId(int newsId);

        /// <summary>
        /// Gets the news language mapping ids.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>Return language ids</returns>
        ICollection<long> GetNewsLanguageMappingIds(int newsId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}