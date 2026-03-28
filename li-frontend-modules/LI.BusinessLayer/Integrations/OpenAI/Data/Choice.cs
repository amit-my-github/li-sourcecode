namespace LI.BusinessLayer.Integrations.OpenAI.Data
{
    /// <summary>
    /// Choice class
    /// </summary>
    public class Choice
    {
        #region Properties

        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [Newtonsoft.Json.JsonProperty("message")]
        public ChatMessage Message { get; set; }

        #endregion
    }
}
