using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Usercleanup interface
    /// </summary>
    public interface IUserCleanup : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Softs the delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CleanupDetails> SoftDelete(string mode);

        /// <summary>
        /// Hards the delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        ICollection<CleanupDetails> HardDelete(string mode);

        #endregion
    }
}
