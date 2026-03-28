using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using System;

namespace LI.Core.Search
{
    /// <summary>
    /// Document group helper class
    /// </summary>
    public static class DocumentGroupHelper
    {
        #region Methods

        /// <summary>
        /// Parses the group value.
        /// </summary>
        /// <param name="searchFc">The search fc.</param>
        /// <returns>
        /// Returns group data
        /// </returns>
        public static Tuple<string, string> ParseGroupValue(string searchFc)
        {
            var data = new Tuple<string, string>(DocumentGroupType.Book, searchFc);
            if (searchFc.IndexOf("#", StringComparison.Ordinal) > -1)
            {
                var parts = searchFc.Split(new[] { '#' }, StringSplitOptions.None);
                if (parts.Length > 1)
                {
                    data = new Tuple<string, string>(GetGroupType(parts[0]), parts[1]);
                }
            }
            return data;
        }

        /// <summary>
        /// Determines whether the specified filter is group filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>
        ///   <c>true</c> if the specified filter is group filter; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsGroupFilter(string filter)
        {
            return !string.IsNullOrWhiteSpace(filter) && filter.IndexOf(SearchIndex.Search2Fc + ":", StringComparison.Ordinal) > -1;
        }

        /// <summary>
        /// Gets the group.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>
        /// Returns group
        /// </returns>
        public static string GetGroup(string filter)
        {
            var value = string.Empty;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                value = filter.Replace(SearchIndex.Search2Fc + ":", string.Empty);
            }
            return value;
        }

        /// <summary>
        /// Gets the type of the group.
        /// </summary>
        /// <param name="groupName">Name of the group.</param>
        /// <returns>Returns group type</returns>
        private static string GetGroupType(string groupName)
        {
            return string.Equals(groupName, DocumentGroupType.Ecli, StringComparison.OrdinalIgnoreCase)
                ? DocumentGroupType.Ecli
                : DocumentGroupType.Book;
        }

        #endregion
    }
}
