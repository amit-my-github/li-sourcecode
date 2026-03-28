namespace LI.Web.ViewModel
{
    /// <summary>
    /// Delete homepage awareness view model class
    /// </summary>
    public class DeleteHomepageAwarenessViewModel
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
    }
}