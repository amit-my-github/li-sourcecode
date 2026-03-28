using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// API user class
    /// </summary>
    public class ApiUser
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiUser"/> class.
        /// </summary>
        public ApiUser()
        {
            Roles = new List<string>();
            AccessibleSubSites = new List<string>();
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
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the roles.
        /// </summary>
        /// <value>
        /// The roles.
        /// </value>
        public ICollection<string> Roles { get; private set; }

        /// <summary>
        /// Gets or sets the accessible sub sites.
        /// </summary>
        /// <value>
        /// The accessible sub sites.
        /// </value>
        public ICollection<string> AccessibleSubSites { get; private set; }

        #endregion
    }
}
