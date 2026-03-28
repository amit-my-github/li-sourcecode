namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Search logging class
    /// </summary>
    public class SearchLogging
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }
        
        /// <summary>
        /// Gets or sets the initiated from.
        /// </summary>
        /// <value>
        /// The initiated from.
        /// </value>
        public string InitiatedFrom { get; set; }

        /// <summary>
        /// Gets or sets the personal home widget.
        /// </summary>
        /// <value>
        /// The personal home widget.
        /// </value>
        public string PersonalHomeWidget { get; set; }

        #endregion
    }
}
