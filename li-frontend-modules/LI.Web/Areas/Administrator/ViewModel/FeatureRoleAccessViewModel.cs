using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feature role access view model class
    /// </summary>
    public class FeatureRoleAccessViewModel : FeatureCompanyAccessViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the roles list.
        /// </summary>
        /// <value>
        /// The roles list.
        /// </value>
        public ICollection<SecurityRole> Roles { get; set; }

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        /// <value>
        /// The role.
        /// </value>
        public string Role { get; set; }

        #endregion
    }
}