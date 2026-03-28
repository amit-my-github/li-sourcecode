using LI.WebApi.Core.Constants;
using System.Runtime.Serialization;

namespace LI.WebApi.Core.Security
{
    /// <summary>
    /// Authorization error class
    /// </summary>
    [DataContract(Name = "Error", Namespace = ApiNamespace.ModelPrefix + "Security")]
    public class AuthorizationError
    {
        #region Properties

        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [DataMember(Name = "Message")]
        public string Message { get; set; }
        
        #endregion
    }
}