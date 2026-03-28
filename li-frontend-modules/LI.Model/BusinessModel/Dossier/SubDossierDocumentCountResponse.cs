namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Sub dossier document count response class
    /// </summary>
    public class SubDossierDocumentCountResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the  document count.
        /// </summary>
        /// <value>
        /// The document count.
        /// </value>
        public int DocumentCount { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier count.
        /// </summary>
        /// <value>
        /// The sub dossier count.
        /// </value>
        public int? SubDossierCount { get; set; }
    }
}
