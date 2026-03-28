using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Interface for the library report query generator.
    /// </summary>
    public interface ILibraryReportQueryGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        QueryBuilder Generate(Model.BusinessModel.Reports.Library.LibraryReportRequest request);

        /// <summary>
        /// Generates for shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        QueryBuilder GenerateForShopPurchases(Model.BusinessModel.Reports.Library.LibraryReportRequest request);

        #endregion
    }
}
