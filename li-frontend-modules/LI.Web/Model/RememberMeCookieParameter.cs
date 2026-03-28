namespace LI.Web.Model
{
    /// <summary>
    /// Remember me cookie parameter class.
    /// </summary>
    public class RememberMeCookieParameter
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
        /// Gets or sets the expire date time.
        /// </summary>
        /// <value>
        /// The expire date time.
        /// </value>
        public string ExpireDateTime { get; set; }

        /// <summary>
        /// Gets or sets the identity.
        /// </summary>
        /// <value>
        /// The identity.
        /// </value>
        public string Identity { get; set; }

        /// <summary>
        /// Gets or sets the automatic log on key.
        /// </summary>
        /// <value>
        /// The automatic log on key.
        /// </value>
        public string AutoLogOnKey { get; set; }

        #endregion
    }
}