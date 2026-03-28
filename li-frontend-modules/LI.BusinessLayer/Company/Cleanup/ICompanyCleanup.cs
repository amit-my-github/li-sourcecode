using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Company cleanup interface
    /// </summary>
    public interface ICompanyCleanup: IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Softs the delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CleanupDeleteReason> SoftDelete(string mode);

        /// <summary>
        /// Hards the delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CleanupDeleteReason> HardDelete(string mode);

        /// <summary>
        /// Gets the soft delete user data.
        /// </summary>
        /// <param name="softDeleteUsers">The soft delete users.</param>
        /// <param name="softDeleteCompanyUsers">The soft delete company users.</param>
        /// <returns></returns>
        ICollection<CleanupDeleteReason> GetSoftDeleteUserData(ICollection<CleanupDetails> softDeleteUsers, ICollection<CleanupDeleteReason> softDeleteCompanyUsers);

        #endregion
    }
}
