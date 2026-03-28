using LI.Core.Common.Constants;
using System;

namespace LI.BusinessLayer.Awareness.SearchInfoParser
{
    /// <summary>
    /// Search Info Parser Factory Class.
    /// </summary>
    public class SearchInfoParserFactory : BusinessBase, ISearchInfoParserFactory
    {

        #region Constructors & Finalizers

        /// <summary>
        /// The basic search information parser
        /// </summary>
        private readonly ISearchInfoParser _basicSearchInfoParser;

        /// <summary>
        /// The comprehensive search information parser
        /// </summary>
        private readonly ISearchInfoParser _comprehensiveSearchInfoParser;

        /// <summary>
        /// The dossier search information parser
        /// </summary>
        private readonly ISearchInfoParser _dossierSearchInfoParser;

        /// <summary>
        /// The current content search information parser
        /// </summary>
        private readonly ISearchInfoParser _currentContentSearchInfoParser;

        /// <summary>
        /// The source content search information parser
        /// </summary>
        private readonly ISearchInfoParser _sourceContentSearchInfoParser;

        /// <summary>
        /// The parliament history search information parser
        /// </summary>
        private readonly ISearchInfoParser _parliamentHistorySearchInfoParser;

        /// <summary>
        /// Initializes a new instance of the <see cref="BasicSearchInfoParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="basic">The basic.</param>
        /// <param name="comprehensive">The comprehensive.</param>
        /// <param name="dossier">The dossier.</param>
        /// <param name="current">The current.</param>
        /// <param name="source">The source.</param>
        /// <param name="parliament">The parliament.</param>
        public SearchInfoParserFactory(string subSiteCode, ISearchInfoParser basic, ISearchInfoParser comprehensive, ISearchInfoParser dossier, ISearchInfoParser current, ISearchInfoParser source, ISearchInfoParser parliament)
        {
            _basicSearchInfoParser = basic;
            _comprehensiveSearchInfoParser = comprehensive;
            _dossierSearchInfoParser = dossier;
            _currentContentSearchInfoParser = current;
            _sourceContentSearchInfoParser = source;
            _parliamentHistorySearchInfoParser = parliament;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _basicSearchInfoParser.SubSiteCode = subSiteCode;
            _comprehensiveSearchInfoParser.SubSiteCode = subSiteCode;
            _dossierSearchInfoParser.SubSiteCode = subSiteCode;
            _currentContentSearchInfoParser.SubSiteCode = subSiteCode;
            _sourceContentSearchInfoParser.SubSiteCode = subSiteCode;
            _parliamentHistorySearchInfoParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _basicSearchInfoParser.UiCultureCode = uiCultureCode;
            _comprehensiveSearchInfoParser.UiCultureCode = uiCultureCode;
            _dossierSearchInfoParser.UiCultureCode = uiCultureCode;
            _currentContentSearchInfoParser.UiCultureCode = uiCultureCode;
            _sourceContentSearchInfoParser.UiCultureCode = uiCultureCode;
            _parliamentHistorySearchInfoParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the search information parser.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>Returns name instance of search info parser based on search type</returns>
        public ISearchInfoParser GetSearchInfoParser(string searchType)
        {
            if (string.Equals(searchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase))
            {
                return _comprehensiveSearchInfoParser;
            }
            if (string.Equals(searchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
            {
                return _currentContentSearchInfoParser;
            }
            if (string.Equals(searchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
            {
                return _sourceContentSearchInfoParser;
            }
            if (string.Equals(searchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.Library, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
            {
                return _basicSearchInfoParser;
            }
            if (string.Equals(searchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                return _dossierSearchInfoParser;
            }
            if (string.Equals(searchType, SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
            {
                return _parliamentHistorySearchInfoParser;
            }
            return null;
        }

        #endregion

    }


}