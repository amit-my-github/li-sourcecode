using LibraryCollectionAccessInserterTool.Ioc;
using LibraryCollectionAccessInserterTool.Logging;
using StructureMap;
using System;
using System.Diagnostics;
using System.Globalization;

namespace LibraryCollectionAccessInserterTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private static ILogger _logger;

        /// <summary>
        /// The command line parser
        /// </summary>
        private static ICommandLineParser _commandLineParser;

        /// <summary>
        /// The command line validator
        /// </summary>
        private static ICommandLineValidator _commandLineValidator;

        /// <summary>
        /// The processor
        /// </summary>
        private static IProcessor _processor;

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
        /// Gets or sets the command line validator.
        /// </summary>
        /// <value>
        /// The command line validator.
        /// </value>
        public static ICommandLineValidator CommandLineValidator
        {
            get { return _commandLineValidator ?? (_commandLineValidator = ObjectFactory.GetInstance<ICommandLineValidator>()); }
            set { _commandLineValidator = value; }
        }

        /// <summary>
        /// Gets or sets the processor.
        /// </summary>
        /// <value>
        /// The processor.
        /// </value>
        public static IProcessor Processor
        {
            get { return _processor ?? (_processor = ObjectFactory.GetInstance<IProcessor>()); }
            set { _processor = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Method defines an entry point of the application.
        /// </summary>
        static void Main(string[] args)
        {
            var timer = Stopwatch.StartNew();
            try
            {
                Initialization();
                Logger.InitializeLogging();
                if (ValidateUserInput(args))
                {
                    Processor.Process(CommandLineParser.ExcelFilePath);
                }
                timer.Stop();
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                Logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total Time Elapsed:{0}", timer.ElapsedMilliseconds) });

            }
        }

        /// <summary>
        /// Initializations this instance.
        /// </summary>
        private static void Initialization()
        {
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            ContainerBootstrapper.Initialize();
        }

        /// <summary>
        /// Validates the input.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true, if all command line arguments are valid, otherwise false.
        /// </returns>
        private static bool ValidateUserInput(string[] args)
        {
            if (!CommandLineParser.Parse(args))
            {
                return false;
            }
            return CommandLineValidator.Validate(CommandLineParser.ExcelFilePath);
        }

        #endregion
    }
}