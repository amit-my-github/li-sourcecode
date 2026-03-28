using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{

    /// <summary>
    /// Modified content response class
    /// </summary>
    public class ModifiedContentResponse
    {
        #region Constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ModifiedContentResponse"/> class.
        /// </summary>
        public ModifiedContentResponse()
        {
            DocumentIds = new List<string>();            
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get;}

        #endregion
    }
}
