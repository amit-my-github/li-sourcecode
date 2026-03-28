using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sender company provider.
    /// </summary>
    public interface IAlertSenderCompanyProvider : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of company site access information based on company identifier.
        /// </returns>
        ICollection<SubSiteInformation> GetCompanySiteAccessByCompanyId(int companyId);

        #endregion
    }
}