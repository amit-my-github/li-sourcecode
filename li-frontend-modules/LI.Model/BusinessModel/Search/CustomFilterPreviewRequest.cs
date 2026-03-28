namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Custom filter preview request class
    /// </summary>
   public class CustomFilterPreviewRequest
    {
        /// <summary>
        /// Gets or sets the preview identifier.
        /// </summary>
        /// <value>
        /// The preview identifier.
        /// </value>
        public int CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
    }
}
