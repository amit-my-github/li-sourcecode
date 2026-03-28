namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company edit response class.
    /// </summary>
    public class CompanyEditResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the company Status.
        /// </summary>
        /// <value>
        /// The Knowhow Status.
        /// </value>
        public string CompanyStatus { get; set; }
    }
}
