namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Open access book delete request class
    /// </summary>
    public class OpenAccessBookDeleteRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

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
        /// True if this instance is publisher admin; otherwise, false.
        /// </value>
        public bool IsPublisherAdmin { get; set; }

        #endregion
    }
}
