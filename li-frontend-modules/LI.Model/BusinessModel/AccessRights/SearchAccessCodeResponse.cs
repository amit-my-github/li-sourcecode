using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Search access code response class
    /// </summary>
    public class SearchAccessCodeResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the user access codes.
        /// </summary>
        /// <value>
        /// The user access codes.
        /// </value>
        public ICollection<UserLevelAccessCode> UserAccessCodes { get; set; }
    }
}
