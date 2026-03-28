using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Save sso saml request class
    /// </summary>
    public class SaveSsoSamlRequest
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long SsoId { get; set; }

        /// <summary>
        /// Gets or sets the sso saml details.
        /// </summary>
        /// <value>
        /// The sso saml details.
        /// </value>
        public ICollection<CompanySsoSamlData> SsoSamlDetails { get; set; }

        /// <summary>
        /// Gets or sets the sso saml identifiers.
        /// </summary>
        /// <value>
        /// The sso saml identifiers.
        /// </value>
        public ICollection<int> Ids { get; set; }

    }
}
