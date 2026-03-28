namespace LI.Web.ViewModel
{
    /// <summary>
    ///Change pinned homepage awareness view model class. 
    /// </summary>
    public class ChangePinnedHomepageAwarenessViewModel
    {
        /// <summary>
        /// Gets or sets the homepage awareness identifier.
        /// </summary>
        /// <value>
        /// The homepage awareness identifier.
        /// </value>
        public int HomepageAwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the type of the awareness.
        /// </summary>
        /// <value>
        /// The type of the awareness.
        /// </value>
        public string AwarenessType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pinned.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pinned; otherwise, <c>false</c>.
        /// </value>
        public bool IsPinned { get; set; }
    }
}