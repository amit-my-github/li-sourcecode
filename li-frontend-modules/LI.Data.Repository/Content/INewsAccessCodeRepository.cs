using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface of news access code repository  
    /// </summary>
    public interface INewsAccessCodeRepository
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
        /// Deletes the by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        void DeleteByNewsId(int newsId);

        /// <summary>
        /// Saves the specified news access code.
        /// </summary>
        /// <param name="newsAccessCodes">The news access codes.</param>
        void Save(ICollection<NewsAccessCode> newsAccessCodes);

        /// <summary>
        /// Gets the news access code ids.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>
        /// Returns all news access code ids.
        /// </returns>
        ICollection<int> GetNewsAccessCodeIds(int newsId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
