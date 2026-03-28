using System.Collections.Generic;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Source option response class
    /// </summary>
    public class SourceOptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceOptionResponse"/> class.
        /// </summary>
        public SourceOptionResponse()
        {
            SourceOptionResponseMetadata = new List<SourceOptionResponseMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the source option response metadata.
        /// </summary>
        /// <value>
        /// The source option response metadata.
        /// </value>
        public ICollection<SourceOptionResponseMetadata> SourceOptionResponseMetadata { get; private set; }

        #endregion
    }
}
