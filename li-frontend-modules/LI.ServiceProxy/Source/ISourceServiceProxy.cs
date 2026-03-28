using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Interface for the source service proxy.
    /// </summary>
    public interface ISourceServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the source document identifier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources
        /// </returns>
        ICollection<SourceItem> GetSourceDocumentId(SourceDocumentIdRequest requestData);

        /// <summary>
        /// Gets the sources from solr.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Sources.
        /// </returns>
        ICollection<string> GetSourcesFromSolr(string publisher);

        #endregion
    }
}
