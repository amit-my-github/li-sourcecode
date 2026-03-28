namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Change password response class
    /// </summary>
    public class ChangePasswordResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is term condition accepted.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is term condition accepted; otherwise, <c>false</c>.
        /// </value>
        public bool IsTermConditionAccepted { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}
