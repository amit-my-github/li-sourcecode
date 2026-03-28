namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// User access code class
    /// </summary>
    public class UserAccessCode
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access.
        /// </summary>
        /// <value>
        /// true instance indicate that access code is assign to particular user or not 
        /// </value>
        public bool IsAccess { get; set; }

        /// <summary>
        /// Gets or sets the name of the publication title.
        /// </summary>
        /// <value>
        /// The name of the publication title.
        /// </value>
        public string PublicationTitleName { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }
    }
}