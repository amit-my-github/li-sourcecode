using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the i query generator.
    /// </summary>
    public interface IQueryGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        QueryBuilder Generate(AutoCompleteReportRequest requestData);

        /// <summary>
        /// Gets the facets query.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns Query builder
        /// </returns>
        QueryBuilder GetFacetsQuery(string fieldName);

        #endregion
    }
}
