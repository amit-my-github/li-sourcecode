using LI.BusinessLayer.Search.Navigation;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.AcademicBookshop.Navigation
{
    /// <summary>
    /// Navigation Utility Class
    /// </summary>
    public static class NavigationUtility
    {
        #region Methods

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ISolrQuery GetFilter(ICollection<RawFilter> rawFilters)
        {
            var filters = new List<ISolrQuery>();
            if (rawFilters != null && rawFilters.Count > 0)
            {
                foreach (var item in rawFilters.Where(item => item.Values.Count > 0).ToList())
                {
                    if (string.Equals(item.Field, CustomNavigations.PublicationYearGroup, StringComparison.OrdinalIgnoreCase))
                    {
                        Search.Navigation.NavigationUtility.AddPublicationYearGroupFilter(item, filters);
                    }
                    else if (string.Equals(item.Field, CustomNavigations.PublicationDateYear, StringComparison.OrdinalIgnoreCase))
                    {
                        Search.Navigation.NavigationUtility.AddPublicationDateYearFilter(item, filters);
                    }
                    else
                    {
                        var values = item.Values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.EndsWith("|*", StringComparison.Ordinal) ? new FieldValue(v, false) { EscapeType = SpecialCharacterEscapeType.BooleanQueryWithSpace } : new FieldValue(v)).ToList();
                        filters.Add(new SolrMultipleValueFieldQuery(item.Field, values));
                    }
                }
            }            
            return filters.Count > 0 ? new SolrMultipleCriteriaQuery(filters, QueryOperator.And) : null;
        }


        /// <summary>
        /// Gets all navigation filter.
        /// </summary>
        /// <returns>
        /// Returns solr facets
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<ISolrFacet> GetAllNavigationFilter()
        {
            var facets = new List<ISolrFacet>
            {
                new SolrFacetField(SearchIndex.Publisher),
                new SolrFacetField(SearchIndex.LawArea)
            };
            facets.AddRange(PublicationYearGroupProvider.GetFacets());
            facets.Add(new SolrFacetRange(SearchIndex.DatePublication, new SolrDate(new DateTime(1800, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), true), "NOW")
            {
                MinCount = 1,
                Gap = "+1YEAR"
            });
            return facets;
        }

        #endregion

    }
}