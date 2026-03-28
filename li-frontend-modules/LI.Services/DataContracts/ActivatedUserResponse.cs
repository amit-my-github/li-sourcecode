using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Activate user response class
    /// </summary>
    [DataContract]
    public class ActivatedUserResponse
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public ActivatedUserResponse()
        {
            ActivateUsers = new List<ActivatedUser>();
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
        /// Gets or sets the activate users.
        /// </summary>
        /// <value>
        /// The activate users.
        /// </value>
        [DataMember(Order = 2, EmitDefaultValue = false)]
        public ICollection<ActivatedUser> ActivateUsers { get; private set; }

        #endregion
        
    }
}
