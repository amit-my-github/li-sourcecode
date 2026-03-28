using System.Collections.Generic;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Source option request class
    /// </summary>
    public class SourceOptionRequest
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceOptionRequest"/> class.
        /// </summary>
        public SourceOptionRequest()
        {
            SourceOptionRequestMetadata = new List<SourceOptionRequestMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets the source option metadata.
        /// </summary>
        /// <value>
        /// The source option metadata.
        /// </value>
        public ICollection<SourceOptionRequestMetadata> SourceOptionRequestMetadata { get; private set; }

        #endregion
    }
}
