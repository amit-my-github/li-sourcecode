using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter option response class
    /// </summary>
    public class CustomFilterOptionResponse
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterOptionResponse"/> class.
        /// </summary>
        public CustomFilterOptionResponse()
        {
            CustomFilterOptionResponseMetadata = new List<CustomFilterOptionResponseMetadata>();
        }

        #endregion

        #region Properties        

        /// <summary>
        /// Gets or sets the custom filter option response metadata.
        /// </summary>
        /// <value>
        /// The custom filter option response metadata.
        /// </value>
        public ICollection<CustomFilterOptionResponseMetadata> CustomFilterOptionResponseMetadata { get; private set; }

        #endregion
    }
}
