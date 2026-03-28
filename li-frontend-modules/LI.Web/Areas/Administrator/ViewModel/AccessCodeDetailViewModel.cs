using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access code detail view model class
    /// </summary>
    public class AccessCodeDetailViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<SubSiteMapperViewModel> SubSites { get; set; }
    }
}