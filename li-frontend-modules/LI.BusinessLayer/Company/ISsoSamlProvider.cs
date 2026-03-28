using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the  sso saml data provider.
    /// </summary>
    public interface ISsoSamlProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the sso saml details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details
        /// </returns>
        ICollection<CompanySsoSamlData> GetSsoSamlDetails(int companyId, long ssoId);

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details
        /// </returns>
        ICollection<SsoSamlData> GetSsoSamlBySsoId(long ssoId);
    }
}
