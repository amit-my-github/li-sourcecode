using LI.AlertsSender.Log;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using ILogger = LI.AlertsSender.Log.ILogger;

namespace LI.AlertsSender
{
    /// <summary>
    /// Initialize application class
    /// </summary>
    [SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    [ExcludeFromCodeCoverage]
    public static class InitApp
    {
        #region Member variables

        /// <summary>
        /// The _log manager
        /// </summary>
        private static ILogger _logger;

        /// <summary>
        /// The _command line parser
        /// </summary>
        private static ICommandLineParser _commandLineParser;

        /// <summary>
        /// The _sender process
        /// </summary>
        private static ISenderProcessor _senderProcess;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private static IBatchJobProvider _batchJobProvider;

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
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the command line parser.
        /// </summary>
        /// <value>
        /// The command line parser.
        /// </value>
        public static ICommandLineParser CommandLineParser
        {
            get { return _commandLineParser ?? (_commandLineParser = ObjectFactory.GetInstance<ICommandLineParser>()); }
            set { _commandLineParser = value; }
        }

        /// <summary>
        /// Gets or sets the sender processor.
        /// </summary>
        /// <value>
        /// The sender processor.
        /// </value>
        public static ISenderProcessor SenderProcessor
        {
            get { return _senderProcess ?? (_senderProcess = ObjectFactory.GetInstance<ISenderProcessor>()); }
            set { _senderProcess = value; }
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

        #region Main

        /// <summary>
        /// Main method of program.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void Main(string[] args)
        {
            Initilization();
            try
            {
                if (BatchJobProvider.GetStatus(BatchJobCodes.AlertSender))
                {
                    if (!CommandLineParser.Parser(args))
                    {
                        return;
                    }
                    SenderProcessor.InitiateProcess(CommandLineParser.AlertIds, CommandLineParser.UserIds);
                }
                else
                {
                    Logger.Info(new LogData { OtherDetails = @"Batch job is not active." });
                }
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { OtherDetails = ex.ToString() });
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Initilizations this instance.
        /// </summary>
        private static void Initilization()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);
            BusinessLayer.Ioc.ContainerBootstrapper.Initialize();
            Ioc.ContainerBootstrapper.Initialize();
            BusinessLayer.Mapping.AutoMapperConfiguration.Configure();
            Logger.InitializeLogging();
        }

        #endregion
    }
}