namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Language mapping view model class
    /// </summary>
    public class LanguageMappingViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mapped.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mapped; otherwise, <c>false</c>.
        /// </value>
        public bool IsMapped { get; set; }

        /// <summary>
        /// Gets or sets the language identifier.
        /// </summary>
        /// <value>
        /// The language identifier.
        /// </value>
        public long LanguageId { get; set; }

        #endregion
    }
}