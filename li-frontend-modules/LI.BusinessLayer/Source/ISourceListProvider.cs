using System.Collections.Generic;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for the source list provider.
    /// </summary>
    public interface ISourceListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publication display codes.
        /// </summary>
        /// <param name="publicationIds">The publication ids.</param>
        /// <returns>
        /// Returns publication display codes
        /// </returns>
        ICollection<string> GetPublicationDisplayCodes(ICollection<int> publicationIds);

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
