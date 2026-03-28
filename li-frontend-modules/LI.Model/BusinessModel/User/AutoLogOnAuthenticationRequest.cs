using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Automatic log on authentication request class
    /// </summary>
    public class AutoLogOnAuthenticationRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLogOnAuthenticationRequest"/> class.
        /// </summary>
        public AutoLogOnAuthenticationRequest()
        {
            IpAddresses = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the ip addresses.
        /// </summary>
        /// <value>
        /// The ip addresses.
        /// </value>
        public ICollection<string> IpAddresses { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso log on.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is sso log on; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoLogOn { get; set; }

        #endregion
    }
}
