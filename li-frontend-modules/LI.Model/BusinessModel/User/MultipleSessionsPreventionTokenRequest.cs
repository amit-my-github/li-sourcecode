namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Multiple Session Prevention Token Request Class
    /// </summary>
    public class MultipleSessionsPreventionTokenRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

    }
}
