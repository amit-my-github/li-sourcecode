using LI.SolrClient.Results;

namespace LibraryBookPurchaseDataMigrationTool
{
    /// <summary>
    /// Solr document provider Interface.
    /// </summary>
    public interface ISolrDocumentProvider
    {
        #region Methods

        /// <summary>
        /// Gets the solr document.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <returns>Returns the solr document.</returns>
        SolrDocument GetSolrDocument(LibraryBookPurchaseDetail log);

        #endregion
    }
}
