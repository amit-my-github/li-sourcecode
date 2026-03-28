namespace LI.Core.Solr.Data
{
    /// <summary>
    /// Language field data class
    /// </summary>
    public class LanguageFieldData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the base field.
        /// </summary>
        /// <value>
        /// The base field.
        /// </value>
        public string BaseField { get; set; }

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public string CultureCode { get; set; }

        #endregion
    }
}
