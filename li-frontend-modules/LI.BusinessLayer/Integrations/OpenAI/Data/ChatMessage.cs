namespace LI.BusinessLayer.Integrations.OpenAI.Data
{
    /// <summary>
    /// Chat message class
    /// </summary>
    public class ChatMessage
    {
        #region Properties

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        /// <value>
        /// The role.
        /// </value>
        [Newtonsoft.Json.JsonProperty("role")]
        public string Role { get; set; }

        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        [Newtonsoft.Json.JsonProperty("content")]
        public string Content { get; set; }

        #endregion
    }
}
