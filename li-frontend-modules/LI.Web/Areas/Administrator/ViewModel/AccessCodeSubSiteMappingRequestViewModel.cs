using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access code sub site mapping request view model class
    /// </summary>
    public class AccessCodeSubSiteMappingRequestViewModel
    {
        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the access code sub site mapping request detail view models.
        /// </summary>
        /// <value>
        /// The access code sub site mapping request detail view models.
        /// </value>
        public ICollection<AccessCodeSubSiteMappingRequestDetailViewModel> AccessCodeSubSiteMappingRequestDetailViewModels { get; set; }
        
        /// <summary>
        /// Gets or sets the filter option.
        /// </summary>
        /// <value>
        /// The filter option.
        /// </value>
        public string FilterOption { get; set; }

        /// <summary>
        /// Gets or sets the filter text.
        /// </summary>
        /// <value>
        /// The filter text.
        /// </value>
        public string FilterText { get; set; }
    }
}