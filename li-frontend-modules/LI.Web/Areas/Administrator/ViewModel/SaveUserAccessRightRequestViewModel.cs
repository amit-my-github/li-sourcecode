using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save user access right request view model class
    /// </summary>
    public class SaveUserAccessRightRequestViewModel
    {
        /// <summary>
        /// Gets or sets the user access codes.
        /// </summary>
        /// <value>
        /// The user access codes.
        /// </value>
        public ICollection<UserLevelAccessCode> UserAccessCodes { get; set; }
    }
}