using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter option request class
    /// </summary>
    public class CustomFilterOptionRequest
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterOptionRequest"/> class.
        /// </summary>
        public CustomFilterOptionRequest()
        {
            PreviewIds = new List<int>();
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
        /// Gets the preview ids.
        /// </summary>
        /// <value>
        /// The preview ids.
        /// </value>
        public ICollection<int> PreviewIds { get; private set; }

        #endregion
    }
}
