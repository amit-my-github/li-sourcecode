using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for the bank provider service proxy.
    /// </summary>
    public interface IBankProviderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the banks.</returns>
        ICollection<Bank> GetBanks(int userId);

        #endregion
    }
}