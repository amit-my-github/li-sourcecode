namespace LI.Model.BusinessModel.Search.QueryAssistant
{
    /// <summary>
    /// Query assistant request class
    /// </summary>
    public class QueryAssistantRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        #endregion
    }
}
