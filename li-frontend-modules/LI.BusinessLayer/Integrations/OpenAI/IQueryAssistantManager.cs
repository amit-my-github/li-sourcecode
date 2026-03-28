using LI.Model.BusinessModel.Search.QueryAssistant;

namespace LI.BusinessLayer.Integrations.OpenAI
{
    /// <summary>
    /// Interface for the query assistant manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IQueryAssistantManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns query assistant response
        /// </returns>
        QueryAssistantResponse GetQuery(QueryAssistantRequest request);

        #endregion
    }
}
