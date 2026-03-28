using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Wolters kluwer access right information class
    /// </summary>
    public class WoltersKluwerAccessRightInformation
    {
        #region Constructor and Fianlizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerAccessRightInformation"/> class.
        /// </summary>
        public WoltersKluwerAccessRightInformation()
        {
            WoltersKluwerAccessRights = new List<WoltersKluwerAccessRight>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is success.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is success; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the wolters kluwer access rights.
        /// </summary>
        /// <value>
        /// The wolters kluwer access rights.
        /// </value>
        public ICollection<WoltersKluwerAccessRight> WoltersKluwerAccessRights { get; private set; }

        #endregion
    }
}
