using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the recently view company repository.
    /// </summary>
    public interface IRecentlyViewedCompanyRepository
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
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        void DeleteByCompanyId(ICollection<int> companyIds, int loggedInUserId);

        /// <summary>
        /// Gets all.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns recently viewed companies.</returns>
        ICollection<Entity.RecentlyViewedCompany> GetAll(int loggedInUserId);

        /// <summary>
        /// Gets the last viewed company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns last recently viewed company.</returns>
        Entity.RecentlyViewedCompany GetLastViewedCompany(int companyId, int loggedInUserId);

        /// <summary>
        /// Updates the last viewed company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        void UpdateLastViewedCompany(int companyId, int loggedInUserId);

        /// <summary>
        /// Updates the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        void Update(int companyId, int loggedInUserId);

        /// <summary>
        /// Adds the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        void Add(int companyId, int loggedInUserId);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}
