namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Internal content request class
    /// </summary>
    public class InternalContentRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the internal content identifier.
        /// </summary>
        /// <value>
        /// The internal content identifier.
        /// </value>
        public long? InternalContentId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion

    }
}
