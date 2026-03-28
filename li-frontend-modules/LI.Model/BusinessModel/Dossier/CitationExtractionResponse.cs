namespace LI.Model.BusinessModel.Dossier
{

    /// <summary>
    /// Citation extraction response class
    /// </summary>
    public class CitationExtractionResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the internal content access code.
        /// </summary>
        /// <value>
        /// The internal content access code.
        /// </value>
        public string InternalContentAccessCode { get; set; }

        #endregion
    }
}
