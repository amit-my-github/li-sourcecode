using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the source type service proxy.
    /// </summary>
    public interface ISourceTypeServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the Source type
        /// </summary>
        /// <param name="requestData">The request.</param>
        /// <returns>Returns Source type list</returns>
        SourceCategoryResponse GetSourceTypes(SourceCategoryRequest requestData);


        /// <summary>
        /// Determines whether the specified source is book.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// return true if source type is book
        /// </returns>
        bool IsBook(string source);

        #endregion
    }
}
