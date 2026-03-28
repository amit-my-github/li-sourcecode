using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Move user rquest class
    /// </summary>
    public class MoveUserRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveUserRequest"/> class.
        /// </summary>
        public MoveUserRequest()
        {
            UserIds = new List<int>();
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
        /// Gets or sets the current logged in user identifier.
        /// </summary>
        /// <value>
        /// The current logged in user identifier.
        /// </value>
        public int CurrentLoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the previous company identifier.
        /// </summary>
        /// <value>
        /// The previous company identifier.
        /// </value>
        public int PreviousCompanyId { get; set; }

        #endregion
    }
}
