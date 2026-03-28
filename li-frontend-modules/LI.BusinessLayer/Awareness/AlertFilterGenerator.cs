using LI.BusinessLayer.Search.Query;
using LI.Core.Search.Navigation;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert filter generator class.
    /// </summary>
    public class AlertFilterGenerator : BusinessBase, IAlertFilterGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AlertAuthorization class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public AlertFilterGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Generates the alert filter.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <param name="excludedFilters">The excluded filters.</param>
        /// <returns>
        /// Returns the alert filter generated query.
        /// </returns>
        public string GenerateAlertFilter(ICollection<string> filters, ICollection<string> excludedFilters)
        {
            var addElement = new XElement("filterqueries");
            if (filters != null)
            {
                foreach (var filterRecord in filters)
                {
                    if (!string.IsNullOrWhiteSpace(filterRecord))
                    {
                        if (SolrQueryComment.HasComment(filterRecord))
                        {
                            var requestedFilter = SolrQueryComment.Extract(filterRecord);
                            if (!string.IsNullOrWhiteSpace(requestedFilter?.Query) && requestedFilter.Query.IndexOf(CustomNavigations.DossierTags + ":", StringComparison.OrdinalIgnoreCase) != -1)
                                continue;
                        }
                        if (filterRecord.Contains(CustomNavigations.CustomFilters + ":")) continue;
                        var filterQueryTextElement = new XElement("query");
                        filterQueryTextElement.Add(new XElement("fq", new XCData(filterRecord)));
                        addElement.Add(filterQueryTextElement);
                    }
                }
            }
            if (excludedFilters != null)
            {
                foreach (var excludeFilter in excludedFilters)
                {
                    if (!string.IsNullOrWhiteSpace(excludeFilter))
                    {
                        var excludefilterQueryTextElement = new XElement("query");
                        excludefilterQueryTextElement.Add(new XElement("nofq", new XCData(excludeFilter)));
                        addElement.Add(excludefilterQueryTextElement);
                    }
                }
            }
            return addElement.ToString(SaveOptions.DisableFormatting);
        }
        
        #endregion
    }
}
