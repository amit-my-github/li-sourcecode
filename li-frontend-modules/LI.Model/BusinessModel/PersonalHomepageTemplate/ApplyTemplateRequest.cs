namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{

    /// <summary>
    /// Apply template request class
    /// </summary>
    public class ApplyTemplateRequest
    {

        /// <summary>
        /// Gets or sets the user identifier list.
        /// </summary>
        /// <value>
        /// The user identifier list.
        /// </value>
        public int HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the apply homepage template scope.
        /// </summary>
        /// <value>
        /// The apply homepage template scope.
        /// </value>
        public int ApplyHomepageTemplateScope { get; set; }
    }
}
