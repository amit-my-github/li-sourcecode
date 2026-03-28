using System.Collections.Generic;

namespace LI.BusinessLayer.Integrations.OpenAI.Data
{
    /// <summary>
    /// Chat request class
    /// </summary>
    public class ChatRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatRequest"/> class.
        /// </summary>
        public ChatRequest()
        {
            Messages = new List<ChatMessage>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [Newtonsoft.Json.JsonProperty("user")]
        public string User { get; set; }

        /// <summary>
        /// Gets or sets the name of the model.
        /// </summary>
        /// <value>
        /// The name of the model.
        /// </value>
        [Newtonsoft.Json.JsonProperty("model")]
        public string Model { get; set; }

        /// <summary>
        /// Gets or sets the maximum tokens.
        /// </summary>
        /// <value>
        /// The maximum tokens.
        /// </value>
        [Newtonsoft.Json.JsonProperty("max_tokens")]
        public int? MaxTokens { get; set; }

        /// <summary>
        /// Gets or sets the temperature.
        /// </summary>
        /// <value>
        /// The temperature.
        /// </value>
        [Newtonsoft.Json.JsonProperty("temperature")]
        public float? Temperature { get; set; }

        /// <summary>
        /// Gets or sets the top p.
        /// </summary>
        /// <value>
        /// The top p.
        /// </value>
        [Newtonsoft.Json.JsonProperty("top_p")]
        public float? TopP { get; set; }

        /// <summary>
        /// Gets or sets the frequency penalty.
        /// </summary>
        /// <value>
        /// The frequency penalty.
        /// </value>
        [Newtonsoft.Json.JsonProperty("frequency_penalty")]
        public float? FrequencyPenalty { get; set; }

        /// <summary>
        /// Gets or sets the presence penalty.
        /// </summary>
        /// <value>
        /// The presence penalty.
        /// </value>
        [Newtonsoft.Json.JsonProperty("presence_penalty")]
        public float? PresencePenalty { get; set; }

        /// <summary>
        /// Gets the messages.
        /// </summary>
        /// <value>
        /// The messages.
        /// </value>
        [Newtonsoft.Json.JsonProperty("messages")]
        public ICollection<ChatMessage> Messages { get; private set; }

        #endregion
    }
}
