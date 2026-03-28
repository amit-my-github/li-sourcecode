using LI.BusinessLayer.Awareness.Data;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness.SearchInfoParser
{

    /// <summary>
    /// Comprehensive Search Info Parser Class
    /// </summary>
    public class ComprehensiveSearchInfoParser : BusinessBase, ISearchInfoParser
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly ICustomFilterProvider _customFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ComprehensiveSearchInfoParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customFilterProvider">The custom filter provider.</param>
        public ComprehensiveSearchInfoParser(string subSiteCode, ICustomFilterProvider customFilterProvider)
        {
            _customFilterProvider = customFilterProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _customFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the specified search type.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        /// <param name="alert">The alert.</param>
        /// <returns>
        /// Parse and returns alert meta data object based on search criteria
        /// </returns>
        public AlertMetadata Parse(AlertSearchInformation searchInformation, AlertDataRowToObjectModel alert)
        {
            var alertPreviewMetaData = new AlertMetadata();
            if (searchInformation == null) return alertPreviewMetaData;
            if (alert != null && !string.IsNullOrWhiteSpace(alert.SearchType))
            {
                alertPreviewMetaData.SearchType = alert.SearchType;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.Breadcrumb))
            {
                alertPreviewMetaData.Breadcrumb = searchInformation.Breadcrumb;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.ComprehensiveSearchBreadcrumb))
            {
                alertPreviewMetaData.ComprehensiveSearchBreadcrumb = searchInformation.ComprehensiveSearchBreadcrumb;
                alertPreviewMetaData.IsShowMessage = true;
                var filters = _customFilterProvider.GetNavigationFilters(searchInformation.ComprehensiveSearchBreadcrumb, UserId);
                if (filters != null && filters.Count > 0)
                {
                    alertPreviewMetaData.AdvanceFilters.AddRange(filters);
                }
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.AuthorText))
            {
                alertPreviewMetaData.Author = searchInformation.AuthorText;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.SearchText))
            {
                alertPreviewMetaData.SearchText = searchInformation.SearchText;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.NotText))
            {
                alertPreviewMetaData.NotText = searchInformation.NotText;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.TitleText))
            {
                alertPreviewMetaData.TitleText = searchInformation.TitleText;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.IsBooleanWildcard) || !string.IsNullOrWhiteSpace(searchInformation.DateFilterOption) || !string.IsNullOrWhiteSpace(searchInformation.FromDate))
            {
                alertPreviewMetaData.IsShowMessage = true;
            }
            return alertPreviewMetaData;
        }


        #endregion
    }

}