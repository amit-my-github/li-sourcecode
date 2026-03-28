using LI.AlertsSelector.Common;
using LI.AlertsSelector.Log;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.SubSite;
using LI.Core.Extensions;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;

namespace LI.AlertsSelector
{
    /// <summary>
    /// Alert manager class
    /// </summary>
    public class AlertManager : IAlertManager
    {
        #region Member variables

        /// <summary>
        /// The config manager
        /// </summary>
        private Configuration.ApplicationServer.IApplicationServerConfig _configManager;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The awareness box manager
        /// </summary>
        private BusinessLayer.Awareness.IAwarenessBoxManager _awarenessBoxManager;

        /// <summary>
        /// The alert provider
        /// </summary>
        private IAlertProvider _alertProvider;

        /// <summary>
        /// The _alert processor
        /// </summary>
        private IAlertProcessor _alertProcessor;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ISubSiteInformation SubSiteInformation
        {
            get { return _subSiteInformation ?? (_subSiteInformation = ObjectFactory.GetInstance<ISubSiteInformation>()); }
            set { _subSiteInformation = value; }
        }

        /// <summary>
        /// Gets or sets the configuration manager.
        /// </summary>
        /// <value>
        /// The configuration manager.
        /// </value>
        public Configuration.ApplicationServer.IApplicationServerConfig ConfigManager
        {
            get { return _configManager ?? (_configManager = ObjectFactory.GetInstance<Configuration.ApplicationServer.IApplicationServerConfig>()); }
            set { _configManager = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box manager.
        /// </summary>
        /// <value>
        /// The awareness box manager.
        /// </value>
        public BusinessLayer.Awareness.IAwarenessBoxManager AwarenessBoxManager
        {
            get { return _awarenessBoxManager ?? (_awarenessBoxManager = ObjectFactory.GetInstance<BusinessLayer.Awareness.IAwarenessBoxManager>()); }
            set { _awarenessBoxManager = value; }
        }

        /// <summary>
        /// Gets or sets the alert processor.
        /// </summary>
        /// <value>
        /// The alert processor.
        /// </value>
        public IAlertProcessor AlertProcessor
        {
            get { return _alertProcessor ?? ObjectFactory.GetInstance<IAlertProcessor>(); }
            set { _alertProcessor = value; }
        }

        /// <summary>
        /// Gets or sets the alert provider.
        /// </summary>
        /// <value>
        /// The alert provider.
        /// </value>
        public IAlertProvider AlertProvider
        {
            get { return _alertProvider ?? (_alertProvider = ObjectFactory.GetInstance<IAlertProvider>()); }
            set { _alertProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get all alerts from db that need to processed.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="commandLineLastCheckDate">The command line last check date.</param>
        /// <param name="isIntradayRun">if set to <c>true</c> is intraday run.</param>
        public void Process(List<int> alertIds, List<int> userIds, DateTime? commandLineLastCheckDate, bool isIntradayRun)
        {
            Logger.Info(new LogData { OtherDetails = @"Processing started" });
            GlobalSetting.DefaultSiteCode = SubSiteInformation.GetDefaultSite().Code;
            var subSites = SubSiteInformation.GetAllSubSites();
            var isPerformCommitInSolr = DoAlertProcessing(alertIds, userIds, commandLineLastCheckDate, subSites, isIntradayRun);
            if (isPerformCommitInSolr)
            {
                PerformSolrCommit();
            }
        }

        /// <summary>
        /// Processes the alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="commandLineLastCheckDate">The command line last check date.</param>
        /// <param name="subSites">The sub sites.</param>
        /// <param name="isIntradayRun">if set to <c>true</c> is intraday run.</param>
        /// <returns>
        /// Return boolean value that determine whether
        /// to perform solr commit or not.
        /// </returns>
        private bool DoAlertProcessing(List<int> alertIds, List<int> userIds, DateTime? commandLineLastCheckDate, ICollection<Model.BusinessModel.SubSite.SubSiteInformation> subSites, bool isIntradayRun)
        {
            var isAllProcessed = false;
            if (subSites.HasItem())
            {
                Logger.Info(new LogData { OtherDetails = @"Execute only intraday alerts = " + isIntradayRun });
                foreach (var siteItem in subSites)
                {
                    Logger.Info(new LogData { OtherDetails = @"Processing started for sub site " + siteItem.Name });
                    using (var alerts = AlertProvider.GetAllAlerts(alertIds, userIds, siteItem.Id, isIntradayRun))
                    {
                        var alertCount = alerts.HasData() ? alerts.Tables[0].Rows.Count : 0;
                        Logger.Info(new LogData { OtherDetails = alertCount.ToString(CultureInfo.InvariantCulture) + @" alert(s) found for processing. [SUB SITE]=" + siteItem.Name });
                        isAllProcessed = true;
                        if (!alerts.HasData()) continue;
                        var loopSafeSiteItem = siteItem;
                        Parallel.ForEach(alerts.Tables[0].AsEnumerable(), new ParallelOptions { MaxDegreeOfParallelism = AlertsSelectorConfiguration.MaxDegreeOfParallelism }, drAlert => AlertProcessor.ProcessAlert(drAlert, loopSafeSiteItem, commandLineLastCheckDate));
                    }
                }
            }
            else
            {
                Logger.Info(new LogData { OtherDetails = @"No sub site found" });
            }
            return isAllProcessed;
        }

        /// <summary>
        /// Performs the final commit to solr,after added newly 
        /// documents to awareness box in solr.
        /// </summary>
        private void PerformSolrCommit()
        {
            AwarenessBoxManager.Commit();
            Logger.Info(new LogData { OtherDetails = @"Solr commit done." });
        }

        #endregion
    }
}