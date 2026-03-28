using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User email history manager interface.
    /// </summary>
    public interface IUserEmailHistoryManager : IBusinessBase
    {
        /// <summary>
        /// Updates the specified email contacts.
        /// </summary>
        /// <param name="emailAddresses">The email addresses.</param>
        /// <param name="userId">The user identifier.</param>
        void Update(ICollection<string> emailAddresses, int userId);

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string DeleteRecentEmailAddress(int userId, string emailAddress);
    }
}
