using AutoMapper;
using LI.AlertsSender.Common;
using LI.AlertsSender.Eligibility;
using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using LI.BusinessLayer.Dossier;
using LI.Data.Entity.DTO;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Alert = LI.Model.BusinessModel.Awareness.Alert;

namespace LI.AlertsSender
{
    /// <summary>
    /// Process alert class
    /// </summary>
    public class AlertProcessor : IAlertProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The alert eligibility
        /// </summary>
        private IAlertEligibility _alertEligibility;

        /// <summary>
        /// The search factory
        /// </summary>
        private ISearchFactory _searchFactory;

        /// <summary>
        /// The dossier collection handler
        /// </summary>
        private IDossierCollectionHandler _dossierCollectionHandler;

        #endregion

        #region Properties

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
        /// Gets or sets the alert eligibility.
        /// </summary>
        /// <value>
        /// The alert eligibility.
        /// </value>
        public IAlertEligibility AlertEligibility
        {
            get { return _alertEligibility ?? (_alertEligibility = ObjectFactory.GetInstance<IAlertEligibility>()); }
            set { _alertEligibility = value; }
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
        /// Gets or sets the dossier collection handler.
        /// </summary>
        /// <value>
        /// The dossier collection handler.
        /// </value>
        public IDossierCollectionHandler DossierCollectionHandler
        {
            get { return _dossierCollectionHandler ?? (_dossierCollectionHandler = ObjectFactory.GetInstance<IDossierCollectionHandler>()); }
            set { _dossierCollectionHandler = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the alert.
        /// </summary>
        /// <param name="isCombined">if set to <c>true</c> [is combined].</param>
        /// <param name="userInfo">The user information.</param>
        /// <param name="alert">The alert.</param>
        /// <returns>
        /// Returns combined alert info
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SearchType")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SearchInfo")]
        public ICollection<CombinedAlertInfo> ProcessAlert(bool isCombined, AppUserDTO userInfo, DataRow alert)
        {
            var combinedAlertInfo = new List<CombinedAlertInfo>();
            try
            {
                if (string.IsNullOrWhiteSpace(alert["SearchType"].ToString()) || string.IsNullOrWhiteSpace(alert["SearchInfo"].ToString()))
                {
                    Logger.Warning(new LogData { Message = @" Required fields [SearchType,SearchInfo] have no data.", AlertId = Convert.ToInt32(alert["ID"].ToString(), CultureInfo.InvariantCulture), AlertName = alert["Name"].ToString() });
                }
                else
                {
                    var alertInfo = Mapper.Map<DataRow, Alert>(alert);
                    Logger.Info(new LogData { Message = @" Alert processing started. [Combined]=" + isCombined, AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, UserEmailAddress = userInfo.Email, UserId = userInfo.UserID, SearchType = alertInfo.SearchType });
                    if (IsAlertEligibleForProcessing(userInfo, alertInfo))
                    {
                        combinedAlertInfo = InitiateSearch(isCombined, userInfo, alertInfo);
                    }
                    Logger.Info(new LogData { Message = @" Alert processing completed. [Combined]=" + isCombined, AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, UserEmailAddress = userInfo.Email, UserId = userInfo.UserID, SearchType = alertInfo.SearchType });
                }
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString(), AlertId = Convert.ToInt32(alert["ID"].ToString(), CultureInfo.InvariantCulture), AlertName = alert["Name"].ToString() });
            }
            return combinedAlertInfo;
        }

        /// <summary>
        /// Determines whether the specified alert is alert eligible for processing.
        /// </summary>
        /// <param name="userInfo">The user information.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>Returns true if eligible; otherwise false.</returns>
        private bool IsAlertEligibleForProcessing(AppUserDTO userInfo, Alert alertInfo)
        {
            return AlertEligibility.IsAlertEligible(alertInfo, userInfo, DateTime.Now);
        }

        /// <summary>
        /// Initiates the search.
        /// </summary>
        /// <param name="isCombined">if set to <c>true</c> then combined.</param>
        /// <param name="userInfo">The user information.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns combined alert info
        /// </returns>
        private List<CombinedAlertInfo> InitiateSearch(bool isCombined, AppUserDTO userInfo, Alert alertInfo)
        {
            var isCollection = false;
            string searchType = alertInfo.SearchType;
            DossierCollectionHandler.SubSiteCode = alertInfo.SiteCode;
            if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.Dossier) && alertInfo.SearchInfo != null && alertInfo.SearchInfo.DossierId > 0 && DossierCollectionHandler.IsDossierCollectionType(alertInfo.SearchInfo.DossierId))
            {
                searchType = Core.Common.Constants.SearchType.Collection;
                isCollection = true;
            }
            var search = SearchFactory.GetManager(searchType);
            if (search == null) return new List<CombinedAlertInfo>();
            search.AlertInfo = alertInfo;
            search.UserInfo = userInfo;
            search.IsCombined = isCombined;
            search.IsCollection = isCollection;
            search.IsCollectionHasCatalogDocument = isCollection && _dossierCollectionHandler.HasCatalogDocument(alertInfo.SearchInfo.DossierId);
            return search.ProcessSearch();
        }

        #endregion
    }
}