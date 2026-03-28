namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Create dossier response class
    /// </summary>
    public class CreateDossierResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }
    }
}