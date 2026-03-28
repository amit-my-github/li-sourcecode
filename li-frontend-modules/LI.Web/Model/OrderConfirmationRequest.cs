namespace LI.Web.Model
{
    /// <summary>
    /// Order confirmation request class
    /// </summary>
    public class OrderConfirmationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the tracker identifier.
        /// </summary>
        /// <value>
        /// The tracker identifier.
        /// </value>
        public string TrackerId { get; set; }

        /// <summary>
        /// Gets or sets the checksum.
        /// </summary>
        /// <value>
        /// The checksum.
        /// </value>
        public string Checksum { get; set; }

        #endregion
    }
}