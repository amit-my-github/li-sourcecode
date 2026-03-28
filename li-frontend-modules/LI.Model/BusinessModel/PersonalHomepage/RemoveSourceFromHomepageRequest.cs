namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Remove source from homepage request class.
    /// </summary>
    public class RemoveSourceFromHomepageRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        #endregion
    }
}