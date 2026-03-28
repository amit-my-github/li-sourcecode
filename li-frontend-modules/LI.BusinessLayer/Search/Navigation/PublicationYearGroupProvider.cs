using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Publication year group provider class
    /// </summary>
    public static class PublicationYearGroupProvider
    {
        #region Member variables

        private static readonly List<PublicationYearGroup> Groups = new List<PublicationYearGroup>
        {
            new PublicationYearGroup("2010-heden", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(2010, 01, 01), true), null), 1, false),
            new PublicationYearGroup("2020-*", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(2020, 01, 01), true), null), 1, true),
            new PublicationYearGroup("2010-2019", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(2010, 01, 01), true), new SolrDate(new DateTime(2019, 12, 31), true)), 2, true),
            new PublicationYearGroup("2000-2009", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(2000, 01, 01), true), new SolrDate(new DateTime(2009, 12, 31), true)), 3, true),
            new PublicationYearGroup("1990-1999", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(1990, 01, 01), true), new SolrDate(new DateTime(1999, 12, 31), true)), 4, true),
            new PublicationYearGroup("1980-1989", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(1980, 01, 01), true), new SolrDate(new DateTime(1989, 12, 31), true)), 5, true),
            new PublicationYearGroup("<1980", new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, null, new SolrDate(new DateTime(1979, 12, 31), true)), 6, true)
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the group by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns group</returns>
        public static PublicationYearGroup GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            name = name.Replace(CustomNavigations.PublicationYearGroup + "$", string.Empty);
            return Groups.Where(g => string.Equals(g.Name, name, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <returns>
        /// Returns facets
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SolrJsonFacet> GetFacets()
        {
            return Groups.Where(x => x.IncludeInFacet).Select(g => new SolrJsonFacet(GetKey(g.Name), JsonFacetType.Query) { QueryFacetParameters = new JsonQueryFacetParameters(g.Filter) }).ToList();
        }

        /// <summary>
        /// Determines whether the specified field name is publication year group.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <returns>Returns true if PublicationYearGroup; otherwise false.</returns>
        public static bool IsPublicationYearGroup(string fieldName)
        {
            return !string.IsNullOrWhiteSpace(fieldName) && (string.Equals(fieldName, CustomNavigations.PublicationYearGroup, StringComparison.Ordinal) || fieldName.StartsWith(string.Format(CultureInfo.InvariantCulture, "{0}$", CustomNavigations.PublicationYearGroup), StringComparison.Ordinal));
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns key
        /// </returns>
        private static string GetKey(string name)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}${1}", CustomNavigations.PublicationYearGroup, name);
        }

        #endregion
    }
}
