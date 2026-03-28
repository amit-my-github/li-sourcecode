using System.Collections.Generic;
using Newtonsoft.Json;

namespace LI.Web.Model
{
    /// <summary>
    /// ValidateBulkUsersEmailResults class
    /// </summary>
    public class ValidateBulkUsersEmailResults
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateBulkUsersEmailResults"/> class.
        /// </summary>
        public ValidateBulkUsersEmailResults()
        {
            InvalidEmails = new List<string>();
            ValidEmails = new List<string>();
            ValidUserDetails = new List<ValidateUserFromEmail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets array of not the users email.
        /// </summary>
        /// <value>
        /// The array of not the users email.
        /// </value>
        [JsonProperty("invalidEmails")]
        public ICollection<string> InvalidEmails { get; }

        /// <summary>
        /// Gets or sets array of  the users email.
        /// </summary>
        /// <value>
        /// The array of  the users email.
        /// </value>
        [JsonProperty("validEmails")]
        public ICollection<string> ValidEmails { get; }

        /// <summary>
        /// Gets or sets the validate user details
        /// </summary>
        /// <value>
        /// The suggestions.
        /// </value>
        [JsonProperty("validUserDetails")]
        public ICollection<ValidateUserFromEmail> ValidUserDetails { get; } 

        #endregion
    }
}