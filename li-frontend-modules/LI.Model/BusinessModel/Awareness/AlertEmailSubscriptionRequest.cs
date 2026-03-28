namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert email subscription request class
    /// </summary>
    public class AlertEmailSubscriptionRequest
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the should add subcription.
        /// </summary>
        /// <value>
        /// The should add subcription.
        /// </value>
        public bool? IsSubscribe { get; set; }
    }
}