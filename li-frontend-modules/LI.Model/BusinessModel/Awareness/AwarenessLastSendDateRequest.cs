using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness last send date request class
    /// </summary>
    public class AwarenessLastSendDateRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessLastSendDateRequest"/> class.
        /// </summary>
        public AwarenessLastSendDateRequest()
        {
            AwarenessIds = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the awareness ids.
        /// </summary>
        /// <value>
        /// The awareness ids.
        /// </value>
        public ICollection<int> AwarenessIds { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}