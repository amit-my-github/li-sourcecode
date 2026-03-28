using System.Data;

namespace CatalogDocumentOpenLogUpdater
{
    /// <summary>
    /// Application Usage Log Processor Interface.
    /// </summary>
    public interface IApplicationUsageLogProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified catalog document information.
        /// </summary>
        /// <param name="catalogDocumentInformation">The catalog document information.</param>
        void Process(DataSet catalogDocumentInformation);

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        ///  true if this instance is solr commit otherwise false.
        /// </value>
        bool IsSolrCommit { get; set; }
        
        #endregion
    }
}