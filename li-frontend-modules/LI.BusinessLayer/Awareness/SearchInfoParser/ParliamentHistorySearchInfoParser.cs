using LI.BusinessLayer.Awareness.Data;
using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness.SearchInfoParser
{

    /// <summary>
    /// Parliament History Search Info Parser Class
    /// </summary>
    /// <seealso cref="ISearchInfoParser" />
    public class ParliamentHistorySearchInfoParser : BusinessBase, ISearchInfoParser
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
        /// Initializes a new instance of the <see cref="DossierSearchInfoParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ParliamentHistorySearchInfoParser(string subSiteCode)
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
            if (searchInformation == null) return alertPreviewMetaData;
            if (alert != null &&  !string.IsNullOrWhiteSpace(alert.SearchType))
            {
                alertPreviewMetaData.SearchType = alert.SearchType;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.Breadcrumb))
            {
                alertPreviewMetaData.Breadcrumb = searchInformation.Breadcrumb;
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.ParliamentHistoryText))
            {
                alertPreviewMetaData.SearchText = searchInformation.ParliamentHistoryText;
            }
            return alertPreviewMetaData;
        }

        #endregion 
    }

}