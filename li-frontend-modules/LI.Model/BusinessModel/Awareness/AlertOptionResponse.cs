using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert option response class
    /// </summary>
    public class AlertOptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOptionResponse"/> class.
        /// </summary>
        public AlertOptionResponse()
        {
            AlertOptionResponseMetadata = new List<AlertOptionResponseMetadata>();
        }

        #endregion

        #region Properties        

        /// <summary>
        /// Gets the alert option response metadata.
        /// </summary>
        /// <value>
        /// The alert option response metadata.
        /// </value>
        public ICollection<AlertOptionResponseMetadata> AlertOptionResponseMetadata { get; private set; }

        #endregion
    }
}
