using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the book contract document provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookContractDocumentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns the solr documents.
        /// </returns>
        ICollection<SolrDocument> GetSolrDocuments(ICollection<string> accessCodes);

        #endregion
    }
}
