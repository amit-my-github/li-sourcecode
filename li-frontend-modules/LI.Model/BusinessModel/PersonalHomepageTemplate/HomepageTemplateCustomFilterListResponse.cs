namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template customFilter list response class
    /// </summary>
    public class HomepageTemplateCustomFilterListResponse
    {
        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the customFilter identifier.
        /// </summary>
        /// <value>
        /// The customFilter identifier.
        /// </value>
        public int CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the name of the customFilter.
        /// </summary>
        /// <value>
        /// The name of the customFilter.
        /// </value>
        public string Name { get; set; }
    }
}
