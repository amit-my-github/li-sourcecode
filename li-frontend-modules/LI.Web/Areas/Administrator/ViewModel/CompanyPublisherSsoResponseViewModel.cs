using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company publisher sso response view model class
    /// </summary>
    public class CompanyPublisherSsoResponseViewModel
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public long CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the publisher sso responses.
        /// </summary>
        /// <value>
        /// The publisher sso responses.
        /// </value>
        public ICollection<PublisherSsoResponse> PublisherSsoResponses { get; set; }

    }
}