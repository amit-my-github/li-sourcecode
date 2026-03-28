using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source document identifier provider.
    /// </summary>
    public interface ISourceDocumentIdProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the source document identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns List of source
        /// </returns>
        ICollection<SourceItem> GetSourceDocumentId(SourceDocumentIdRequest request);
    }
}
