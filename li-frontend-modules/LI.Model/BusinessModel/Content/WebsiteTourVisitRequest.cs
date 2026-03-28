namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Website tour visit request class
    /// </summary>
    public class WebsiteTourVisitRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the website tour code.
        /// </summary>
        /// <value>
        /// The website tour code.
        /// </value>
        public string WebsiteTourCode { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether remind or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if remind; otherwise, <c>false</c>.
        /// </value>
        public bool RemindMe { get; set; }

        #endregion
    }
}
