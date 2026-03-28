using LI.BusinessLayer.Awareness.Data;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness.SearchInfoParser
{

    /// <summary>
    ///  Current Content Search Info Parser Class
    /// </summary>
    /// <seealso cref="ISearchInfoParser" />
    public class CurrentContentSearchInfoParser : BusinessBase, ISearchInfoParser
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

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentContentSearchInfoParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public CurrentContentSearchInfoParser(string subSiteCode)
        {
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
            var currentContentTitle = new List<string>();
            if (searchInformation == null) return alertPreviewMetaData;
            if (alert != null && !string.IsNullOrWhiteSpace(alert.SearchType))
            {
                alertPreviewMetaData.SearchType = alert.SearchType;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.PublicationId) && !string.IsNullOrWhiteSpace(searchInformation.CurrentContentSources))
            {
                var sources = searchInformation.CurrentContentSources.Split("|".ToCharArray());
                if (sources.Length > 0)
                {
                    currentContentTitle.AddRange(from source in sources where source.IndexOf("(", StringComparison.OrdinalIgnoreCase) > -1 select source.Substring(0, source.LastIndexOf("(", StringComparison.Ordinal) - 1));
                }
            }
            if (currentContentTitle.Count > 0)
            {
                alertPreviewMetaData.Sources.AddRange(currentContentTitle);
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.Breadcrumb))
            {
                alertPreviewMetaData.Breadcrumb = searchInformation.Breadcrumb;
            }
            if (alertPreviewMetaData.Sources.Count > 0 && alert != null && alert.IsSeparateCc && alert.IsSendAlertEmail)
            {
                alertPreviewMetaData.ShowSeparateCcMessage = true;
            }
            return alertPreviewMetaData;
        }

        #endregion 
    }

}