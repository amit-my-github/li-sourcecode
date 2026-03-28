using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// User list request class
    /// </summary>
    public class ValidateBulkUserListViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DossierType.
        /// </summary>
        /// <value>
        /// The Dossier Type.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets the array of users emails.
        /// </summary>
        /// <value>
        /// The array of users email.
        /// </value>
        public ICollection<string> UserEmails { get; set; } 

        #endregion
    }
}
