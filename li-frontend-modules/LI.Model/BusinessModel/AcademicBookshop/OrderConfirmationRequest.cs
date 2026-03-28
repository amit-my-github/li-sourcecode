namespace LI.Model.BusinessModel.AcademicBookshop
{

    /// <summary>
    /// Order confirmation request
    /// </summary>
    public class OrderConfirmationRequest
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
        /// Gets or sets the tracker identifier.
        /// </summary>
        /// <value>
        /// The tracker identifier.
        /// </value>
        public string TrackerId { get; set; }
        
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
