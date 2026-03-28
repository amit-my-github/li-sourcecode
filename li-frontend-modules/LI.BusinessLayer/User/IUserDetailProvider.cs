using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user detail provider.
    /// </summary>
    public interface IUserDetailProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the accessible sites for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of accessible sites
        /// </returns>
        ICollection<SiteInformationDTO> GetAccessibleSitesForUser(int userId);

        /// <summary>
        /// Gets email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email contacts which was used by user recently.</returns>
        ICollection<string> GetEmailContacts(int userId);

        ///<summary>
        ///Gets the user identifier by user email
        /// </summary>
        /// <param name="email">The user email.</param>
        /// <returns>Returns identifier for specific user</returns>
        int GetUserIdByEmail(string email);

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Language
        /// </returns>
        string GetLanguage(int userId);

        /// <summary>
        /// Gets the library catalog admin user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns Library catalog admin user detail</returns>
        AppUserDTO GetLibraryCatalogAdminUser(int companyId);

        /// <summary>
        /// Gets the accessible sites for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///Returns list of accessible sites
        /// </returns>
        ICollection<SubSiteInformation> GetAccessibleSitesByUser(int userId);

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email verification status.
        /// </returns>
        bool GetEmailVerificationStatus(int userId);

        /// <summary>
        /// Gets the user session detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        UserSessionDetail GetUserSessionDetail(UserSessionDetailRequest request);

        /// <summary>
        /// Gets the user session detail after site selection.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        UserSessionDetail GetUserSessionDetailAfterSiteSelection(int userId, int companyId);

        /// <summary>
        /// Determines whether the specified user identifier is teacher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is teacher; otherwise, <c>false</c>.
        /// </returns>
        bool IsTeacher(int userId);

        /// <summary>
        /// Determines whether is wetten document open preference set for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if wetten document open preference is set for the specified user identifier; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        bool IsWettenDocumentOpenPreferenceSet(int userId);

        /// <summary>
        /// Gets the wetten document open preference.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns wetten document open preference of user.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        string GetWettenDocumentOpenPreference(int userId);

        #endregion

    }
}
