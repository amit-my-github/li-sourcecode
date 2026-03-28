namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Create subdossier response class
    /// </summary>
    public class CreateSubDossierResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the dossier header identifier.
        /// </summary>
        /// <value>
        /// The dossier header identifier.
        /// </value>
        public long DossierHeaderId { get; set; }
    }
}