namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Add to homepage template awareness list response class
    /// </summary>
    public class AddToHomepageTemplateAwarenessListResponse
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the awareness.
        /// </summary>
        /// <value>
        /// The type of the awareness.
        /// </value>
        public string AwarenessType { get; set; }
    }
}
