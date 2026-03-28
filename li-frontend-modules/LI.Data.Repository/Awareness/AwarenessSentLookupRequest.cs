using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Awareness sent lookup request class
    /// </summary>
    public class AwarenessSentLookupRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessSentLookupRequest"/> class.
        /// </summary>
        public AwarenessSentLookupRequest()
        {
            Sources = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is book shelf dossier alert.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is book shelf dossier alert; otherwise, <c>false</c>.
        /// </value>
        public bool IsBookshelfDossierAlert { get; set; }

        #endregion

    }
}
