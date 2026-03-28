namespace LI.Model.BusinessModel.SearchV2.Profile
{
    /// <summary>
    /// Automatic filter information class
    /// </summary>
    public class AutoFilterInformation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is negative.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is negative; otherwise, <c>false</c>.
        /// </value>
        public bool IsNegative { get; set; }

        #endregion
    }
}
