using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User list response class
    /// </summary>
    public class UserListResponse
    {
        #region Constructor

        /// <summary>
        /// Users the list request.
        /// </summary>
        public UserListResponse()
        {
            Users = new List<UserData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user list.
        /// </summary>
        /// <value>
        /// The user list.
        /// </value>
        public ICollection<UserData> Users { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the user active status tolerance time.
        /// </summary>
        /// <value>
        /// The user active status tolerance time.
        /// </value>
        public DateTime UserActiveStatusToleranceTime { get; set; }

        #endregion
    }
}