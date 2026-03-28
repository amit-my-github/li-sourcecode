namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Feature user access data class
    /// </summary>
    public class FeatureUserAccessData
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
        /// Gets or sets the company identifier.
        /// </summary>s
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
        /// Gets or sets the login user identifier.
        /// </summary>
        /// <value>
        /// The login user identifier.
        /// </value>
        public int LogOnUserId { get; set; }

        #endregion
    }
}