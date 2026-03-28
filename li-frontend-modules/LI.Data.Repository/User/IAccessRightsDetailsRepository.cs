using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the access rights details repository.
    /// </summary>
    public interface IAccessRightsDetailsRepository
    {
        /// <summary>
        /// Deletes the access right details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteAccessRightDetailsByUserId(int userId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

    }
}
