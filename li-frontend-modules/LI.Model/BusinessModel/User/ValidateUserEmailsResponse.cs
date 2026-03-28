using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User list request class
    /// </summary>
    public class ValidateUserEmailsResponse
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateUserEmailsResponse"/> class.
        /// </summary>
        public ValidateUserEmailsResponse()
        {
            InvalidEmails = new List<string>();
            ValidEmails = new List<string>();
            ValidBulkEmailResponse = new List<ValidateUsersFromEmailData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Invalid Emais of array which is not registere.
        /// </summary>
        /// <value>
        /// The invalid emails from added for shared list which is not registered .
        /// </value>
        public ICollection<string> InvalidEmails { get; }

        /// <summary>
        /// Gets or sets the valid Emais of array which is registere.
        /// </summary>
        /// <value>
        /// The valid emails from added for shared list which is registered .
        /// </value>
        public ICollection<string> ValidEmails { get; }

        /// <summary>
        /// Gets or sets the userdetails like user id and name from added emials.
        /// </summary>
        /// <value>
        /// the userdetails like user id and name from added emials.
        /// </value>
        public ICollection<ValidateUsersFromEmailData> ValidBulkEmailResponse { get; } 

        #endregion

    }
}
