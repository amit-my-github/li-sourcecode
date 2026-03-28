using LI.CommonAPI.Extensions;
using LI.Configuration.ApplicationServer;
using System;
using System.Data;
using System.Text.RegularExpressions;

namespace AlertsPowerFilterAnalyzer
{

    /// <summary>
    /// Meta match processor class
    /// </summary>
    public class MetaMatchProcessor : IMetaMatchProcessor
    {
        #region Member variables

        /// <summary>
        /// The meta search
        /// </summary>
        private readonly IMetaSearchConfig _metaSearch;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the FilterMetaMatch class.
        /// </summary>
        /// <param name="metaSearch">The meta search.</param>
        public MetaMatchProcessor(IMetaSearchConfig metaSearch)
        {
            _metaSearch = metaSearch;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Removed the specified search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return filter search text</returns>
        public string Remove(string searchText)
        {
            var filterSearchTerm = searchText.Trim();
            var metaMatch = _metaSearch.GetData("LI");
            if (metaMatch.HasData())
            {
                foreach (DataRow metaMatchItem in metaMatch.Tables["MetaMatch"].Rows)
                {
                    var regExMain = metaMatchItem.Field<string>("MatchRegexp");
                    if (regExMain.IndexOf("\\i", StringComparison.Ordinal) != -1)
                    {
                        regExMain = regExMain.Replace("\\i", string.Empty);
                    }
                    var reg = new Regex(regExMain, RegexOptions.IgnoreCase);
                    if (!string.IsNullOrWhiteSpace(filterSearchTerm))
                    {
                        filterSearchTerm = reg.Replace(filterSearchTerm, string.Empty);
                    }
                }
            }
            return filterSearchTerm;
        }
        
        #endregion

    }
}