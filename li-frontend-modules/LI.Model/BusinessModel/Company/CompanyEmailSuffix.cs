namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company email suffix class
    /// </summary>
    public class CompanyEmailSuffix
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the email suffix.
        /// </summary>
        /// <value>
        /// The email suffix.
        /// </value>
        public string EmailSuffix { get; set; }
    }
}
