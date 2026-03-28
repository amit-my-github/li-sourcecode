using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.StatisticsAggregator.Ioc;
using LI.StatisticsAggregator.Log;
using LI.StatisticsAggregator.Mapping;
using StructureMap;
using System;
using System.Diagnostics;
using System.Globalization;
using ILogger = LI.StatisticsAggregator.Log.ILogger;

namespace LI.StatisticsAggregator
{
    /// <summary>
    /// Main startup class of application
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public static class Program
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private static ILogger _logManager;

        /// <summary>
        /// The command line argument parser
        /// </summary>
        private static ICommandLineArgument _commandLineArgument;

        /// <summary>
        /// The command line audit trail parser
        /// </summary>
        private static IAuditTrailProcessor _auditTrailProcessor;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private static IBatchJobProvider _batchJobProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public static ILogger LogManager
        {
            get { return _logManager ?? (_logManager = ObjectFactory.GetInstance<ILogger>()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the command line parser.
        /// </summary>
        /// <value>
        /// The command line parser.
        /// </value>
        public static ICommandLineArgument CommandLineArgument
        {
            get { return _commandLineArgument ?? (_commandLineArgument = ObjectFactory.GetInstance<ICommandLineArgument>()); }
            set { _commandLineArgument = value; }
        }

        /// <summary>
        /// Gets or sets the audit trail processor.
        /// </summary>
        /// <value>
        /// The audit trail sender processor.
        /// </value>
        public static IAuditTrailProcessor AuditTrailProcessor
        {
            get { return _auditTrailProcessor ?? (_auditTrailProcessor = ObjectFactory.GetInstance<IAuditTrailProcessor>()); }
            set { _auditTrailProcessor = value; }
        }

        /// <summary>
        /// Gets or sets the batch job provider.
        /// </summary>
        /// <value>
        /// The batch job provider.
        /// </value>
        public static IBatchJobProvider BatchJobProvider
        {
            get { return _batchJobProvider ?? (_batchJobProvider = ObjectFactory.GetInstance<IBatchJobProvider>()); }
            set { _batchJobProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Main method of program.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void Main(string[] args)
        {
            var timer = Stopwatch.StartNew();
            Initialization();
            try
            {
                if (BatchJobProvider.GetStatus(BatchJobCodes.StatisticsAggregationTool))
                {
                    if (!CommandLineArgument.Parser(args))
                    {
                        return;
                    }
                    AuditTrailProcessor.Process();
                }
                else
                {
                    LogManager.Info(new LogData { OtherDetails = @"Batch job is not active." });
                }
                timer.Stop();
            }
            catch (Exception ex)
            {
                LogManager.Error(new LogData { Message = ex.ToString() });
            }

        }

        /// <summary>
        /// Initializations this instance.
        /// </summary>
        private static void Initialization()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);
            AutoMapperConfiguration.Configure();
            DependencyConfiguration.Configure();
            LogManager.InitializeLogging();
        }

        #endregion
    }
}
