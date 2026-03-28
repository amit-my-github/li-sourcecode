using Newtonsoft.Json;

namespace LI.Web.Model
{
    /// <summary>
    /// Automatic complete help center class
    /// </summary>
    public class AutoCompleteHelpCenter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        [JsonProperty("TopicId")]
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the sub topic identifier.
        /// </summary>
        /// <value>
        /// The sub topic identifier.
        /// </value>
        [JsonProperty("SubtopicId")]
        public long SubtopicId { get; set; }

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