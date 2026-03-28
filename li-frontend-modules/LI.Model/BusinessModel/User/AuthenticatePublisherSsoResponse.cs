using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Authenticate publisher sso response class
    /// </summary>
    public class AuthenticatePublisherSsoResponse
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticatePublisherSsoResponse"/> class.
        /// </summary>
        public AuthenticatePublisherSsoResponse()
        {
            UserInfo = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets the user information.
        /// </summary>
        /// <value>
        /// The user information.
        /// </value>
        public Dictionary<string, string> UserInfo { get; private set; }
        
        /// <summary>
        /// Gets or sets the agent configuration file path.
        /// </summary>
        /// <value>
        /// The agent configuration file path.
        /// </value>
        public string AgentConfigFilePath { get; set; }
        
    }
}
