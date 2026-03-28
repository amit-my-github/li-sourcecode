using LI.WebApi.Core.Constants;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.User
{
    /// <summary>
    /// Automatic login token response class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [DataContract(Name = "Response", Namespace = ApiNamespace.ModelPrefix + "Version2/User")]
    public class AutoLoginTokenResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [DataMember(Order = 1)]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>
        /// The token.
        /// </value>
        [DataMember(Order = 2)]
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the expired on.
        /// </summary>
        /// <value>
        /// The expired on.
        /// </value>
        [DataMember(Order = 3)]
        public string ExpiredOn { get; set; } 
        
        #endregion

    }
}