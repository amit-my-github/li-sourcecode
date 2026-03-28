using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Source;
using LI.Data.Repository.Publisher;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Awareness.SearchInfoParser
{

    /// <summary>
    ///  Source Search Info Parser Class
    /// </summary>
    public class SourceSearchInfoParser : BusinessBase, ISearchInfoParser
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion

        #region Member variables

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierSearchInfoParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        public SourceSearchInfoParser(string subSiteCode, IPublicationTitlesRepository publicationTitlesRepository)
        {
            _publicationTitlesRepository = publicationTitlesRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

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
            _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (alert != null && !string.IsNullOrWhiteSpace(alert.SearchType))
            {
                alertPreviewMetaData.SearchType = alert.SearchType;
            }
            var publicationTitlesIds = AlertSourceSelectionParser.Parser(searchInformation.SourceSelectedNodes);
            if (publicationTitlesIds?.Count > 0)
            {
                var finalIds = publicationTitlesIds.Where(x => !string.IsNullOrWhiteSpace(x) && !string.Equals(x, InternalSource.GroupId, StringComparison.OrdinalIgnoreCase) && x.Trim().IsNumeric()).Select(x => Convert.ToInt32(x.Trim(), CultureInfo.InvariantCulture)).ToList();
                if (finalIds.Count > 0)
                {
                    var publicationTitles = _publicationTitlesRepository.GetPublicationNames(finalIds);
                    if (publicationTitles != null && publicationTitles.Count > 0)
                    {
                        if (alert != null && alert.IsSeparateCc && alert.IsSendAlertEmail)
                        {
                            alertPreviewMetaData.ShowSeparateCcMessage = true;
                        }
                        alertPreviewMetaData.Sources.AddRange(publicationTitles);
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.Breadcrumb))
            {
                alertPreviewMetaData.Breadcrumb = searchInformation.Breadcrumb;
            }
            return alertPreviewMetaData;
        }

        #endregion Methods 
    }

}