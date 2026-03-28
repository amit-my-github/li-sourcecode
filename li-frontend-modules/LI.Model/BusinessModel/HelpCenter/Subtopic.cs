namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Subtopic class
    /// </summary>
    public class Subtopic
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the icon.
        /// </summary>
        /// <value>
        /// The icon.
        /// </value>
        public string Icon { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// True if this instance is enabled otherwise, false.
        /// </value>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance allow in new tab.
        /// </summary>
        /// <value>
        /// True if this instance is allow in new tab otherwise, false.
        /// </value>
        public bool AllowInNewTab { get; set; }

        #endregion
    }
}
