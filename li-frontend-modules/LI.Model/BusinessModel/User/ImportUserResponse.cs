using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Import user response class.
    /// </summary>
    public class ImportUserResponse
    {
        /// <summary>
        /// Gets or sets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public List<ImportUserDetails> UserDetails { get; set; }

        /// <summary>
        /// Gets or sets the import users status.
        /// </summary>
        /// <value>
        /// The import users status.
        /// </value>
        public string ImportUsersStatus { get; set; }
        
    }
}
