namespace LI.Model.BusinessModel.Awareness.SourceSearch
{
    /// <summary>
    /// Sources by alert request class
    /// </summary>
    public class SourcesByAlertRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

    }
}
