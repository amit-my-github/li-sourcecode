namespace LI.BusinessLayer.Integrations.OpenAI
{
    /// <summary>
    /// Interface for the query assistant service.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IQueryAssistantService : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chat completions.
        /// </summary>
        /// <param name="requestBody">The request body.</param>
        /// <returns>
        /// Returns chat completions response
        /// </returns>
        string GetChatCompletions(string requestBody);

        #endregion
    }
}
