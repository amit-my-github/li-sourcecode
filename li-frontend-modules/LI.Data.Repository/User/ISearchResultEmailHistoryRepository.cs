using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the search result email history repository.
    /// </summary>
    public interface ISearchResultEmailHistoryRepository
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
        /// Deletes the search result email histories.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteSearchResultEmailHistories(int userId);

        /// <summary>
        /// Gets email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email contacts which was used by user recently.</returns>
        ICollection<string> GetEmailContacts(int userId);

        /// <summary>
        /// Gets the email history.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email usage history of user.</returns>
        ICollection<SearchResultEmailHistory> GetEmailHistories(int userId);

        /// <summary>
        /// Adds the specified email history contacts.
        /// </summary>
        /// <param name="emailHistoryContacts">The email history contacts.</param>
        void Add(ICollection<SearchResultEmailHistory> emailHistoryContacts);

        /// <summary>
        /// Updates the specified email history contacts ids.
        /// </summary>
        /// <param name="emailHistoryContactsIds">The email history contacts ids.</param>
        void Update(ICollection<int> emailHistoryContactsIds);

        /// <summary>
        /// Removes the specified email history contacts.
        /// </summary>
        /// <param name="emailHistoryContactsIds">The email history contacts ids.</param>
        void Remove(ICollection<int> emailHistoryContactsIds);

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool DeleteRecentEmailAddress(int userId, string emailAddress);

        #endregion
    }
}
