namespace LI.Model.BusinessModel.Language
{
    /// <summary>
    /// Language Request Class
    /// </summary>
    public class LanguageRequest
    {
        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public string Name{ get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public string CulturalCode { get; set; }
    }
}
