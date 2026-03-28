using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Activate user request class
    /// </summary>
    public class ActivateUserRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivateUserRequest"/> class.
        /// </summary>
        public ActivateUserRequest()
        {
            UserIds = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<int> UserIds { get; private set; }

        #endregion
    }
}
