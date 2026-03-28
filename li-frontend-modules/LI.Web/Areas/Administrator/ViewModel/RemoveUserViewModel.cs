using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Remove user view model class
    /// </summary>
    public class RemoveUserViewModel
    {
        /// <summary>
        /// Gets or sets the dossier type details.
        /// </summary>
        /// <value>
        /// The dossier type details.
        /// </value>
        public ICollection<DossierTypeDetailsViewModel> DossierTypeDetails { get; set; }

        /// <summary>
        /// Gets or sets the has users.
        /// </summary>
        /// <value>
        /// The has users.
        /// </value>
        public bool HasUsers { get; set; }

        /// <summary>
        /// Gets or sets the user details view model.
        /// </summary>
        /// <value>
        /// The user details view model.
        /// </value>
        public ICollection<UserDetailsViewModel> UserDetailsViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has sso user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has sso user; otherwise, <c>false</c>.
        /// </value>
        public bool HasSsoUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has admin user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has admin user; otherwise, <c>false</c>.
        /// </value>
        public bool HasAdminUser { get; set; }

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public Dictionary<string, string> AlertIds { get; set; }

        /// <summary>
        /// Gets or sets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        public Dictionary<string, string> DossierIds { get; set; }

        /// <summary>
        /// Gets or sets the share profile ids.
        /// </summary>
        /// <value>
        /// The share profile ids.
        /// </value>
        public Dictionary<string, string> ShareProfileIds { get; set; }

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<int> UserIds { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
    }
}