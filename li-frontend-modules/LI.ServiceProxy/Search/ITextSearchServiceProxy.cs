using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Lexicon;
using LI.Model.BusinessModel.Search.QueryAssistant;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the text search service proxy.
    /// </summary>
    public interface ITextSearchServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns search response</returns>
        SearchResponse Execute(SearchRequest request);

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns navigations
        /// </returns>
        ICollection<Model.BusinessModel.Search.Navigation.NavigationGroup> GetNavigation(SearchRequest request);

        /// <summary>
        /// Gets the suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns suggestions
        /// </returns>
        SpellcheckResult GetSuggestions(string searchText);

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        SearchResponse ExecuteAlert(SearchRequest request);

        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns search response</returns>
        SearchResponse ReplayAlert(SearchRequest request);

        /// <summary>
        /// Gets the search text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Jel text suggestion response
        /// </returns>
        JelTextSearchSuggestionResponse GetSearchTextSuggestions(string searchText, int userId);

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document snippets.
        /// </returns>
        ICollection<DocumentSnippet> GetDocumentSnippets(DocumentSnippetsRequest request);

        /// <summary>
        /// Gets jel dictionaries.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns jel dictionaries.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        ICollection<string> GetJelDictionaries(int userId);

        /// <summary>
        /// Gets the auto-complete authors.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the auto-complete authors.
        /// </returns>
        ICollection<string> GetAutoCompleteAuthors(string authorSearchText);

        /// <summary>
        /// Gets the query from query assistant.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns query assistant response
        /// </returns>
        QueryAssistantResponse GetQueryFromQueryAssistant(QueryAssistantRequest request);

        #endregion
    }
}
