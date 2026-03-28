using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Interface for the catalog usage report query generator.
    /// </summary>
    public interface ICatalogUsageReportQueryGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates solr query builder.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Solr query builder.</returns>
        QueryBuilder Generate(CatalogUsageReportRequest request);

        #endregion
    }
}
