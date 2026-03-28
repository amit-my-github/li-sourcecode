namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Publication titles data class
    /// </summary>
    public class PublicationTitlesData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the publication.
        /// </summary>
        /// <value>
        /// The name of the publication.
        /// </value>
        public string PublicationName { get; set; }

        /// <summary>
        /// Gets or sets the publication identifier.
        /// </summary>
        /// <value>
        /// The publication identifier.
        /// </value>
        public int PublicationId { get; set; }

        #endregion
    }
}
