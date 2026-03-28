namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Activated user account class
    /// </summary>
    public class ActivatedUserAccount
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the email status.
        /// </summary>
        /// <value>
        /// The email status.
        /// </value>
        public string EmailStatus { get; set; }
    }
}
