using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source provider.
    /// </summary>
    public interface ISourceProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the source details.
        /// </summary>
        /// <param name="sourceIds">The source ids.</param>
        /// <returns>
        /// Returns the source details from solr.
        /// </returns>
        ICollection<SolrDocument> GetSourceDetails(ICollection<int> sourceIds);

        /// <summary>
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        int? GetSourceIdBySource(string source);

        #endregion
    }
}
