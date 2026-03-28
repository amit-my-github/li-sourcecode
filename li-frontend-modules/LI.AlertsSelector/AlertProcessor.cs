using AutoMapper;
using LI.AlertsSelector.Common;
using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using LI.BusinessLayer.Awareness;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Search;
using StructureMap;
using System;
using System.Data;
using System.Globalization;
using Alert = LI.Model.BusinessModel.Awareness.Alert;

namespace LI.AlertsSelector
{
    /// <summary>
    /// Alert processor class
    /// </summary>
    public class AlertProcessor : IAlertProcessor
    {
        #region Member variables

        /// <summary>
        /// The awareness last send date provider.
        /// </summary>
        private IAwarenessLastSendDateProvider _awarenessLastSendDateProvider;

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The _search factory
        /// </summary>
        private ISearchFactory _searchFactory;

        /// <summary>
        /// The alert selector dossier manager
        /// </summary>
        private IAlertSelectorDossierManager _alertSelectorDossierManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the awareness last send date provider.
        /// </summary>
        /// <value>
        /// The awareness last send date provider.
        /// </value>
        public IAwarenessLastSendDateProvider AwarenessLastSendDateProvider
        {
            get { return _awarenessLastSendDateProvider ?? (_awarenessLastSendDateProvider = ObjectFactory.GetInstance<IAwarenessLastSendDateProvider>()); }
            set { _awarenessLastSendDateProvider = value; }
        }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        /// 
        public Alert AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the search factory.
        /// </summary>
        /// <value>
        /// The search factory.
        /// </value>
        public ISearchFactory SearchFactory
        {
            get { return _searchFactory ?? (_searchFactory = ObjectFactory.GetInstance<ISearchFactory>()); }
            set { _searchFactory = value; }
        }

        /// <summary>
        /// Gets or sets the alert selector dossier manager.
        /// </summary>
        /// <value>
        /// The alert selector dossier manager.
        /// </value>
        public IAlertSelectorDossierManager AlertSelectorDossierManager
        {
            get { return _alertSelectorDossierManager ?? (_alertSelectorDossierManager = ObjectFactory.GetInstance<IAlertSelectorDossierManager>()); }
            set { _alertSelectorDossierManager = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the alert.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="subSiteItem">The sub site item.</param>
        /// <param name="commandLineLastCheckDate">The command line last check date.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public void ProcessAlert(DataRow alert, Model.BusinessModel.SubSite.SubSiteInformation subSiteItem, DateTime? commandLineLastCheckDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(alert["SearchType"].ToString()) || string.IsNullOrWhiteSpace(alert["SearchInfo"].ToString()))
                {
                    Logger.Info(new LogData { Message = @"No data found to proceed for.", AlertId = (int?)Convert.ToInt64(alert["ID"].ToString(), CultureInfo.InvariantCulture), AlertName = alert["Name"].ToString(), UserEmailAddress = alert["Email"].ToString() });
                }
                else
                {
                    AwarenessLastSendDateProvider.SubSiteCode = subSiteItem.Code;
                    AlertSelectorDossierManager.SubSiteCode = subSiteItem.Code;
                    AlertInfo = Mapper.Map<DataRow, Alert>(alert);
                    Logger.Info(new LogData { Message = @"Alert processing started.", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserEmailAddress = AlertInfo.Email, SearchType = AlertInfo.SearchType });
                    var lastCheckDate = GetLastCheckDate(AlertInfo, commandLineLastCheckDate);
                    var searchType = CheckAlertSearchType();
                    var search = SearchFactory.GetManager(searchType);
                    if (search != null)
                    {
                        search.AlertInfo = AlertInfo;
                        search.SubSiteCode = subSiteItem.Code;
                        search.SearchRequest = GetRequest(lastCheckDate);
                        search.Process();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString(), AlertId = (int?)Convert.ToInt64(alert["ID"].ToString(), CultureInfo.InvariantCulture), AlertName = alert["Name"].ToString(), UserEmailAddress = alert["Email"].ToString() });
            }
        }

        /// <summary>
        /// Gets the last check date from command-line argument or last awareness-box document time-checked or date-created.
        /// </summary>
        /// <param name="alertData">The alert data.</param>
        /// <param name="commandLineLastCheckDate">The command line last check date.</param>
        /// <returns>
        /// Return last check date
        /// </returns>
        private DateTime GetLastCheckDate(Alert alertData, DateTime? commandLineLastCheckDate)
        {
            if (commandLineLastCheckDate.HasValue)
            {
                return commandLineLastCheckDate.Value;
            }
            var awBoxLastCheckDate = AwarenessLastSendDateProvider.GetLastCheckDate(alertData.AlertId);
            return awBoxLastCheckDate ?? alertData.DateCreated;
        }

        /// <summary>
        /// Checks the dossier collection.
        /// </summary>
        /// <returns>
        /// Returns alert search type
        /// </returns>
        private string CheckAlertSearchType()
        {
            var searchType = AlertInfo.SearchType;
            if (string.Equals(AlertInfo.SearchType, SearchType.Dossier) && AlertInfo.SearchInfo != null && AlertInfo.SearchInfo.DossierId > 0 && AlertSelectorDossierManager.IsDossierTypeCollection(AlertInfo.SearchInfo.DossierId))
            {
                searchType = SearchType.Collection;
            }
            return searchType;
        }

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>
        /// Returns Search request
        /// </returns>
        private Model.BusinessModel.SearchV2.SearchRequest GetRequest(DateTime lastCheckDate)
        {
            var request = new Model.BusinessModel.SearchV2.SearchRequest
            {
                UserId = AlertInfo.UserId,
                Rows = AlertsSelectorConfiguration.MaxSearchResults,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = AlertInfo.AlertId,
                    LastCheckDate = lastCheckDate
                }
            };
            return request;
        }

        #endregion
    }
}