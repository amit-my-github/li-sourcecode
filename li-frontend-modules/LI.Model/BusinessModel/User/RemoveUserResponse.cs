using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Remove user response class
    /// </summary>
    public class RemoveUserResponse
    {
        /// <summary>
        /// Gets or sets the dossier type details.
        /// </summary>
        /// <value>
        /// The dossier type details.
        /// </value>
        public ICollection<DossierTypeDetails> DossierTypeDetails { get; set; }

        /// <summary>
        /// Gets or sets the has users.
        /// </summary>
        /// <value>
        /// The has users.
        /// </value>
        public bool HasUsers { get; set; }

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
    }
}
