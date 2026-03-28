using RollOutRevisedAlertMechanism.Configuration;
using RollOutRevisedAlertMechanism.Logging;
using RollOutRevisedAlertMechanism.Support;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RollOutRevisedAlertMechanism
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
        /// The awareness box data provider
        /// </summary>
        private readonly IAwarenessBoxDataProvider _awarenessBoxDataProvider;

        /// <summary>
        /// The migrate awareness box documents
        /// </summary>
        private readonly IMigrateAwarenessBoxDocuments _migrateAwarenessBoxDocuments;

        /// <summary>
        /// The total users
        /// </summary>
        private long _totalUsers;

        /// <summary>
        /// The total users processed
        /// </summary>
        private long _totalUsersProcessed;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="awarenessBoxDataProvider">The awareness box data provider.</param>
        /// <param name="migrateAwarenessBoxDocuments">The migrate awareness box documents.</param>
        public Processor(ILogger logger, IAwarenessBoxDataProvider awarenessBoxDataProvider, IMigrateAwarenessBoxDocuments migrateAwarenessBoxDocuments)
        {
            _logger = logger;
            _awarenessBoxDataProvider = awarenessBoxDataProvider;
            _migrateAwarenessBoxDocuments = migrateAwarenessBoxDocuments;
            _totalUsers = 0;
            _totalUsersProcessed = 0;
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
                _logger.Info(new LogData {Message = "Roll-out revised mechanism process start."});
                var userIds = _awarenessBoxDataProvider.GetUserIds();
                if (userIds != null && userIds.Count > 0)
                {
                    _totalUsers = userIds.Count;
                    var maxDegreeOfParallelism = ApplicationSetting.MaxDegreeOfParallelismForUser;
                    Parallel.ForEach(userIds, new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism == 0 ? -1 : maxDegreeOfParallelism }, ProcessUserDocuments);
                    _migrateAwarenessBoxDocuments.PerformSolrCommit();
                }
                _logger.Info(new LogData {Message = "Roll-out revised mechanism process complete."});
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Processes the user documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void ProcessUserDocuments(int userId)
        {
            _logger.Info(new LogData { Message = "Roll-out revised mechanism process start for user.", UserId = userId });
            var unsentDocuments = _awarenessBoxDataProvider.GetUnsentAwarenessBoxDocuments(userId);
            if (unsentDocuments.Count > 0)
            {
                _migrateAwarenessBoxDocuments.Migrate(unsentDocuments, userId);
                unsentDocuments.Clear();
            }
            else
            {
                _logger.Info(new LogData { Message = "Unsent document not found in Awareness box.", UserId = userId});
            }
            _logger.Info(new LogData { Message = "Roll-out revised mechanism process complete for user.", UserId = userId });
            Interlocked.Increment(ref _totalUsersProcessed);
            _logger.Info(new LogData {Message = $"Overall {Interlocked.Read(ref _totalUsersProcessed)} user(s) /{_totalUsers} user(s) = {Interlocked.Read(ref _totalUsersProcessed) * 100 / _totalUsers}% revised mechanism roll-out process complete."});
        }

        #endregion

    }
}
