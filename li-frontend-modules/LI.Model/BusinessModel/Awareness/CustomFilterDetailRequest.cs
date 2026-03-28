namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filterDetail request class
    /// </summary>
    public class CustomFilterDetailRequest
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
        /// Gets or sets the custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter identifier.
        /// </value>
        public int CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the log on user identifier.
        /// </summary>
        /// <value>
        /// The log on user identifier.
        /// </value>
        public int LogOnUserId { get; set; }

        #endregion
    }
}