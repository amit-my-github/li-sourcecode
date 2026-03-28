namespace LI.Web.ViewModel.Logging
{
    /// <summary>
    /// Interesting term usage log view model class
    /// </summary>
    public class InterestingTermUsageLogViewModel
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document position.
        /// </summary>
        /// <value>
        /// The document position.
        /// </value>
        public int DocumentPosition { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the changes made.
        /// </summary>
        /// <value>
        /// The changes made.
        /// </value>
        public string ChangesMade { get; set; }

        /// <summary>
        /// Gets or sets the search session identifier.
        /// </summary>
        /// <value>
        /// The search session identifier.
        /// </value>
        public string SearchSessionId { get; set; }

        #endregion
    }
}