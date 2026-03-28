namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Awareness new documents request class
    /// </summary>
    public class AwarenessNewDocumentsRequest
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
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }
        
        #endregion
    }
}