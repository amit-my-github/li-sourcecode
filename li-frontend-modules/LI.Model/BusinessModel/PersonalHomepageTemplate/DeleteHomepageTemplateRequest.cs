namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Delete homepage template request class
    /// </summary>
   public class DeleteHomepageTemplateRequest
    {
        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
    }
}
