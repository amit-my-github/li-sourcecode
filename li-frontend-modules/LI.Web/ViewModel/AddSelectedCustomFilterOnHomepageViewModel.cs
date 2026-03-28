using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add selected custom filter on homepage view model class
    /// </summary>
    public class AddSelectedCustomFilterOnHomepageViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddSelectedCustomFilterOnHomepageViewModel"/> class.
        /// </summary>
        public AddSelectedCustomFilterOnHomepageViewModel()
        {
            AlreadyAddedCustomFilterItems = new Dictionary<int, string>();
            NewCustomFilterItems = new Dictionary<int, string>();
        }

        /// <summary>
        /// Gets or sets all ready added custom filter items.
        /// </summary>
        /// <value>
        /// All ready added custom filter items.
        /// </value>
        public IDictionary<int, string> AlreadyAddedCustomFilterItems { get; private set; }

        /// <summary>
        /// Gets or sets the new custom filter items.
        /// </summary>
        /// <value>
        /// The new custom filter items.
        /// </value>
        public IDictionary<int, string> NewCustomFilterItems { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}