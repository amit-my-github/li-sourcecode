using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// cleanup provider class.
    /// </summary>
    public class CleanupProvider : BusinessBase, ICleanupProvider
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public CleanupProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Gets the user information.
        /// </summary>
        /// <param name="softDeletedUserDetails">The soft deleted user details.</param>
        /// <param name="softDeletedUserCompanyDetails">The soft deleted user company details.</param>
        /// <param name="hardDeleteCompanyUserDetails">The hard delete company user details.</param>
        /// <param name="hardDeleteUserDetails">The hard delete user details.</param>
        /// <returns>Return user information.</returns>
        public ICollection<CleanupDetails> GetUserInformation(ICollection<CleanupDetails> softDeletedUserDetails, ICollection<CleanupDeleteReason> softDeletedUserCompanyDetails, ICollection<CleanupDeleteReason> hardDeleteCompanyUserDetails, ICollection<CleanupDetails> hardDeleteUserDetails)
        {
            var users = new List<CleanupDetails>();
            if (softDeletedUserDetails != null && softDeletedUserDetails.Count > 0)
            {
                users.AddRange(softDeletedUserDetails.Select(data => new CleanupDetails
                {
                    UserId = data.UserId,
                    UserEmail = data.UserEmail,
                    CompanyId = data.CompanyId,
                    CompanyName = data.CompanyName,
                    DeletedType = CleanupType.SoftDelete,
                    Status = data.Status,
                    Error = data.Error,
                    DeletedReason = data.DeletedReason
                }));
            }
            if (softDeletedUserCompanyDetails != null && softDeletedUserCompanyDetails.Count > 0)
            {
                foreach (var company in softDeletedUserCompanyDetails.Where(company => company.DeletedUsers.Count > 0))
                {
                    users.AddRange(company.DeletedUsers.Select(user => new CleanupDetails
                    {
                        UserId = user.UserId,
                        CompanyName = user.CompanyName,
                        UserEmail = user.UserEmail,
                        CompanyId = user.CompanyId,
                        DeletedType = CleanupType.SoftDelete,
                        DeletedReason = user.DeletedReason,
                        Status = user.Status,
                        Error = user.Error
                    }));
                }
            }
            if (hardDeleteCompanyUserDetails != null && hardDeleteCompanyUserDetails.Count > 0)
            {
                foreach (var company in hardDeleteCompanyUserDetails)
                {
                    if (company.DeletedUsers.Count > 0)
                    {
                        users.AddRange(company.DeletedUsers.Select(user => new CleanupDetails
                        {
                            UserId = user.UserId,
                            CompanyName = user.CompanyName,
                            UserEmail = user.UserEmail,
                            CompanyId = user.CompanyId,
                            DeletedType = CleanupType.HardDelete,
                            DeletedReason = user.DeletedReason,
                            Status = user.Status,
                            Error = user.Error
                        }));
                    }
                }
            }
            if (hardDeleteUserDetails != null && hardDeleteUserDetails.Count > 0)
            {
                users.AddRange(hardDeleteUserDetails);
            }
            return users;
        }

        /// <summary>
        /// Gets the company information.
        /// </summary>
        /// <param name="softDeletedCompanyDetails">The soft deleted company details.</param>
        /// <param name="hardDeletedCompanyDetails">The hard deleted company details.</param>
        /// <returns>Return the company information.</returns>
        public ICollection<CleanupDetails> GetCompanyInformation(ICollection<CleanupDeleteReason> softDeletedCompanyDetails, ICollection<CleanupDeleteReason> hardDeletedCompanyDetails)
        {
            var companys = new List<CleanupDetails>();
            if (softDeletedCompanyDetails != null)
            {
                companys.AddRange(softDeletedCompanyDetails.Select(data => new CleanupDetails
                {
                    CompanyId = data.Id,
                    CompanyName = data.CompanyName,
                    DeletedType = CleanupType.SoftDelete,
                    DeletedReason = data.DeletedReason,
                    Status = ResponseStatus.Success,
                    Error = data.Error
                }));
            }
            if (hardDeletedCompanyDetails != null)
            {
                companys.AddRange(hardDeletedCompanyDetails.Select(data => new CleanupDetails
                {
                    CompanyId = data.Id,
                    CompanyName = data.CompanyName,
                    DeletedType = CleanupType.HardDelete,
                    DeletedReason = data.DeletedReason,
                    Status = data.Status,
                    Error = data.Error
                }));
            }
            return companys;
        }
    }

    #endregion
}
