namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Subtopic detail class
    /// </summary>
    public class SubtopicDetail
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
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// returns true instance is enabled; otherwise false.
        /// </value>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the steps count.
        /// </summary>
        /// <value>
        /// The steps count.
        /// </value>
        public long StepsCount { get; set; }

        /// <summary>
        /// Gets or sets the icon.
        /// </summary>
        /// <value>
        /// The icon.
        /// </value>
        public string Icon { get; set; }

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
