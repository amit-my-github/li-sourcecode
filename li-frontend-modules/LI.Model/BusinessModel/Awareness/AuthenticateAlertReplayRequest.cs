using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Authenticate alert replay request class
    /// </summary>
    public class AuthenticateAlertReplayRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticateAlertReplayRequest"/> class.
        /// </summary>
        public AuthenticateAlertReplayRequest()
        {
            UserRoles = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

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
        /// Gets or sets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public ICollection<string> UserRoles { get; }

        #endregion
    }
}