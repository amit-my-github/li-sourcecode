using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb navigation utility class
    /// </summary>
    public static class DigibiebNavigationUtility
    {
        /// <summary>
        /// Json facet for recent published books(monthly,weekly) 
        /// </summary>
        private static readonly List<PublishedBookFilter> LatestPublicationBooks = new List<PublishedBookFilter>
        {
            new PublishedBookFilter(DigibiebShopFilterType.RecentlyPublishedWeeklyBooks, new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(DateTime.Now.AddDays(-7).Date, true), new SolrDate(DateTime.Now.Date, true))),
            new PublishedBookFilter(DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(DateTime.Now.AddDays(-30).Date, true), new SolrDate(DateTime.Now.Date, true))),
            new PublishedBookFilter(DigibiebShopFilterType.RecentlyAddedWeeklyBooks, new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(DateTime.Now.AddDays(-7).Date, true),new SolrDate( DateTime.Now.Date, true))),
            new PublishedBookFilter(DigibiebShopFilterType.RecentlyAddedMonthlyBooks, new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(DateTime.Now.AddDays(-30).Date, true),new SolrDate( DateTime.Now.Date, true)))
        };

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <param name="purchasedBookSources">The purchased book sources.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ISolrQuery GetFilter(ICollection<RawFilter> rawFilters, ICollection<int?> purchasedBookSources)
        {
            var filters = new List<ISolrQuery>();
            if (rawFilters != null && rawFilters.Count > 0)
            {
                filters = ConstructFilters(rawFilters, purchasedBookSources);
            }
            if (filters.Count > 1)
            {
                return new SolrMultipleCriteriaQuery(filters, QueryOperator.And);
            }
            else if (filters.Count == 1)
            {
                return filters[0];
            }
            return null;
        }

        /// <summary>
        /// Constructs the filters.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <param name="purchasedBookSources">The purchased book sources.</param>
        /// <returns>
        /// Returns List of solr filters
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static List<ISolrQuery> ConstructFilters(ICollection<RawFilter> rawFilters, ICollection<int?> purchasedBookSources)
        {
            var filters = new List<ISolrQuery>();
            foreach (var item in rawFilters.Where(item => item.Values.Count > 0).ToList())
            {
                if (string.Equals(item.Field, DigibiebShopFilterType.RecentlyAdded, StringComparison.OrdinalIgnoreCase) || string.Equals(item.Field, CustomNavigations.PublicationDate, StringComparison.OrdinalIgnoreCase))
                {
                    AddLatestPublicationBooksFilter(item, filters);
                }
                else if (string.Equals(item.Field, DigibiebShopFilterType.LibraryFilter, StringComparison.OrdinalIgnoreCase))
                {
                    if (purchasedBookSources.HasItem())
                    {
                        var sourceQuery = new SolrMultipleValueFieldQuery(SearchIndex.SourceId, purchasedBookSources.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)));
                        filters.Add(item.IsNegative ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, sourceQuery.Not() }, QueryOperator.And) : (ISolrQuery)new SolrMultipleValueFieldQuery(SearchIndex.SourceId, purchasedBookSources.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))));
                    }
                    else
                    {
                        filters.Add(new SolrHasValueQuery(SearchIndex.Source));
                    }
                }
                else if (string.Equals(item.Field, CustomNavigations.PublicationYearGroup, StringComparison.OrdinalIgnoreCase))
                {
                    NavigationUtility.AddPublicationYearGroupFilter(item, filters);
                }
                else if (string.Equals(item.Field, CustomNavigations.PublicationDateYear, StringComparison.OrdinalIgnoreCase))
                {
                    NavigationUtility.AddPublicationDateYearFilter(item, filters);
                }
                else
                {
                    var values = item.Values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.EndsWith("|*", StringComparison.Ordinal) ? new FieldValue(v, false) { EscapeType = SpecialCharacterEscapeType.BooleanQueryWithSpace } : new FieldValue(v)).ToList();
                    filters.Add(item.IsNegative ? (ISolrQuery)new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, new SolrMultipleValueFieldQuery(item.Field, values).Not() }, QueryOperator.And) : new SolrMultipleValueFieldQuery(item.Field, values));
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets json facet by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns Published Book Filter object
        /// </returns>
        public static PublishedBookFilter GetByName(string name)
        {
            return string.IsNullOrWhiteSpace(name) ? null : LatestPublicationBooks.Where(g => string.Equals(g.Name, name, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
        }


        /// <summary>
        /// Gets the latest publication books facets.
        /// </summary>
        /// <returns>
        /// Returns latest publication books facets
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SolrJsonFacet> GetLatestPublicationBooksFacets()
        {
            return LatestPublicationBooks.Select(g => new SolrJsonFacet(g.Name, JsonFacetType.Query) { QueryFacetParameters = new JsonQueryFacetParameters(g.Filter) }).ToList();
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
            facets.AddRange(GetLatestPublicationBooksFacets());
            facets.AddRange(PublicationYearGroupProvider.GetFacets());
            facets.Add(new SolrFacetRange(SearchIndex.DatePublication, new SolrDate(new DateTime(1800, 1, 1), true), "NOW")
            {
                MinCount = 1,
                Gap = "+1YEAR"
            });
            return facets;
        }


        /// <summary>
        /// Adds the latest publication books filter.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="filters">The filters.</param>
        private static void AddLatestPublicationBooksFilter(RawFilter item, ICollection<ISolrQuery> filters)
        {
            var innerQueries = (from value in item.Values select GetByName(value) into @group where @group != null select item.IsNegative ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, new SolrNotQuery(@group.Filter) }, QueryOperator.And) : @group.Filter).ToList();
            if (innerQueries.Count > 0)
            {
                filters.Add(new SolrMultipleCriteriaQuery(innerQueries));
            }
        }
    }
}
