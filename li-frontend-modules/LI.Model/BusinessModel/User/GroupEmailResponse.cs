using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Group email response class
    /// </summary>
    public class GroupEmailResponse
    {

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public List<AppUser> Users { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}