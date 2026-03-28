namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage RSS feed delete request class
    /// </summary>
    public class HomepageRssFeedDeleteRequest
    {
        /// <summary>
        /// Gets or sets the homepage RSS feed identifier.
        /// </summary>
        /// <value>
        /// The homepage RSS feed identifier.
        /// </value>
        public int HomepageRssFeedId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }
       
    }
}
