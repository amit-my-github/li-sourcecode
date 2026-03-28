namespace LI.Web.Areas.Administrator.ViewModel
{

    /// <summary>
    /// Access code sub site mapping request detail view model class
    /// </summary>
    public class AccessCodeSubSiteMappingRequestDetailViewModel
    {
        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the access code identifier.
        /// </summary>
        /// <value>
        /// The access code identifier.
        /// </value>
        public int AccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mapped.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is mapped; otherwise, <c>false</c>.
        /// </value>
        public bool IsMapped { get; set; }
    }
}