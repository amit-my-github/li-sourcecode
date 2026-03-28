using AlertsPowerFilterAnalyzer.Log;
using LI.Common.General;
using LI.CommonAPI.Extensions;
using LI.DataAccess;
using StructureMap;
using System;
using System.Data;
using System.Threading.Tasks;

namespace AlertsPowerFilterAnalyzer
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
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Processor class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public void Process(string[] args)
        {
            if (!_commandLineParser.Parse(args))
            {
                return;
            }
            var alerts = GetAllAlerts();
            var maxDegreeOfParallelism = Convert.ToInt16(Configuration.ApplicationSetting.MaxDegreeOfParallelism);
            if (alerts.HasData())
            {
                Parallel.ForEach(alerts.Tables[0].AsEnumerable(), new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism == 0 ? -1 : maxDegreeOfParallelism }, drAlert =>
                    {
                        var analyze = ObjectFactory.GetInstance<ISearchTextAnalyzer>();
                        analyze.Execute(drAlert, CommandLineData.IsMigrateAlert);
                    });
            }
            else
            {
                _logger.Warning(new LogData { Message = "No alert found for analysis." });
            }
        }

        /// <summary>
        /// Gets all alerts.
        /// </summary>
        /// <returns>
        /// Returns alert result set 
        /// </returns>
        private DataSet GetAllAlerts()
        {
            var sql = "Select  Alert.Id, Alert.Name, isnull(SearchInfo,'<all><searchtext></searchtext></all>') as SearchInfo,Alert.FilterQueries , Alert.SearchType, isnull( Alert.SendNotification,1) as SendNotification, Alert.UserId, Appuser.FullName, Company.Name As CompanyName ";
            sql += "From  Alert Inner Join Appuser On Appuser.UserId = Alert.Userid Inner Join Company On Company.CompId = AppUser.Compid ";
            sql += "Where  Appuser.Markdeleted <> 'y' And Company.Markdeleted <> 'y' And Alert.Markdeleted <> 1 ";
            sql += "And Alert.Searchtype In ('" + SearchTypes.BasicSearch + "','" + SearchTypes.ComprehensiveSearch + "','" + SearchTypes.ParliamentHistory + "' ) Order By Alert.Id  ";
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                return db.ExecuteDataSet(sql);
            }
        }

       

      
        #endregion

    }
}

