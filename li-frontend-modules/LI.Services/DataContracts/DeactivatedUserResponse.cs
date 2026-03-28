using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Deactivated user account class
    /// </summary>
    [DataContract]
    public class DeactivatedUserResponse
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeactivatedUserResponse"/> class.
        /// </summary>
        public DeactivatedUserResponse()
        {
            DeactivatedUsers = new List<DeactivatedUser>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [DataMember(Order = 1, EmitDefaultValue = false)]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the deactivated users.
        /// </summary>
        /// <value>
        /// The deactivated users.
        /// </value>
        [DataMember(Order=2, EmitDefaultValue=false)]
        public ICollection<DeactivatedUser> DeactivatedUsers { get; private set; }

        #endregion
    }
}
