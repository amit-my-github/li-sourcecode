using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save sso saml request view model class
    /// </summary>
    public class SaveSsoSamlRequestViewModel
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
        public ICollection<CompanySsoSamlDataViewModel> SsoSamlDetails { get; set; }

        /// <summary>
        /// Gets or sets the sso saml identifiers.
        /// </summary>
        /// <value>
        /// The sso saml identifiers.
        /// </value>
        public ICollection<int> Ids { get; set; }
    }
}