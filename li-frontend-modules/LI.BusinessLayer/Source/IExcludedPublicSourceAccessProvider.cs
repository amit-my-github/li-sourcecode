using System.Collections.Generic;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for excluded public source access provider.
    /// </summary>
    public interface IExcludedPublicSourceAccessProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the excluded public source by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded public source.
        /// </returns>
        ICollection<string> GetExcludedPublicSourceByCompany(int companyId);

        #endregion

    }
}
