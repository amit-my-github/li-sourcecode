using LI.Core.Document;
using LI.Data.Entity.DTO;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the automatic login token provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public interface IAutoLoginTokenProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return authorization status</returns>
        string IsAuthorized(int userId);

        /// <summary>
        /// Verifies the specified user identifier and update first log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user email address with status.</returns>
        AutoLogOnResponse VerifyAndUpdateFirstLogOn(int userId);

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="userInformation">The user information.</param>
        /// <param name="isAutoLoginUser">if set to <c>true</c> then validate existing user for automatic login.</param>
        /// <returns>
        /// Returns validation status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        string ValidateUser(AppUserDTO userInformation, bool isAutoLoginUser);

        #endregion

    }
}