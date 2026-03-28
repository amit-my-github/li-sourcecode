using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the law area service proxy.
    /// </summary>
    public interface ILawAreaServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns law areas
        /// </returns>
        SourceCategoryResponse GetLawAreas(SourceCategoryRequest requestData);

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>
        /// Returns law areas
        /// </returns>
        ICollection<string> GetLawAreas();

        #endregion
    }
}

