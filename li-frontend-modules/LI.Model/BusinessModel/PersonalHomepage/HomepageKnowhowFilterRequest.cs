namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Knowhow content request class
    /// </summary>
    public class HomepageKnowhowFilterRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string Filter { get; set; }

        /// <summary>
        /// Gets or sets the type of the filter.
        /// </summary>
        /// <value>
        /// The type of the filter.
        /// </value>
        public string FilterType { get; set; }

        /// <summary>
        /// Gets or sets the filter identifier.
        /// </summary>
        /// <value>
        /// The filter identifier.
        /// </value>
        public long? FilterId { get; set; }

        #endregion
    }
}