namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Publication access export request class
    /// </summary>
    public class PublicationAccessExportRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int? PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is publisher admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublisherAdmin { get; set; }

        #endregion
    }
}
