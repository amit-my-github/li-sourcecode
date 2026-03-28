using Newtonsoft.Json;

namespace LI.Web.Model
{
    /// <summary>
    /// Autocomplete suggestion class
    /// </summary>
    public class ValidateUserFromEmail
    {

        /// <summary>
        /// Gets or sets the fullname of user.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [JsonProperty("Name")]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets user identifier
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [JsonProperty("UserId")]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [JsonProperty("Email")]
        public string Email { get; set; }
    }
}