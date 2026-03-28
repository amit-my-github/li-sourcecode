using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sender user provider.
    /// </summary>
    public interface IAlertSenderUserProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the user details for alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user DTO
        /// </returns>
        AppUserDTO GetUserDetailsForAlert(int userId);

        /// <summary>
        /// Gets the user preference for combined email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns combined email preference
        /// </returns>
        bool GetUserPreferenceForCombinedEmail(int userId);

        /// <summary>
        /// Gets the awareness box users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns users
        /// </returns>
        ICollection<int> GetUserIds(ICollection<int> userIds, ICollection<int> alertIds);

        /// <summary>
        /// Determines whether company exist or not during alert processing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if company exists; otherwise false.
        /// </returns>
        bool IsValidCompanyForAlertProcess(int userId);

        #endregion
    }
}