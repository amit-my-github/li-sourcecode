using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add selected catalog on homepage view model class
    /// </summary>
    public class AddSelectedCatalogOnHomepageViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddSelectedCatalogOnHomepageViewModel"/> class.
        /// </summary>
        public AddSelectedCatalogOnHomepageViewModel()
        {
            NewCatalogItems = new Dictionary<int, string>();
        }

        /// <summary>
        /// Creates new catalog items.
        /// </summary>
        /// <value>
        /// The new catalog items.
        /// </value>
        public IDictionary<int, string> NewCatalogItems { get; private set; }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

    }
}