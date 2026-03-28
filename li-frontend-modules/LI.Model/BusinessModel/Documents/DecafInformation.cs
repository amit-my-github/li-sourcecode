using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Decaf information class.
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
        /// Gets or sets a value indicating whether user has access of case essence associated any source.
        /// </summary>
        /// <value>
        ///   <c>true</c> if user has access of case essence associated any source; otherwise, <c>false</c>.
        /// </value>
        public bool IsAccessible { get; set; }

        #endregion

    }
}
