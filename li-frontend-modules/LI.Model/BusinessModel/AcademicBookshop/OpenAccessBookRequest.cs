namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Open access book request class
    /// </summary>
    public class OpenAccessBookRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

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
