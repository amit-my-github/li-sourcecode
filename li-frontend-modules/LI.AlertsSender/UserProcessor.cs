using LI.AlertsSender.Common;
using LI.AlertsSender.Email;
using LI.AlertsSender.Log;
using LI.BusinessLayer.Awareness;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Threading.Tasks;

namespace LI.AlertsSender
{
    /// <summary>
    /// User processor class
    /// </summary>
    public class UserProcessor : IUserProcessor
    {
        #region Member variables
        
        /// <summary>
        /// The alert sender alert provider
        /// </summary>
        private IAlertSenderAlertProvider _alertSenderAlertProvider;

        /// <summary>
        /// The alert provider
        /// </summary>
        private IAlertProvider _alertProvider;

        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The company site access
        /// </summary>
        private ICompanySiteAccess _companySiteAccess;

        /// <summary>
        /// The parallel alert processor
        /// </summary>
        private IAlertProcessor _parallelAlertProcessor;

        /// <summary>
        /// The combined alert process
        /// </summary>
        private ICombinedEmailProcessor _combinedAlertProcess;

        /// <summary>
        /// The _awareness box cleanup
        /// </summary>
        private IAwarenessBoxCleanup _awarenessBoxCleanup;

        /// <summary>
        /// The alert sender user provider
        /// </summary>
        private IAlertSenderUserProvider _alertSenderUserProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert sender alert provider.
        /// </summary>
        /// <value>
        /// The alert sender alert provider.
        /// </value>
        public IAlertSenderAlertProvider AlertSenderAlertProvider
        {
            get { return _alertSenderAlertProvider ?? (_alertSenderAlertProvider = ObjectFactory.GetInstance<IAlertSenderAlertProvider>()); }
            set { _alertSenderAlertProvider = value; }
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
        /// Gets or sets the company site access.
        /// </summary>
        /// <value>
        /// The company site access.
        /// </value>
        public ICompanySiteAccess CompanySiteAccess
        {
            get { return _companySiteAccess ?? (_companySiteAccess = ObjectFactory.GetInstance<ICompanySiteAccess>()); }
            set { _companySiteAccess = value; }
        }

        /// <summary>
        /// Gets or sets the parallel alert processor.
        /// </summary>
        /// <value>
        /// The parallel alert processor.
        /// </value>
        public IAlertProcessor AlertProcessor
        {
            get { return _parallelAlertProcessor ?? ObjectFactory.GetInstance<IAlertProcessor>(); }
            set { _parallelAlertProcessor = value; }
        }

        /// <summary>
        /// Gets or sets the combined alert process.
        /// </summary>
        /// <value>
        /// The combined alert process.
        /// </value>
        public ICombinedEmailProcessor CombinedAlertProcess
        {
            get { return _combinedAlertProcess ?? (_combinedAlertProcess = ObjectFactory.GetInstance<ICombinedEmailProcessor>()); }
            set { _combinedAlertProcess = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box cleanup.
        /// </summary>
        /// <value>
        /// The awareness box cleanup.
        /// </value>
        public IAwarenessBoxCleanup AwarenessBoxCleanup
        {
            get { return _awarenessBoxCleanup ?? (_awarenessBoxCleanup = ObjectFactory.GetInstance<IAwarenessBoxCleanup>()); }
            set { _awarenessBoxCleanup = value; }
        }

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
        
        #endregion

        #region Methods
        
        /// <summary>
        /// Perform user specif process.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        public void Process(int userId, List<int> alertIds)
        {
            try
            {
                Logger.Info(new LogData { Message = @" Processing for user started.", UserId = userId });
                AlertSenderUserProvider.SubSiteCode = GlobalSetting.DefaultSiteCode;
                var userInfo = AlertSenderUserProvider.GetUserDetailsForAlert(userId);
                if (userInfo == null)
                {
                    var status = RemoveByUserId(userId, GlobalSetting.DefaultSiteCode);
                    if (status == HttpStatusCode.OK)
                    {
                        Logger.Info(new LogData { OtherDetails = @"User no more exist - Cleanup operation for AwarenessBox has been performed for user. ", UserId = userId });
                    }
                    return;
                }
                var companySiteCode = CompanySiteAccess.GetSiteAccess(userInfo.CompID, GlobalSetting.DefaultSiteCode);
                AlertSenderUserProvider.SubSiteCode = companySiteCode;
                var isCompanyExist = AlertSenderUserProvider.IsValidCompanyForAlertProcess(userId);
                if (!isCompanyExist)
                {
                    var status = RemoveByUserId(userId, companySiteCode);
                    if (status == HttpStatusCode.OK)
                    {
                        Logger.Info(new LogData { OtherDetails = @" User's company no more exist - Cleanup operation for AwarenessBox has been performed for user. ", UserId = userId });
                    }
                    return;
                }
                var isCombinedPreference = AlertSenderUserProvider.GetUserPreferenceForCombinedEmail(userId);
                AlertSenderAlertProvider.SubSiteCode = companySiteCode;
                var awarenessInfoList = AlertSenderAlertProvider.GetAwarenessIds(userId, alertIds);
                if (awarenessInfoList.HasItem())
                {
                    AlertProvider.SubSiteCode = companySiteCode;
                    var alertItems = AlertProvider.GetAlerts(awarenessInfoList);
                    if (alertItems.HasData())
                    {
                        if (isCombinedPreference)
                        {
                            DoCombinedAlertProcess(userInfo, userId, alertItems);
                        }
                        else
                        {
                            Parallel.ForEach(alertItems.Tables[0].AsEnumerable(), new ParallelOptions { MaxDegreeOfParallelism = AlertsSenderConfiguration.MaxDegreeOfParallelismForAlert }, drAlert => AlertProcessor.ProcessAlert(false, userInfo, drAlert));
                        }
                    }
                    else
                    {
                        Logger.Info(new LogData { OtherDetails = @" No alert found for user..", UserId = userId });
                    }
                }
                else
                {
                    Logger.Info(new LogData { OtherDetails = @" No alert found for user..", UserId = userId });
                }
                Logger.Info(new LogData { Message = @" Processing for user completed.", UserId = userId });
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { OtherDetails = ex.ToString() });
            }
        }

        /// <summary>
        /// Removes the by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        private HttpStatusCode RemoveByUserId(int userId, string subSiteCode)
        {
            AwarenessBoxCleanup.SubSiteCode = subSiteCode;
            return AwarenessBoxCleanup.RemoveByUserId(userId);
        }

        /// <summary>
        /// Do the combined alert process.
        /// </summary>
        /// <param name="userInfo">The user information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertDs">The alert ds.</param>
        private void DoCombinedAlertProcess(AppUserDTO userInfo, int userId, DataSet alertDs)
        {
            var combinedAlertDetails = new List<CombinedAlertInfo>();
            var sync = new object();
            Parallel.ForEach(alertDs.Tables[0].AsEnumerable(), new ParallelOptions { MaxDegreeOfParallelism = AlertsSenderConfiguration.MaxDegreeOfParallelismForAlert }, drAlert =>
                {
                    var combinedAlertInfo = AlertProcessor.ProcessAlert(true, userInfo, drAlert);
                    if (!combinedAlertInfo.HasItem()) return;
                    lock (sync)
                    {
                        combinedAlertDetails.AddRange(combinedAlertInfo);
                    }
                });

            if (combinedAlertDetails.HasItem())
            {
                Logger.Info(new LogData { OtherDetails = @" Alert processing started for combined alerts ", UserId = userId });
                CombinedAlertProcess.ProcessCombinedAlert(userId, combinedAlertDetails);
                Logger.Info(new LogData { OtherDetails = @" Alert processing completed for combined alerts ", UserId = userId });
            }
            else
            {
                Logger.Info(new LogData { OtherDetails = @" No alerts found for combined alerts processing  ", UserId = userId });
            }
        }

        #endregion
    }
}