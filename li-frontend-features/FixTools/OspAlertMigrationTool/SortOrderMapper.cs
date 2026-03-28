using System;
using System.Collections.Generic;

namespace OspAlertMigrationTool
{
    /// <summary>
    /// Sort order mapper class
    /// </summary>
    public static class SortOrderMapper
    {
        #region Member variables

        /// <summary>
        /// The old sorting mapping
        /// </summary>
        private static readonly Dictionary<string, string> OldSortingMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {"PublicationDate", "PUBLICATION_DATE_DESC"},
            {"EnactmentDate", "ENACTMENT_DATE_DESC"},
            {"PublicationDate asc", "PUBLICATION_DATE_ASC"},
            {"SortNumber asc, PublicationDate desc", "SOURCE_PUBLICATION_DATE_DESC"},
            {"EnactmentDate desc, SortNumber desc", "SOURCE_ENACTMENT_DATE_DESC" },
            {"SortNumber desc, PublicationDate asc", "SOURCE_PUBLICATION_DATE_ASC" },
            {"PublicationDate desc,SearchNumber desc", "PUBLICATION_DATE_DESC"},
            {"PublicationDate desc,SearchNumber", "PUBLICATION_DATE_DESC"},
            {"PublicationDate desc", "PUBLICATION_DATE_DESC"},
            {"EnactmentDate desc", "ENACTMENT_DATE_DESC"},
            {"SortNumber asc,EnactmentDate desc, PublicationDate desc, SearchNumber desc, SearchNumber_2 desc", "CROSS_REFERENCE_SEARCH_DEFAULT" },
            {"SortNumber asc, EnactmentDate desc, PublicationDate desc, SearchNumber desc, SearchNumber_2 desc", "CROSS_REFERENCE_SEARCH_DEFAULT" },
            {"PublicationDate desc, SearchNumber desc, SearchNumber_2 desc", "CROSS_REFERENCE_SEARCH_DEFAULT" },
            {"PublicationDate desc, SearchNumber desc, SearchNumber_2", "CROSS_REFERENCE_SEARCH_DEFAULT" },
            {"RELEVANCE_DESC", "RELEVANCE_DESC"},
            {"PUBLICATION_DATE_DESC", "PUBLICATION_DATE_DESC"},
            {"ENACTMENT_DATE_DESC", "ENACTMENT_DATE_DESC"},
            {"PUBLICATION_DATE_ASC asc", "PUBLICATION_DATE_ASC"},
            {"SOURCE_PUBLICATION_DATE_DESC", "SOURCE_PUBLICATION_DATE_DESC"},
            {"SOURCE_ENACTMENT_DATE_DESC", "SOURCE_ENACTMENT_DATE_DESC" },
            {"SOURCE_PUBLICATION_DATE_ASC", "SOURCE_PUBLICATION_DATE_ASC" },
            {"CROSS_REFERENCE_SEARCH_DEFAULT", "CROSS_REFERENCE_SEARCH_DEFAULT" }
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the mapping for old search.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns sorting order
        /// </returns>
        public static string GetMappingForOldSearch(string value, string searchType)
        {
            return !string.IsNullOrWhiteSpace(value) && OldSortingMapping.ContainsKey(value) ? OldSortingMapping[value] : GetDefault(searchType);
        }

        /// <summary>
        /// Gets the default.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>Returns sorting order</returns>
        private static string GetDefault(string searchType)
        {
            var value = "RELEVANCE_DESC";
            if (string.Equals(searchType, "DocumentBrowserWithBron", StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, "current content", StringComparison.OrdinalIgnoreCase))
            {
                value = "SOURCE_PUBLICATION_DATE_DESC";
            }
            else if (string.Equals(searchType, "ParliamentHistory", StringComparison.OrdinalIgnoreCase))
            {
                value = "CROSS_REFERENCE_SEARCH_DEFAULT";
            }
            return value;
        }

        #endregion
    }
}
