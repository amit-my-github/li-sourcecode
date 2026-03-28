using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the preview parser.
    /// </summary>
    public interface IPreviewParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Source preview response
        /// </returns>
        SourcePreviewResponse ParseResult(SolrDocument document, long? dossierId, int? userId, int? companyId);

        #endregion
    }
}
