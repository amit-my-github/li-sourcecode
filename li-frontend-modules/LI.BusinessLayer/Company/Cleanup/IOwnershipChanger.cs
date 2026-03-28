using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Interface for the company cleanup provider.
    /// </summary>
    public interface IOwnershipChanger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Dossiers the specified user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CompanyCleanupDetail> ChangeOwnerOfDossier(ICollection<int> userIds, string mode);

        /// <summary>
        /// Alerts the specified user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CompanyCleanupDetail> ChangeOwnerOfAlert(ICollection<int> userIds, string mode);

        /// <summary>
        /// Customs the filter.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CompanyCleanupDetail> ChangeOwnerOfCustomFilter(ICollection<int> userIds, string mode);

        /// <summary>
        /// Changes the dossier note ownership.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CompanyCleanupDetail> AssignSharedUserDossierNotesToDossierOwner(ICollection<int> userIds, string mode);

        #endregion
    }
}
