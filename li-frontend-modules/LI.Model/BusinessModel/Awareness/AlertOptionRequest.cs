using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert option request class
    /// </summary>
    public class AlertOptionRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOptionRequest"/> class.
        /// </summary>
        public AlertOptionRequest()
        {
            AlertIds = new List<int>();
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
        /// Gets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public ICollection<int> AlertIds { get; private set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion
    }
}
