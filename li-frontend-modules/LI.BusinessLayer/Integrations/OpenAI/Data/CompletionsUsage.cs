namespace LI.BusinessLayer.Integrations.OpenAI.Data
{
    /// <summary>
    /// Completions usage class
    /// </summary>
    public class CompletionsUsage
    {
        #region Properties

        /// <summary>
        /// Gets or sets the completion tokens.
        /// </summary>
        /// <value>
        /// The completion tokens.
        /// </value>
        [Newtonsoft.Json.JsonProperty("completion_tokens")]
        public int CompletionTokens { get; set; }

        /// <summary>
        /// Gets or sets the prompt tokens.
        /// </summary>
        /// <value>
        /// The prompt tokens.
        /// </value>
        [Newtonsoft.Json.JsonProperty("prompt_tokens")]
        public int PromptTokens { get; set; }

        /// <summary>
        /// Gets or sets the total tokens.
        /// </summary>
        /// <value>
        /// The total tokens.
        /// </value>
        [Newtonsoft.Json.JsonProperty("total_tokens")]
        public int TotalTokens { get; set; }

        #endregion
    }
}
