namespace LI.Web.ViewModel.Logging
{
    /// <summary>
    /// Auto Complete usage log view model class.
    /// </summary>
    public class AutoCompleteUsageLogViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string AutoCompleteSearchText { get; set; }

        /// <summary>
        /// Gets or sets the result position.
        /// </summary>
        /// <value>
        /// The result position.
        /// </value>
        public int AutoCompleteResultPosition { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string AutoCompleteCategory { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete pre search text.
        /// </summary>
        /// <value>
        /// The pre search text.
        /// </value>
        public string AutoCompletePreSearchText { get; set; }

        #endregion
    }
}