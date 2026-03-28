using System.Collections.Generic;
using LI.Model.BusinessModel.Search.Navigation;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source category response class
    /// </summary>
    public class SourceCategoryResponse
    {
        /// <summary>
        /// Gets or sets the navigation.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        public ICollection<NavigationItem> Navigation { get; set; }
    }
}
