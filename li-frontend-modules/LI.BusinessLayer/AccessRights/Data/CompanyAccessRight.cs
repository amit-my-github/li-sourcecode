namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Company access right
    /// </summary>
    public class CompanyAccessRight
    {

        /// <summary>
        /// Gets or sets the access code identifier.
        /// </summary>
        /// <value>
        /// The access code identifier.
        /// </value>
        public int AccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is excluded; otherwise, <c>false</c>.
        /// </value>
        public bool IsExcluded { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        public string Operation { get; set; }

    }
}
