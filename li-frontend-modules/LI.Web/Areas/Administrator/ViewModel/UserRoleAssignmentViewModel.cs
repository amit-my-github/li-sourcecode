using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User role assignment view model class
    /// </summary>
    public class UserRoleAssignmentViewModel
    {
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
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the roles.
        /// </summary>
        /// <value>
        /// The roles.
        /// </value>
        public List<SecurityRole> Roles { get; set; }

        /// <summary>
        /// Gets or sets the super administrators.
        /// </summary>
        /// <value>
        /// The super administrators.
        /// </value>
        public List<string> SuperAdministrators { get; set; }

        /// <summary>
        /// Gets or sets the company administrators.
        /// </summary>
        /// <value>
        /// The company administrators.
        /// </value>
        public List<string> CompanyAdministrators { get; set; }
    }
}