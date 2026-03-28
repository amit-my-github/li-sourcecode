using LI.AwarenessBoxCleaner.Log;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using StructureMap;
using System;

namespace LI.AwarenessBoxCleaner
{
    /// <summary>
    /// Awareness box cleaner processor class
    /// </summary>
    /// <seealso cref="IAwarenessBoxCleanerProcessor" />
    public class AwarenessBoxCleanerProcessor : IAwarenessBoxCleanerProcessor
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The awareness box cleaner
        /// </summary>
        private IAwarenessBoxCleaner _awarenessBoxCleaner;

        /// <summary>
        /// The awareness sent cleaner
        /// </summary>
        private IAwarenessSentCleaner _awarenessSentCleaner;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessBoxCleanerProcessor"/> class.
        /// </summary>
        public AwarenessBoxCleanerProcessor()
        {
            WaitingPeriod = ConfigurationParameter.WaitingPeriodImportStatus;
        }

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
            get => _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>());
            set => _logger = value;
        }

        /// <summary>
        /// Gets or sets the awareness box cleaner.
        /// </summary>
        /// <value>
        /// The awareness box cleaner.
        /// </value>
        public IAwarenessBoxCleaner AwarenessBoxCleaner
        {
            get => _awarenessBoxCleaner ?? (_awarenessBoxCleaner = ObjectFactory.GetInstance<IAwarenessBoxCleaner>());
            set => _awarenessBoxCleaner = value;
        }

        /// <summary>
        /// Gets or sets the awareness sent cleaner.
        /// </summary>
        /// <value>
        /// The awareness sent cleaner.
        /// </value>
        public IAwarenessSentCleaner AwarenessSentCleaner
        {
            get => _awarenessSentCleaner ?? (_awarenessSentCleaner = ObjectFactory.GetInstance<IAwarenessSentCleaner>());
            set => _awarenessSentCleaner = value;
        }

        /// <summary>
        /// Gets or sets the waiting period.
        /// </summary>
        /// <value>
        /// The waiting period.
        /// </value>
        public int WaitingPeriod { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Cleanup the master awareness box.
        /// </summary>
        public void Cleanup()
        {
            Logger.Info(new LogData { OtherDetails = "LI.AwarenessBoxCleaner process is started." });
            var cleanupDocumentsTillDateTime = DateTime.Today.AddYears(-1);
            var documentsCount = AwarenessBoxCleaner.GetDocumentCount(cleanupDocumentsTillDateTime);
            var success = false;
            if (documentsCount > 0)
            {
                Logger.Info(new LogData { OtherDetails = "AwarenessBox cleanup is started." });
                var deleteStatus = AwarenessBoxCleaner.Delete(cleanupDocumentsTillDateTime);
                if (deleteStatus == System.Net.HttpStatusCode.OK)
                {
                    AwarenessBoxCleaner.Commit();
                    Logger.Info(new LogData { OtherDetails = "Records are deleted from AwarenessBox index successfully." });
                    AwarenessSentCleaner.CleanUpRecord(cleanupDocumentsTillDateTime);
                    Logger.Info(new LogData { OtherDetails = "Records are deleted from AwarenessSent database table successfully." });
                    success = true;
                }
                else
                {
                    Logger.Warning(new LogData { OtherDetails = "Delete operation is failed." });
                }
            }
            else
            {
                Logger.Info(new LogData { OtherDetails = "There is no document for cleanup." });
                success = true;
            }
            var mailStatus = AwarenessBoxCleaner.SendReportMail(documentsCount, success);
            if (mailStatus)
            {
                Logger.Info(new LogData { OtherDetails = "Report mail is sent successfully." });
            }
            else
            {
                Logger.Warning(new LogData { OtherDetails = "Unable to send report mail." });
            }
            Logger.Info(new LogData { OtherDetails = "LI.AwarenessBoxCleaner process is completed." });
        }

        #endregion
    }
}