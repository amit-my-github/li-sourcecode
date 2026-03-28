namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness sent request class
    /// </summary>
    public class AwarenessSentRequest
    {
        #region Properties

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
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string  Source { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it allow automatic create new awareness sent record.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow automatic create new awareness sent record; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAutoCreate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is bookshelf and dossier alert.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is bookshelf and dossier alert; otherwise, <c>false</c>.
        /// </value>
        public bool IsBookshelfAndDossierAlert { get; set; }
        
        #endregion
        
    }
}
