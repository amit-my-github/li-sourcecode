namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Delete homepage template dossier request class
    /// </summary>
    public class DeleteHomepageTemplateDossierRequest
    {
        /// <summary>
        /// Gets or sets the homepage template dossier identifier.
        /// </summary>
        /// <value>
        /// The homepage template dossier identifier.
        /// </value>
        public int HomepageTemplateDossierId { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }
    }
}
