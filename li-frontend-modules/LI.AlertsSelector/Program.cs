using LI.AlertsSelector.Ioc;
using LI.AlertsSelector.Log;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using StructureMap;
using System;
using System.Globalization;
using ILogger = LI.AlertsSelector.Log.ILogger;

namespace LI.AlertsSelector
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
        /// The command line parser
        /// </summary>
        private static ICommandLineManager _commandLineParser;

        /// <summary>
        /// The _alert manager
        /// </summary>
        private static IAlertManager _alertManager;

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
        public static ICommandLineManager CommandLineParser
        {
            get { return _commandLineParser ?? (_commandLineParser = ObjectFactory.GetInstance<ICommandLineManager>()); }
            set { _commandLineParser = value; }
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

        /// <summary>
        /// Gets or sets the alert manager.
        /// </summary>
        /// <value>
        /// The alert manager.
        /// </value>
        public static IAlertManager AlertManager
        {
            get { return _alertManager ?? (_alertManager = ObjectFactory.GetInstance<IAlertManager>()); }
            set { _alertManager = value; }
        }

        #endregion

        #region Main

        /// <summary>
        /// Main method of program.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void Main(string[] args)
        {
            Initialization();
            try
            {
                if (BatchJobProvider.GetStatus(BatchJobCodes.AlertSelector))
                {
                    if (!CommandLineParser.Parser(args))
                    {
                        return;
                    }
                    AlertManager.Process(CommandLineParser.AlertIds, CommandLineParser.UserIds, CommandLineParser.LastCheckDate, CommandLineParser.Intraday);
                }
                else
                {
                    LogManager.Info(new LogData { OtherDetails = @"Batch job is not active." });
                }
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
            Mapping.AutoMapperConfiguration.Configure();
            DependencyConfiguration.Configure();
            LogManager.InitializeLogging();
        }

        #endregion

    }
}

