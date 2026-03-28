namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access right publication view model class
    /// </summary>
    public class AccessRightPublicationViewModel
    {
        /// <summary>
        /// Gets or sets the access code identifier.
        /// </summary>
        /// <value>
        /// The access code identifier.
        /// </value>
        public int AccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the name of the publication title.
        /// </summary>
        /// <value>
        /// The name of the publication title.
        /// </value>
        public string PublicationTitleName { get; set; }
    }
}