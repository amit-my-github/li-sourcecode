using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{

    /// <summary>
    /// Deactivated user response class
    /// </summary>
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
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the deactivated users.
        /// </summary>
        /// <value>
        /// The deactivated users.
        /// </value>
        public ICollection<DeactivatedUser> DeactivatedUsers { get; private set; }

        #endregion

    }
}
