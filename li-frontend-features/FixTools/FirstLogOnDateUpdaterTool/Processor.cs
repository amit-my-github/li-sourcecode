using FirstLogOnDateUpdaterTool.Logging;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using ApplicationSetting = FirstLogOnDateUpdaterTool.Configuration.ApplicationSetting;

namespace FirstLogOnDateUpdaterTool
{
    /// <summary>
    /// Processor class
    /// </summary>
    public class Processor : IProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The application usage log provider
        /// </summary>
        private readonly IApplicationUsageLogProvider _applicationUsageLogProvider;

        /// <summary>
        /// The maximum user identifier limit
        /// </summary>
        private const int BatchSize = 50;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="applicationUsageLogProvider">The application usage log provider.</param>
        public Processor(ILogger logger, IApplicationUsageLogProvider applicationUsageLogProvider)
        {
            _logger = logger;
            _applicationUsageLogProvider = applicationUsageLogProvider;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process()
        {
            var timer = Stopwatch.StartNew();
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData {Message = "Update first logon date process is started."});
                var userDetails = GetUserDetails();
                if (userDetails.HasData())
                {
                    _logger.Info(new LogData {Message = $"Total: [{userDetails.Tables[0].Rows.Count}] users found."});
                    var userIds = userDetails.Tables[0].AsEnumerable().Select(dr => dr.Field<int>("UserID")).ToList();
                    if (userIds.Count > 0)
                    {
                        var usersNotFound = 0;
                        if (userIds.Count > BatchSize)
                        {
                            var x = 0;
                            var numberOfLists = userIds.Count / BatchSize;
                            for (var i = 0; i <= numberOfLists; i++)
                            {
                                var users = userIds.Skip(i * BatchSize).Take(BatchSize).ToList();
                                x += users.Count;
                                usersNotFound += ProcessFirstLogOnDate(users);
                                _logger.Info(new LogData { Message = $"Out of [{userIds.Count}], process has been completed for [{x}] users" });
                            }
                            _logger.Info(new LogData { Message = $"Total: [{usersNotFound}] users are not updated, as first logon data not found in Solr." });
                        }
                        else
                        {
                            usersNotFound = ProcessFirstLogOnDate(userIds);
                            _logger.Info(new LogData { Message = $"Total: [{usersNotFound}] users are not updated, as first logon data not found in Solr." });
                        }
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No user found to update first logon date." });
                }
                _logger.Info(new LogData { Message = "First logon date update process is completed." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                _logger.Info(new LogData { Message = $"Total Time Elapsed: {timer.ElapsedMilliseconds}" });
            }
        }

        /// <summary>
        /// Users first log on detail.
        /// </summary>
        /// <param name="users">The users.</param>
        /// <returns>
        /// Returns users count
        /// </returns>
        private int ProcessFirstLogOnDate(ICollection<int> users)
        {
            var usersFirstLogOnDetail = new List<UserFirstLogOnDetails>();
            var usersNotFound = new List<int>();
            if (users.Count > 0)
            {
                try
                {
                    var usersFirstLogOnData = _applicationUsageLogProvider.Provide(users);
                    if (usersFirstLogOnData != null && usersFirstLogOnData.Count > 0)
                    {
                        usersFirstLogOnDetail.AddRange(usersFirstLogOnData);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Info(new LogData {Message = ex.ToString(), UserId = "Error in users batch: " + string.Join(", ", users)});
                }
            }
            if (usersFirstLogOnDetail.Count > 0)
            {
                usersNotFound.AddRange(users.Where(data => !usersFirstLogOnDetail.AsEnumerable().Select(z => z.UserIds).Contains(data)).Select(a => a).ToList());
                UpdateFirstLogonDate(usersFirstLogOnDetail);
            }
            else
            {
                usersNotFound.AddRange(users);
            }
            if(usersNotFound.Count > 0)
            {
                _logger.Info(new LogData {Message = "Login details not found from Solr and hence skipped the update for users: " + string.Join(", ", usersNotFound)});
            }
            return usersNotFound.Count;
        }

        /// <summary>
        /// Gets the application user details.
        /// </summary>
        /// <returns>
        /// Returns user details
        /// </returns>
        private static DataSet GetUserDetails()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT UserID FROM AppUser WHERE MarkDeleted ='N' AND FirstLogOn IS NULL ORDER BY CompID");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the first logon date.
        /// </summary>
        /// <param name="firstLogOnDetails">The first log on details.</param>
        private void UpdateFirstLogonDate(ICollection<UserFirstLogOnDetails> firstLogOnDetails)
        {
            var sqlQuery = new StringBuilder();
            foreach (var firstLogOnDetail in firstLogOnDetails)
            {
                sqlQuery.Append(string.Format(CultureInfo.InvariantCulture, "UPDATE AppUser SET FirstLogOn = '{0}' WHERE UserID = {1} ", firstLogOnDetail.FirstLogOnDate, firstLogOnDetail.UserIds));
            }
            if(!string.IsNullOrWhiteSpace(sqlQuery.ToString()))
            {
                using (var db = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
                {
                    db.ExecuteNonQuery(sqlQuery.ToString());
                }
                _logger.Info(new LogData { Message = "First logon date is updated for user: " + string.Join(",", firstLogOnDetails.Select(x => x.UserIds)) });
            }
            Thread.Sleep(5);
        }

        #endregion
    }
}
