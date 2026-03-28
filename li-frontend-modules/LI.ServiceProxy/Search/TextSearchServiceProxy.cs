using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Lexicon;
using LI.Model.BusinessModel.Search.QueryAssistant;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;
using System.Globalization;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Text search service proxy class
    /// </summary>
    public class TextSearchServiceProxy : ServiceProxyBase, ITextSearchServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearchServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public TextSearchServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/TextSearch/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        public SearchResponse Execute(SearchRequest request)
        {
            return MakeRequest<SearchResponse, SearchRequest>("Execute", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns navigations
        /// </returns>
        public ICollection<Model.BusinessModel.Search.Navigation.NavigationGroup> GetNavigation(SearchRequest request)
        {
            return MakeRequest<ICollection<Model.BusinessModel.Search.Navigation.NavigationGroup>, SearchRequest>("GetNavigation", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns suggestions
        /// </returns>
        public SpellcheckResult GetSuggestions(string searchText)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"searchText", searchText}
                };
            return GetRequest<SpellcheckResult>("GetSuggestions", queryParam);
        }

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        public SearchResponse ExecuteAlert(SearchRequest request)
        {
            return MakeRequest<SearchResponse, SearchRequest>("ExecuteAlert", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        public SearchResponse ReplayAlert(SearchRequest request)
        {
            return MakeRequest<SearchResponse, SearchRequest>("ReplayAlert", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the search text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Jel text suggestion response
        /// </returns>
        public JelTextSearchSuggestionResponse GetSearchTextSuggestions(string searchText, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchText", searchText},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<JelTextSearchSuggestionResponse>("GetSearchTextSuggestions", queryParam);
        }

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document snippets.
        /// </returns>
        public ICollection<DocumentSnippet> GetDocumentSnippets(DocumentSnippetsRequest request)
        {
            return MakeRequest<ICollection<DocumentSnippet>, DocumentSnippetsRequest>("GetDocumentSnippets", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets jel dictionaries.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns jel dictionaries.
        /// </returns>
        public ICollection<string> GetJelDictionaries(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<string>>("GetJelDictionaries", queryParam);
        }

        /// <summary>
        /// Gets the auto-complete authors.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the auto-complete authors.
        /// </returns>
        public ICollection<string> GetAutoCompleteAuthors(string authorSearchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"authorSearchText", authorSearchText}
            };
            return GetRequest<List<string>>("GetAutoCompleteAuthors", queryParam);
        }

        /// <summary>
        /// Gets the query from query assistant.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns query assistant response
        /// </returns>
        public QueryAssistantResponse GetQueryFromQueryAssistant(QueryAssistantRequest request)
        {
            return MakeRequest<QueryAssistantResponse, QueryAssistantRequest>("GetQueryFromQueryAssistant", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
