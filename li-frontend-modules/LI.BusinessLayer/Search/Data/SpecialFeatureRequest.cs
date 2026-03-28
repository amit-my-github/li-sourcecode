using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Special feature request
    /// </summary>
    public class SpecialFeatureRequest
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureRequest"/> class.
        /// </summary>
        public SpecialFeatureRequest()
        {
            KeyParameterValues = new List<string>();
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the key parameter values.
        /// </summary>
        /// <value>
        /// The key parameter values.
        /// </value>
        public ICollection<string> KeyParameterValues { get; private set; } 
        
        #endregion
    }
}
