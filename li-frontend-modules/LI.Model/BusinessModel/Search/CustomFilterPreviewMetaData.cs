namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Custom filter preview metadata class
    /// </summary>
    public class CustomFilterPreviewMetadata
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show filter with option text.
        /// </summary>
        /// <value>
        /// <c>true</c> if it shows filter with option text; otherwise, <c>false</c>.
        /// </value>
        public bool ShowFilterWithOptionText { get; set; }
    }
}
