using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Result service proxy class
    /// </summary>
    public class ResultServiceProxy : ServiceProxyBase, IResultServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ResultServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/Result/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the document by URL with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document by URL with access check response
        /// </returns>
        public DocumentByUrlWithAccessCheckResponse GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest requestData)
        {
            return MakeRequest<DocumentByUrlWithAccessCheckResponse, DocumentByUrlWithAccessCheckRequest>("GetDocumentByUrlWithAccessCheck", ServiceRequestType.Post, requestData);
        }
        
        /// <summary>
        /// Gets the document identifier by URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns the document id</returns>
        public string GetDocumentIdByUrl(string url)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"url", url}
                };
            return GetRequest<string>("GetDocumentIdByUrl", queryParam);
        }

        /// /// <summary>
        /// Gets the text search auto complete suggestions.
        /// </summary>
        /// <param name="autoCompleteSuggestionRequest">The auto complete suggestion request.</param>
        /// <returns>
        /// Returns the text search auto complete suggestions.
        /// </returns>
        public ICollection<AutoCompleteGroup> GetTextSearchAutoCompleteSuggestions(AutoCompleteSuggestionRequest autoCompleteSuggestionRequest)
        {
            return MakeRequest<List<AutoCompleteGroup>, AutoCompleteSuggestionRequest>("GetTextSearchAutoCompleteSuggestions", ServiceRequestType.Post, autoCompleteSuggestionRequest);
        }

        #endregion
    }
}
