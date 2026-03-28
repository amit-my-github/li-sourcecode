using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the application user extra data.
    /// </summary>
    public interface IAppUserExtraDataRepository
    {
        #region Methods

        /// <summary>
        /// Gets the user extra data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user extra data
        /// </returns>
        List<AppUser_ExtraData> GetUserExtraData(int userId);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteByUserId(int userId);

        /// <summary>
        /// Adds the range.
        /// </summary>
        /// <param name="data">The data.</param>
        void AddRange(ICollection<AppUser_ExtraData> data);

        #endregion
    }
}
