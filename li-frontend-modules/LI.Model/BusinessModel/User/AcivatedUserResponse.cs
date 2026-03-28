using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Activate user response class
    /// </summary>
    public class ActivateUserResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public ActivateUserResponse()
        {
            ActivateUsers = new List<ActivatedUserAccount>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the activate users.
        /// </summary>
        /// <value>
        /// The activate users.
        /// </value>
        [DataMember(Order = 2, EmitDefaultValue = false)]
        public ICollection<ActivatedUserAccount> ActivateUsers { get; private set; }

        #endregion
    }
}
