using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Unblock user request class.
    /// </summary>
    public class UnblockUserRequest
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="UnblockUserRequest"/> class.
        /// </summary>
        public UnblockUserRequest()
        {
            UserIds= new List<int>();
            UserList = new List<AppUser>();
            LoggedInUserRole = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<int> UserIds { get; private set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether [call from user edit].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [call from user edit]; otherwise, <c>false</c>.
        /// </value>
        public bool CallFromUserEdit { get; set; }

        /// <summary>
        /// Gets or sets the user list.
        /// </summary>
        /// <value>
        /// The user list.
        /// </value>
        public ICollection<AppUser> UserList { get; private set; }

        /// <summary>
        /// Gets or sets the logged in user role.
        /// </summary>
        /// <value>
        /// The logged in user role.
        /// </value>
        public ICollection<string> LoggedInUserRole { get; private set; }

        #endregion
    }
}