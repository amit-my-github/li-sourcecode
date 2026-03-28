namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier note details for permalink response class
    /// </summary>
    public class DossierNoteDetailsForPermalinkResponse
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier note identifier.
        /// </summary>
        /// <value>
        /// The dossier note identifier.
        /// </value>
        public long? DossierNoteId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}
