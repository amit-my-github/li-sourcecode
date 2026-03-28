using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access code sub site mapping view model class
    /// </summary>
    public class AccessCodeSubSiteMappingViewModel
    {
        /// <summary>
        /// Gets or sets the filter options.
        /// </summary>
        /// <value>
        /// The filter options.
        /// </value>
        public ICollection<SelectListItem> FilterOptions { get; set; }

        /// <summary>
        /// Gets or sets the access code sub site mapping detail view models.
        /// </summary>
        /// <value>
        /// The access code sub site mapping detail view models.
        /// </value>
        public ICollection<AccessCodeSubSiteMappingDetailViewModel> AccessCodeSubSiteMappingDetailViewModels { get; set; }

        /// <summary>
        /// Gets or sets the default filter option.
        /// </summary>
        /// <value>
        /// The default filter option.
        /// </value>
        public string DefaultFilterOption { get; set; }
    }
}