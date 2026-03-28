using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document.Data
{
    /// <summary>
    /// Decision class
    /// </summary>
    [Serializable]
    public class Decision
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="Decision"/> class.
        /// </summary>
        public Decision()
        {
            CustomAttributes = new List<CustomMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the custom attributes.
        /// </summary>
        /// <value>
        /// The custom attributes.
        /// </value>
        public ICollection<CustomMetadata> CustomAttributes { get; private set; }

        #endregion
    }
}
