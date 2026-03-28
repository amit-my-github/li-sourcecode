using LI.Data.Entity;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Suggestions test data class
    /// </summary>
    public static class SuggestionsTestData
    {
        #region Properties

        /// <summary>
        /// Gets the recent searches.
        /// </summary>
        /// <value>
        /// The recent searches.
        /// </value>
        public static List<RecentSearch> RecentSearches
        {
            get
            {
                return new List<RecentSearch>
                {
                    new RecentSearch {SearchText = "recht", SearchDate = new DateTime(2015, 08, 01, 00, 00, 00)},
                    new RecentSearch {SearchText = "fiets", SearchDate = new DateTime(2015, 08, 11, 00, 00, 00)},
                    new RecentSearch {SearchText = "ab", SearchDate = new DateTime(2015, 08, 21, 00, 00, 00)},
                    new RecentSearch {SearchText = "hogeraad", SearchDate = new DateTime(2015, 09, 01, 00, 00, 00)},
                    new RecentSearch {SearchText = "india", SearchDate = new DateTime(2015, 09, 11, 00, 00, 00)}
                };
            }
        }

        #endregion
    }
}