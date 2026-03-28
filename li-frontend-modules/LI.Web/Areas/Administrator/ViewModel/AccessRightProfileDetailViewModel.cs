namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access right profile detail view model.
    /// </summary>
    public class AccessRightProfileDetailViewModel
    {
        /// <summary>
        /// Gets or sets the access code publication title identifier.
        /// </summary>
        /// <value>
        /// The access code publication title identifier.
        /// </value>
        public int AccessCodePublicationTitleId { get; set; }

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
    }
}