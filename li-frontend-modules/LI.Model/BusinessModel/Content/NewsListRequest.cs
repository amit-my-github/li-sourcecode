namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// News list request class 
    /// </summary>
    public class NewsListRequest
    {

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company mode; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyMode { get; set; }
        
    }
}
