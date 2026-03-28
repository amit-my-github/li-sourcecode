using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Import user request class.
    /// </summary>
    public class ImportUserRequest
    {
        /// <summary>
        /// Gets or sets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public List<ImportUserDetails> UserDetails { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int? LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is confirm.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is confirm; otherwise, <c>false</c>.
        /// </value>
        public bool IsConfirm { get; set; }
    }
}
