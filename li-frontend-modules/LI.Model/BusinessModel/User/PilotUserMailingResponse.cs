namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Pilot user mailing response class
    /// </summary>
    public class PilotUserMailingResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the success count.
        /// </summary>
        /// <value>
        /// The success count.
        /// </value>
        public int SuccessCount { get; set; }

        /// <summary>
        /// Gets or sets the failure count.
        /// </summary>
        /// <value>
        /// The failure count.
        /// </value>
        public int FailureCount { get; set; }
    }
}
