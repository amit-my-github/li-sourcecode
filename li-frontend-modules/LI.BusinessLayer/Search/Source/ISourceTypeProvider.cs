using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the Source type provider.
    /// </summary>
    public interface ISourceTypeProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the Source type
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Source type list</returns>
        SourceCategoryResponse GetSourceTypes(SourceCategoryRequest request);
        
        /// <summary>
        /// Determines whether the specified source is book.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns true if source type is book
        /// </returns>
        bool IsBook(string source);

        #endregion
    }
}
