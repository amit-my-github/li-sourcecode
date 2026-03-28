using System.Collections.Generic;

namespace LI.BusinessLayer.Integrations.OpenAI.Data
{
    /// <summary>
    /// Chat response class
    /// </summary>
    public class ChatResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatResponse"/> class.
        /// </summary>
        public ChatResponse()
        {
            Choices = new List<Choice>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the model.
        /// </summary>
        /// <value>
        /// The name of the model.
        /// </value>
        [Newtonsoft.Json.JsonProperty("model")]
        public string Model { get; set; }

        /// <summary>
        /// Gets the choices.
        /// </summary>
        /// <value>
        /// The choices.
        /// </value>
        [Newtonsoft.Json.JsonProperty("choices")]
        public ICollection<Choice> Choices { get; private set; }

        /// <summary>
        /// Gets or sets the usage.
        /// </summary>
        /// <value>
        /// The usage.
        /// </value>
        [Newtonsoft.Json.JsonProperty("usage")]
        public CompletionsUsage Usage { get; set; }

        #endregion
    }
}
