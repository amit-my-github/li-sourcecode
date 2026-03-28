namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Publisher class
    /// </summary>
    public class AccessRightPublisher
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the access status.
        /// </summary>
        /// <value>
        /// The access status.
        /// </value>
        public string AccessStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is contract defined.
        /// </summary>
        /// <value>
        /// true instance indicate that whether publisher contract is define or not.
        /// </value>
        public bool IsContractDefined { get; set; }

        /// <summary>
        /// Gets or sets the invocing method.
        /// </summary>
        /// <value>
        /// The invocing method.
        /// </value>
        public string InvoicingMethod { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        ///  true instance indicate that whether particular publisher is active or not.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the access count.
        /// </summary>
        /// <value>
        /// The access count.
        /// </value>
        public int AccessCount { get; set; }

        /// <summary>
        /// Gets or sets the sub site count.
        /// </summary>
        /// <value>
        /// The sub site count.
        /// </value>
        public int SubSiteCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is valid for synchronize rights.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is valid for synchronize rights; otherwise, <c>false</c>.
        /// </value>
        public bool IsValidForSyncRights { get; set; }

        /// <summary>
        /// Gets or sets the book contract.
        /// </summary>
        /// <value>
        /// The book contract.
        /// </value>
        public BookContract BookContract { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string ContactEmailAddress {  get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public bool IsShowContactEmailAddress {  get; set; }
    }
}