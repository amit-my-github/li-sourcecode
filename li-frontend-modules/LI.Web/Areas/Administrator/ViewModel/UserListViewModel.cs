using System;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User ListView model class
    /// </summary>
    public class UserListViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="UserListViewModel"/> class.
        /// </summary>
        public UserListViewModel()
        {
            Users= new List<UserDetailsViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user list.
        /// </summary>
        /// <value>
        /// The user list.
        /// </value>
        public ICollection<UserDetailsViewModel> Users { get; private set; }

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

        /// <summary>
        /// Gets or sets a value indicating whether [allow move users action].
        /// </summary>
        /// <value>
        /// <c>true</c> if [allow move users action]; otherwise, <c>false</c>.
        /// </value>
        public bool AllowMoveUsersAction { get; set; }

        #endregion
    }
}