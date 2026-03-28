using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Password mail information class.
    /// </summary>
    public class PasswordMailInfo
    {

        #region Properties
        
        /// <summary>
        /// Gets or sets the logged in user role.
        /// </summary>
        /// <value>
        /// The logged in user role.
        /// </value>
        public ICollection<string> LoggedInUserRole { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public AppUser User { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the site code list.
        /// </summary>
        /// <value>
        /// The site code list.
        /// </value>
        public ICollection<SiteInformationDTO> SiteCodeList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is unblock user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is unblock user; otherwise, <c>false</c>.
        /// </value>
        public bool IsUnblockUser { get; set; }

        /// <summary>
        /// Gets or sets the sso password generated.
        /// </summary>
        /// <value>
        /// true if sso password generated otherwise,false
        /// </value>
        public bool SsoPasswordGenerated { get; set; }

        #endregion

    }
}
