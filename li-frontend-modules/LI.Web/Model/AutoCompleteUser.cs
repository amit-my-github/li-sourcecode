using Newtonsoft.Json;

namespace LI.Web.Model
{
    /// <summary>
    /// Auto complete user class
    /// </summary>
    public class AutoCompleteUser
    {
        #region Properties

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [JsonProperty("data")]
        public string Data { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [JsonProperty("value")]
        public string Value { get; set; }

        #endregion
    }
}