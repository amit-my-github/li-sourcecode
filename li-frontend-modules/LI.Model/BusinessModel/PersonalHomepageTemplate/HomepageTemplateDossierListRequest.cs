namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier list request class
    /// </summary>
    public class HomepageTemplateDossierListRequest
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int HomepageTemplateId { get; set; }
    }
}
