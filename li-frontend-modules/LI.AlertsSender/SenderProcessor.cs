using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.Core.Extensions;
using StructureMap;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.AlertsSender
{
    /// <summary>
    /// Sender processor class
    /// </summary>
    public class SenderProcessor : ISenderProcessor
    {
        #region Member variables

        /// <summary>
        /// The alert sender user provider
        /// </summary>
        private IAlertSenderUserProvider _alertSenderUserProvider;

        /// <summary>
        /// The _sub site information
        /// </summary>
        private ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The _user process
        /// </summary>
        private IUserProcessor _userProcess;

        /// <summary>
        /// The awareness box manager
        /// </summary>
        private IAwarenessBoxManager _awarenessBoxManager;
        
        /// <summary>
        /// The feature access provider
        /// </summary>
        private IFeatureAccessProvider _featureAccessProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert sender user provider.
        /// </summary>
        /// <value>
        /// The alert sender user provider.
        /// </value>
        public IAlertSenderUserProvider AlertSenderUserProvider
        {
            get { return _alertSenderUserProvider ?? (_alertSenderUserProvider = ObjectFactory.GetInstance<IAlertSenderUserProvider>()); }
            set { _alertSenderUserProvider = value; }
        }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ISubSiteInformation SubSiteInformation
        {
            get { return _subSiteInformation ?? (_subSiteInformation = ObjectFactory.GetInstance<SubSiteInformation>()); }
            set { _subSiteInformation = value; }
        }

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
        /// Gets or sets the user processor.
        /// </summary>
        /// <value>
        /// The user processor.
        /// </value>
        public IUserProcessor UserProcessor
        {
            get { return _userProcess ?? ObjectFactory.GetInstance<IUserProcessor>(); }
            set { _userProcess = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box manager.
        /// </summary>
        /// <value>
        /// The awareness box manager.
        /// </value>
        public IAwarenessBoxManager AwarenessBoxManager
        {
            get { return _awarenessBoxManager ?? (_awarenessBoxManager = ObjectFactory.GetInstance<IAwarenessBoxManager>()); }
            set { _awarenessBoxManager = value; }
        }

        /// <summary>
        /// Gets or sets the feature access provider.
        /// </summary>
        /// <value>
        /// The feature access provider.
        /// </value>
        public IFeatureAccessProvider FeatureAccessProvider
        {
            get { return _featureAccessProvider ?? (_featureAccessProvider = ObjectFactory.GetInstance<IFeatureAccessProvider>()); }
            set { _featureAccessProvider = value; }
        }
        
        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified alert ids.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        public void InitiateProcess(List<int> alertIds, List<int> userIds)
        {
            GlobalSetting.DefaultSiteCode = SubSiteInformation.GetDefaultSite().Code;
            GlobalSetting.SubSites = SubSiteInformation.GetAllSubSites();
            AlertSenderUserProvider.SubSiteCode = GlobalSetting.DefaultSiteCode;
            FeatureAccessProvider.SubSiteCode = GlobalSetting.DefaultSiteCode;
            var users = AlertSenderUserProvider.GetUserIds(userIds, alertIds);
            if (users.HasItem())
            {
                Parallel.ForEach(users, new ParallelOptions { MaxDegreeOfParallelism = AlertsSenderConfiguration.MaxDegreeOfParallelismForUser }, userId => UserProcessor.Process(userId, alertIds));
                SolrCommit();
            }
            else
            {
                Logger.Info(new LogData { OtherDetails = @" No alert pending for processing" });
            }
        }
        
        /// <summary>
        /// Solr the commit.
        /// </summary>
        private void SolrCommit()
        {
            AwarenessBoxManager.SubSiteCode = GlobalSetting.DefaultSiteCode;
            AwarenessBoxManager.Commit();
            Logger.Info(new LogData { OtherDetails = @" Solr commit done.." });
        }


        #endregion
    }
}