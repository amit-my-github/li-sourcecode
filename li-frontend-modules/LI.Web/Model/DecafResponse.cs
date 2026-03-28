using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Decaf response class.
    /// </summary>
    public class DecafResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DecafResponse"/> class.
        /// </summary>
        public DecafResponse()
        {
            DecafInformation = new List<DecafInformation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <value>
        /// The decaf information.
        /// </value>
        public ICollection<DecafInformation> DecafInformation { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether user has access of case essence associated any source.
        /// </summary>
        /// <value>
        ///   <c>true</c> if user has access of case essence associated any source; otherwise, <c>false</c>.
        /// </value>
        public bool IsAccessible { get; set; }

        #endregion
    }
}