using LI.BusinessLayer.Dossier;
using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert information provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertInformationProvider" />
    public class AlertInformationProvider : BusinessBase, IAlertInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The alert search information parser
        /// </summary>
        private readonly IAlertSearchInformationParser _alertSearchInformationParser;

        /// <summary>
        /// The dossier alert mapping manager
        /// </summary>
        private readonly IDossierAlertMappingManager _dossierAlertMappingManager;

        /// <summary>
        /// The alert replay
        /// </summary>
        private readonly IAlertReplay _alertReplay;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertInformationProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertSearchInformationParser">The alert search information parser.</param>
        /// <param name="dossierAlertMappingManager">The dossier alert mapping manager.</param>
        /// <param name="alertReplay">The alert replay.</param>
        public AlertInformationProvider(string subSiteCode, IAlertSearchInformationParser alertSearchInformationParser, IDossierAlertMappingManager dossierAlertMappingManager, IAlertReplay alertReplay)
        {
            _alertSearchInformationParser = alertSearchInformationParser;
            _dossierAlertMappingManager = dossierAlertMappingManager;
            _alertReplay = alertReplay;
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
            _alertSearchInformationParser.SubSiteCode = subSiteCode;
            _dossierAlertMappingManager.SubSiteCode = subSiteCode;
            _alertReplay.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertSearchInformationParser.UiCultureCode = uiCultureCode;
            _dossierAlertMappingManager.UiCultureCode = uiCultureCode;
            _alertReplay.UiCultureCode = UiCultureCode;
        }

        /// <summary>
        /// Gets the alert search information.
        /// </summary>        
        /// <param name="searchInfo">The search information.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns alert search information
        /// </returns>
        public IDictionary<string, ICollection<string>> GetAlertSearchInformation(string searchInfo, string searchType)
        {
            var searchInformation = new Dictionary<string, ICollection<string>>();
            return !string.IsNullOrWhiteSpace(searchInfo) && !string.IsNullOrWhiteSpace(searchType)
                ? _alertSearchInformationParser.Parse(searchInfo, searchType)
                : searchInformation;
        }

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier alert mapping.
        /// </returns>
        public ICollection<DossierAlertMappingDetails> GetDossierAlertMapping(int alertId, int userId)
        {
            var dossierAlertMappings = new List<DossierAlertMappingDetails>();
            if (alertId > 0 && userId > 0)
            {
                var response = _dossierAlertMappingManager.GetDossierAlertMapping(alertId, userId);
                if (response?.Count > 0)
                {
                    dossierAlertMappings.AddRange(response);
                }
            }
            return dossierAlertMappings;
        }

        /// <summary>
        /// Gets the alert identifier by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns alert identifier associated with view identifier
        /// </returns>
        public int? GetAlertIdByViewId(string viewId)
        {
            int? alertId = null;
            if (!string.IsNullOrWhiteSpace(viewId))
            {
                alertId = _alertReplay.GetAlertIdByViewId(viewId);
            }
            return alertId;
        }

        #endregion
    }
}
