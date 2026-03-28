namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Create sub dossier request class
    /// </summary>
    public class CreateSubDossierRequest
    {
        /// <summary>
        /// Gets or sets the name of the sub dossier.
        /// </summary>
        /// <value>
        /// The name of the sub dossier.
        /// </value>
        public string SubDossierName { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the parent dossier document identifier.
        /// </summary>
        /// <value>
        /// The parent dossier document identifier.
        /// </value>
        public long ParentDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
    }
}