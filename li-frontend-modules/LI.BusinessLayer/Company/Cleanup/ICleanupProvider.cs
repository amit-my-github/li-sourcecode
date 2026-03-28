using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// cleanup provider interface
    /// </summary>
    public interface ICleanupProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the user information.
        /// </summary>
        /// <param name="softDeletedUserDetails">The soft deleted user details.</param>
        /// <param name="softDeletedUserCompanyDetails">The soft deleted user company details.</param>
        /// <param name="hardDeleteCompanyUserDetails">The hard delete company user details.</param>
        /// <param name="hardDeleteUserDetails">The hard delete user details.</param>
        /// <returns></returns>
        ICollection<CleanupDetails> GetUserInformation(ICollection<CleanupDetails> softDeletedUserDetails, ICollection<CleanupDeleteReason> softDeletedUserCompanyDetails, ICollection<CleanupDeleteReason> hardDeleteCompanyUserDetails, ICollection<CleanupDetails> hardDeleteUserDetails);

        /// <summary>
        /// Gets the company information.
        /// </summary>
        /// <param name="softDeletedCompanyDetails">The soft deleted company details.</param>
        /// <param name="hardDeletedCompanyDetails">The hard deleted company details.</param>
        /// <returns></returns>
        ICollection<CleanupDetails> GetCompanyInformation(ICollection<CleanupDeleteReason> softDeletedCompanyDetails, ICollection<CleanupDeleteReason> hardDeletedCompanyDetails);

        #endregion
    }
}
    