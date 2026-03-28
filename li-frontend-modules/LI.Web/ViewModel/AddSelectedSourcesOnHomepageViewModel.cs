using System.Collections.Generic;

namespace LI.Web.ViewModel
{

    /// <summary>
    /// Add selected source on homepage view model class
    /// </summary>
    public class AddSelectedSourceOnHomepageViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddSelectedSourceOnHomepageViewModel"/> class.
        /// </summary>
        public AddSelectedSourceOnHomepageViewModel()
        {
            AlreadyAddedSourceItems = new Dictionary<int, string>();
            NewSourceItems = new Dictionary<int, string>();
        }

        /// <summary>
        /// Gets all ready added source items.
        /// </summary>
        /// <value>
        /// All ready added source items.
        /// </value>
        public IDictionary<int, string> AlreadyAddedSourceItems { get; private set; }

        /// <summary>
        /// Gets the new source items.
        /// </summary>
        /// <value>
        /// The new source items.
        /// </value>
        public IDictionary<int, string> NewSourceItems { get; private set; }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}