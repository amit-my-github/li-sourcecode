namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Access right profile detail class
    /// </summary>
    public class AccessRightProfileDetail
    {
        /// <summary>
        /// Gets or sets the profileid.
        /// </summary>
        /// <value>
        /// The profileid.
        /// </value>
        public int ProfileId { get; set; }

        /// <summary>
        /// Gets or sets the access code identifier.
        /// </summary>
        /// <value>
        /// The access code identifier.
        /// </value>
        public int AccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access to all users.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is assign to all user or not.
        /// </value>
        public bool IsAccessToAllUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExcluded { get; set; }

        /// <summary>
        /// Gets or sets the access code publication title identifier.
        /// </summary>
        /// <value>
        /// The access code publication title identifier.
        /// </value>
        public int? AccessCodePublicationTitleId { get; set; }
    }
}