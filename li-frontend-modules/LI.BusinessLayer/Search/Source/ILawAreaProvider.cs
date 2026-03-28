using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the law area provider.
    /// </summary>
    public interface ILawAreaProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// get the law areas
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns law areas</returns>
        SourceCategoryResponse GetLawAreas(SourceCategoryRequest request);
        
        #endregion
    }
}
