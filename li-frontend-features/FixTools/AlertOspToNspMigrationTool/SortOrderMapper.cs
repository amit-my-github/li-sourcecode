using System;
using System.Collections.Generic;

namespace AlertOspToNspMigrationTool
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
            {"PublicationDate desc,SearchNumber desc", "PUBLICATION_DATE_DESC"},
            {"PublicationDate desc,SearchNumber", "PUBLICATION_DATE_DESC"},
            {"PublicationDate desc", "PUBLICATION_DATE_DESC"},
            {"EnactmentDate desc", "ENACTMENT_DATE_DESC"},
            {"SortNumber asc, PublicationDate desc", "PUBLICATION_DATE_DESC"},
            {"RELEVANCE_DESC", "RELEVANCE_DESC"},
            {"PUBLICATION_DATE_DESC", "PUBLICATION_DATE_DESC"},
            {"ENACTMENT_DATE_DESC", "ENACTMENT_DATE_DESC"},
            {"PUBLICATION_DATE_ASC asc", "PUBLICATION_DATE_ASC"}
        };

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the mapping for old search.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns solr sorting order</returns>
        public static string GetMappingForOldSearch(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && OldSortingMapping.ContainsKey(value) ? OldSortingMapping[value] : "RELEVANCE_DESC";
        }

        #endregion
    }
}
