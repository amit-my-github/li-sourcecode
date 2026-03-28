using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User list request class
    /// </summary>
    public class ValidateUserEmailsRequest
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateUserEmailsRequest"/> class.
        /// </summary>
        public ValidateUserEmailsRequest()
        {
            UserEmails = new List<string>();            
        }

        #endregion

        #region Properties 

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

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
        public ICollection<string> UserEmails { get; }
        
        #endregion

    }
}
