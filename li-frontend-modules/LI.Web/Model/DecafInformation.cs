using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Decaf information class
    /// </summary>
    public class DecafInformation
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DecafInformation"/> class.
        /// </summary>
        public DecafInformation()
        {
            DecafMetadata = new List<DecafMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the decaf metadata.
        /// </summary>
        /// <value>
        /// The decaf metadata.
        /// </value>
        public ICollection<DecafMetadata> DecafMetadata { get; private set; }

        /// <summary>
        /// Gets or sets the in view request URL.
        /// </summary>
        /// <value>
        /// The in view request URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string InViewRequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        #endregion
    }
}