using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Exclude public sources access details view model class.
    /// </summary>
    public class ExcludePublicSourceViewModel
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the sub site access view models.
        /// </summary>
        /// <value>
        /// The sub site access view models.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteAccessViewModels { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }
    }
}