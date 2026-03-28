using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Sso configuration check request class
    /// </summary>
    public class SsoConfigurationCheckRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SsoConfigurationCheckRequest"/> class.
        /// </summary>
        public SsoConfigurationCheckRequest()
        {
            IpAddresses = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public ICollection<string> IpAddresses { get; private set; }

        /// <summary>
        /// Gets or sets the is sso test.
        /// </summary>
        /// <value>
        /// The is sso test.
        /// </value>
        public bool IsSsoTest { get; set; }

        #endregion
    }
}
