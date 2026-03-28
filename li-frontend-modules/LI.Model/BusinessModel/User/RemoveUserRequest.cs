using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Remove user request class
    /// </summary>
    public class RemoveUserRequest
    {

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Dictionary<int, ICollection<int>> AlertIds { get; set; }

        /// <summary>
        /// Gets or sets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Dictionary<int, ICollection<long>> DossierIds { get; set; }

        /// <summary>
        /// Gets or sets the share profile ids.
        /// </summary>
        /// <value>
        /// The share profile ids.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Dictionary<int, ICollection<int>> ShareProfileIds { get; set; }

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

        /// <summary>
        /// Gets or sets the new owner user identifier.
        /// </summary>
        /// <value>
        /// The new owner user identifier.
        /// </value>
        public int NewOwnerUserId { get; set; }

        /// <summary>
        /// Gets or sets the current logged in user identifier.
        /// </summary>
        /// <value>
        /// The current logged in user identifier.
        /// </value>
        public int CurrentLoggedInUserId { get; set; }

    }
}
