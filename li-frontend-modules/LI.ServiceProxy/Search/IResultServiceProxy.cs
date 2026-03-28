using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the result service proxy.
    /// </summary>
    public interface IResultServiceProxy : IServiceProxyBase
    {
        #region Methods
        
        /// <summary>
        /// Gets the document by URL with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document by URL with access check response
        /// </returns>
        DocumentByUrlWithAccessCheckResponse GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest requestData);
        
        /// <summary>
        /// Gets the document identifier by URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns the document id</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetDocumentIdByUrl(string url);

        /// <summary>
        /// Gets the text search auto complete suggestions.
        /// </summary>
        /// <param name="autoCompleteSuggestionRequest">The auto complete suggestion request.</param>
        /// <returns>
        /// Returns the text search auto complete suggestions.
        /// </returns>
        ICollection<AutoCompleteGroup> GetTextSearchAutoCompleteSuggestions(AutoCompleteSuggestionRequest autoCompleteSuggestionRequest);

        #endregion
    }
}
