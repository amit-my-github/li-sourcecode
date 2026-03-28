using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for Bank provider class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBankProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the banks.</returns>
        ICollection<Bank> GetBanks(int userId);

        #endregion
    }
}