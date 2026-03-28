namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Query assistant configuration request class
    /// </summary>
    public class QueryAssistantConfigurationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the model.
        /// </summary>
        /// <value>
        /// The name of the model.
        /// </value>
        public string ModelName { get; set; }

        /// <summary>
        /// Gets or sets the maximum tokens.
        /// </summary>
        /// <value>
        /// The maximum tokens.
        /// </value>
        public int MaxTokens { get; set; }

        /// <summary>
        /// Gets or sets the temperature.
        /// </summary>
        /// <value>
        /// The temperature.
        /// </value>
        public float Temperature { get; set; }

        /// <summary>
        /// Gets or sets the top p.
        /// </summary>
        /// <value>
        /// The top p.
        /// </value>
        public float TopP { get; set; }

        /// <summary>
        /// Gets or sets the frequency penalty.
        /// </summary>
        /// <value>
        /// The frequency penalty.
        /// </value>
        public float FrequencyPenalty { get; set; }

        /// <summary>
        /// Gets or sets the presence penalty.
        /// </summary>
        /// <value>
        /// The presence penalty.
        /// </value>
        public float PresencePenalty { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        /// True, if it is active; otherwise false.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the content of the system.
        /// </summary>
        /// <value>
        /// The content of the system.
        /// </value>
        public string SystemContent { get; set; }

        /// <summary>
        /// Gets or sets the content of the assistant.
        /// </summary>
        /// <value>
        /// The content of the assistant.
        /// </value>
        public string AssistantContent { get; set; }

        /// <summary>
        /// Gets or sets the modified by.
        /// </summary>
        /// <value>
        /// The modified by.
        /// </value>
        public int ModifiedBy { get; set; }

        /// <summary>
        /// Gets or sets the added by.
        /// </summary>
        /// <value>
        /// The added by.
        /// </value>
        public int AddedBy { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remark { get; set; }

        #endregion
    }
}
