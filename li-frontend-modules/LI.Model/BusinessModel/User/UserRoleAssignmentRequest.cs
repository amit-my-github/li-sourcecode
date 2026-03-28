using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User role assignment request class
    /// </summary>
    public class UserRoleAssignmentRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRoleAssignmentRequest"/> class.
        /// </summary>
        public UserRoleAssignmentRequest()
        {
            Roles = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the roles.
        /// </summary>
        /// <value>
        /// The roles.
        /// </value>
        public ICollection<string> Roles { get; private set; }

        /// <summary>
        /// Gets or sets the loggenin user identifier.
        /// </summary>
        /// <value>
        /// The loggenin user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }

        #endregion
    }
}
