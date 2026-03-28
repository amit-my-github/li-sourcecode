namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Delete homepage template awareness request class
    /// </summary>
    public class DeleteHomepageTemplateAwarenessRequest
    {
        /// <summary>
        /// Gets or sets the homepage template awareness identifier.
        /// </summary>
        /// <value>
        /// The homepage template awareness identifier.
        /// </value>
        public int HomepageTemplateAwarenessId { get; set; }
       
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the type of the awareness.
        /// </summary>
        /// <value>
        /// The type of the awareness.
        /// </value>
        public string AwarenessType { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }
    }
}
