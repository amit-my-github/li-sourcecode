using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add selected awareness on homepage view model class
    /// </summary>
    public class AddSelectedAwarenessOnHomepageViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddSelectedAwarenessOnHomepageViewModel"/> class.
        /// </summary>
        public AddSelectedAwarenessOnHomepageViewModel()
        {
            AllReadyAddedAwarenessItems = new Dictionary<int, string>();
            NewAwarenessItems = new Dictionary<int, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets all ready added awareness items.
        /// </summary>
        /// <value>
        /// All ready added awareness items.
        /// </value>
        public IDictionary<int, string> AllReadyAddedAwarenessItems { get; private set; }

        /// <summary>
        /// Gets or sets new awareness items.
        /// </summary>
        /// <value>
        /// The new awareness items.
        /// </value>
        public IDictionary<int, string> NewAwarenessItems { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}