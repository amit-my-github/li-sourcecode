namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Dossier header data class
    /// </summary>
    public class DossierHeaderData
    {
        /// <summary>
        /// Gets or sets the name of the attached alert.
        /// </summary>
        /// <value>
        /// The name of the attached alert.
        /// </value>
        public int LinkedAlertCount { get; set; }

        /// <summary>
        /// Gets or sets the news letter maximum document message.
        /// </summary>
        /// <value>
        /// The news letter maximum document message.
        /// </value>
        public long NewsletterNewResultCount { get; set; }

    }
}
