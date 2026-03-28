using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the user field repository.
    /// </summary>
    public interface IUserFieldRepository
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
        /// Adds the specified fields.
        /// </summary>
        /// <param name="fields">The fields.</param>
        void Add(ICollection<UserField> fields);

        /// <summary>
        /// Deletes the user fields by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the user fields by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserIds(ICollection<int> userIds);

        #endregion
    }
}
