using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Department and function area list provider class.
    /// </summary>
    public class DepartmentAndFunctionAreaListProvider : BusinessBase, IDepartmentAndFunctionAreaListProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentAndFunctionAreaListProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public DepartmentAndFunctionAreaListProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            SubSiteCode = subSiteCode;
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="departmentRequest">The department request.</param>
        /// <returns>
        /// Returns the departments.
        /// </returns>
        public ICollection<string> GetDepartments(DepartmentRequest departmentRequest)
        {
            if (departmentRequest != null && departmentRequest.CompanyId > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.CompanyId, departmentRequest.CompanyId.ToString(CultureInfo.InvariantCulture)))
                {
                    Start = 0,
                    Rows = 0,
                    Facet = new FacetParameters
                    {
                        Facets = new ISolrFacet[]
                                    {
                                        new SolrFacetField(AppUsageIndex.Department)

                                    },
                        MinCount = 1,
                        Limit = -1
                    }
                };
                var startDate = departmentRequest.StartDate.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                var endDate = departmentRequest.EndDate.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                queryBuilder.FilterQueries = new List<ISolrQuery> { ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate,CultureInfo.InvariantCulture), Convert.ToInt32(endDate,CultureInfo.InvariantCulture)) };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return ParseSearchResult(result, AppUsageIndex.Department);
            }
            return new List<string>();
        }

        /// <summary>
        /// Gets the function areas.
        /// </summary>
        /// <param name="functionRequest">The function request.</param>
        /// <returns>
        /// Returns the function areas.
        /// </returns>
        public ICollection<string> GetFunctionAreas(FunctionRequest functionRequest)
        {
            if (functionRequest != null && functionRequest.CompanyId > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.CompanyId, functionRequest.CompanyId.ToString(CultureInfo.InvariantCulture)))
                {
                    Start = 0,
                    Rows = 0,
                    Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField(AppUsageIndex.FunctionArea) }, MinCount = 1, Limit = -1 }
                };
                if (functionRequest.Department == DepartmentType.NoDepartment)
                {
                    queryBuilder.FilterQueries = new List<ISolrQuery> { new SolrRangeQuery<string>(AppUsageIndex.DepartmentSearch, "\"\"", null).Not() };
                }
                else if (!string.IsNullOrWhiteSpace(functionRequest.Department))
                {
                    queryBuilder.FilterQueries = new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.DepartmentSearch, functionRequest.Department) };
                }
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return ParseSearchResult(result, AppUsageIndex.FunctionArea);
            }
            return new List<string>();
        }

        /// <summary>
        /// Parses the search result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="facetFields">The facet fields.</param>
        /// <returns>
        /// Returns the List of department and function area from solr.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1309:UseOrdinalStringComparison", MessageId = "System.Linq.Enumerable.Distinct<System.String>1(System.Collections.Generic.IEnumerable`1<System.String>,System.Collections.Generic.IEqualityComparer`1<System.String>)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1309:UseOrdinalStringComparison", MessageId = "System.Linq.Enumerable.Distinct<System.String>(System.Collections.Generic.IEnumerable`1<System.String>,System.Collections.Generic.IEqualityComparer`1<System.String>)", Justification = "support for strings with unusual characters like é or ö is needed.")]
        private static ICollection<string> ParseSearchResult(SolrResult result, string facetFields)
        {
            if (result != null && result.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(facetFields))
            {
                var solrFacetData = result.FacetFields[facetFields].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (solrFacetData.Any())
                {
                    return solrFacetData.Select(keyValuePair => keyValuePair.Key).Distinct(StringComparer.InvariantCultureIgnoreCase).ToList();
                }
            }
            return new List<string>();
        }

        #endregion
    }
}
