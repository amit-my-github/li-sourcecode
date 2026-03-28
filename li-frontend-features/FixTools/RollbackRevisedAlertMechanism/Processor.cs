using RollbackRevisedAlertMechanism.Configuration;
using RollbackRevisedAlertMechanism.Data;
using RollbackRevisedAlertMechanism.Logging;
using RollbackRevisedAlertMechanism.Support;
using System;
using System.Collections.Generic;
using System.Data;

namespace RollbackRevisedAlertMechanism
{
    /// <summary>
    /// Processor class
    /// </summary>
    /// <seealso cref="IProcessor" />
    public class Processor : IProcessor
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The migrate awareness box documents
        /// </summary>
        private readonly IMigrateAwarenessBoxDocuments _migrateAwarenessBoxDocuments;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="migrateAwarenessBoxDocuments">The migrate awareness box documents.</param>
        public Processor(ILogger logger, IMigrateAwarenessBoxDocuments migrateAwarenessBoxDocuments)
        {
            _logger = logger;
            _migrateAwarenessBoxDocuments = migrateAwarenessBoxDocuments;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        public void Process()
        {
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Revised alert mechanism rollback process start." });
                var awarenessSentItems = GetAwarenessSentItems();
                if (awarenessSentItems.Count > 0)
                {
                   _migrateAwarenessBoxDocuments.Migrate(awarenessSentItems);
                }
                else
                {
                    _logger.Warning(new LogData { Message = "Awareness Sent items not found." });
                }
                _logger.Info(new LogData { Message = "Revised alert mechanism rollback process complete." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Gets the awareness sent items.
        /// </summary>
        /// <returns>
        /// Returns awareness sent items
        /// </returns>
        private ICollection<AwarenessSent> GetAwarenessSentItems()
        {
            var awarenessSentItems = new List<AwarenessSent>();
            var data = GetAwarenessSentData();
            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null && data.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in data.Tables[0].Rows)
                {
                    awarenessSentItems.Add(new AwarenessSent
                    {
                        UserId = row.Field<int>("UserId"),
                        AlertId = row.Field<int>("AlertId"),
                        Source = row.Field<string>("Source"),
                        ViewId = row.Field<string>("ViewId"),
                        TimeSent = row.Field<DateTime?>("TimeSent")
                    });
                }
                _logger.Info(new LogData { Message = $"{awarenessSentItems.Count} view identifiers found for revised alert mechanism rollback precess." });
            }
            else
            {
                _logger.Info(new LogData{Message = "No  view identifier found for revised alert mechanism rollback precess." });
            }
            return awarenessSentItems;
        }

        /// <summary>
        /// Gets the awareness sent data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetAwarenessSentData()
        {
            const string query = "SELECT UserId, AlertId, Source, ViewId, TimeSent FROM AwarenessSent";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(query);
            }
        }

        #endregion

    }
}
