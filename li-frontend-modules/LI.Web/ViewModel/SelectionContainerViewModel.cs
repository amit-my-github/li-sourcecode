using System.Collections.Generic;
using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Selection container view model class
    /// </summary>
    public class SelectionContainerViewModel
    {
        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public List<SourceItem> Sources { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }
    }
}