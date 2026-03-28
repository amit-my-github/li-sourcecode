using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Advance search date filter field mapper class
    /// </summary>
    public static class AdvanceSearchDateFilterFieldMapper
    {
        #region Member variables

        /// <summary>
        /// The mapping
        /// </summary>
        private static readonly Dictionary<string, string> Mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {AdvanceSearchDateFilter.PublicationDate, SearchIndex.DatePublication},
            {AdvanceSearchDateFilter.EnactmentDate, SearchIndex.DateEnactment},
            {AdvanceSearchDateFilter.DateAdded, SearchIndex.DateAdd}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the mapping.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns mapped solr field</returns>
        public static string GetMapping(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && Mapping.ContainsKey(value) ? Mapping[value] : string.Empty;
        }

        #endregion
    }
}
