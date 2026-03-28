using LI.BusinessLayer.Performance;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.PerformanceMetricDataCollector.Data;
using LI.PerformanceMetricDataCollector.DataCollector;
using LI.PerformanceMetricDataCollector.Ioc;
using LI.PerformanceMetricDataCollector.Log;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace LI.PerformanceMetricDataCollector
{
    /// <summary>
    /// The main program class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public static class Program
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private static ILogger _logger;

        /// <summary>
        /// The data collector factory
        /// </summary>
        private static IDataCollectorFactory _dataCollectorFactory;
        
        /// <summary>
        /// The batch job provider
        /// </summary>
        private static IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The performance metric provider
        /// </summary>
        private static IPerformanceMetricProvider _performanceMetricProvider;

        /// <summary>
        /// The command line parser
        /// </summary>
        private static ICommandLineParser _commandLineParser;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public static ILogger Logger
        {
            get => _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>());
            set => _logger = value;
        }

        /// <summary>
        /// Gets or sets the data collector factory.
        /// </summary>
        /// <value>
        /// The data collector factory.
        /// </value>
        public static IDataCollectorFactory DataCollectorFactory
        {
            get => _dataCollectorFactory ?? (_dataCollectorFactory = ObjectFactory.GetInstance<IDataCollectorFactory>()); 
            set => _dataCollectorFactory = value;
        }

        /// <summary>
        /// Gets or sets the batch job provider.
        /// </summary>
        /// <value>
        /// The batch job provider.
        /// </value>
        public static IBatchJobProvider BatchJobProvider
        {
            get => _batchJobProvider ?? (_batchJobProvider = ObjectFactory.GetInstance<IBatchJobProvider>());
            set => _batchJobProvider = value;
        }

        /// <summary>
        /// Gets or sets the performance metric provider.
        /// </summary>
        /// <value>
        /// The performance metric provider.
        /// </value>
        public static IPerformanceMetricProvider PerformanceMetricProvider
        {
            get => _performanceMetricProvider ?? (_performanceMetricProvider = ObjectFactory.GetInstance<IPerformanceMetricProvider>());
            set => _performanceMetricProvider = value;
        }

        /// <summary>
        /// Gets or sets the command line parser.
        /// </summary>
        /// <value>
        /// The command line parser.
        /// </value>
        public static ICommandLineParser CommandLineParser
        {
            get => _commandLineParser ?? (_commandLineParser = ObjectFactory.GetInstance<ICommandLineParser>());
            set => _commandLineParser = value;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        public static void Main(string[] args)
        {
            Initialize();
            var isBatchJobActive = BatchJobProvider.GetStatus(BatchJobCodes.PerformanceMetricDataCollector);
            if (isBatchJobActive)
            {
                if (CommandLineParser.Parse(args))
                {
                    var timer = Stopwatch.StartNew();
                    try
                    {
                        if (CommandLineData.TransactionDates == null || CommandLineData.TransactionDates.Count == 0)
                        {
                            CommandLineData.TransactionDates = new List<DateTime>{DateTime.Today.AddDays(-1)};
                        }

                        foreach (var transactionDate in CommandLineData.TransactionDates)
                        {
                            var sources = PerformanceMetricProvider.GetPendingPerformanceMetricSources(transactionDate);
                            if (sources != null && sources.Count > 0)
                            {
                                foreach (var source in sources)
                                {
                                    var dataCollector = DataCollectorFactory.GetDataCollector(source);
                                    if (dataCollector != null)
                                    {
                                        dataCollector.Collect(transactionDate);
                                    }
                                    else
                                    {
                                        Logger.Error(new LogData { Message = "Data collector not found for the source.", Source = source });
                                    }
                                }
                            }
                            else
                            {
                                Logger.Info(new LogData { Message = "Not found any pending performance metric." });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(new LogData { Message = ex.ToString() });
                    }
                    finally
                    {
                        timer.Stop();
                        Logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total time elapsed:{0} milliseconds", timer.ElapsedMilliseconds) });
                    }
                }
            }
            else
            {
                Logger.Info(new LogData {Message = $"Batch job [{BatchJobCodes.PerformanceMetricDataCollector}] is not active."});
            }
        }

        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private static void Initialize()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);
            DependencyConfiguration.Configure();
            Logger.InitializeLogging();
        }
        
        #endregion
        
    }
}
