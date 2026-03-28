using LI.Core.Common.Constants;
using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.loc;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Wrapper;
using StructureMap;
using System;
using System.Diagnostics;
using System.Globalization;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Program Class.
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
        /// The command line parser
        /// </summary>
        private static ICommandLineParser _commandLineParser;

        /// <summary>
        /// The command line validator
        /// </summary>
        private static ICommandLineValidator _commandLineValidator;

        /// <summary>
        /// The library catalog import processor
        /// </summary>
        private static ILibraryCatalogImportProcessor _libraryCatalogImportProcessor;

        /// <summary>
        /// The console wrapper
        /// </summary>
        private static IConsoleWrapper _consoleWrapper;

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
        /// Gets or sets the catalog import processor.
        /// </summary>
        /// <value>
        /// The catalog import processor.
        /// </value>
        public static ILibraryCatalogImportProcessor CatalogImportProcessor
        {
            get { return _libraryCatalogImportProcessor ?? (_libraryCatalogImportProcessor = ObjectFactory.GetInstance<ILibraryCatalogImportProcessor>()); }
            set { _libraryCatalogImportProcessor = value; }
        }

        /// <summary>
        /// Gets or sets the catalog import processor.
        /// </summary>
        /// <value>
        /// The catalog import processor.
        /// </value>
        public static IConsoleWrapper ConsoleWrapper
        {
            get { return _consoleWrapper ?? (_consoleWrapper = ObjectFactory.GetInstance<IConsoleWrapper>()); }
            set { _consoleWrapper = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Wrapper.IConsoleWrapper.WriteLine(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        public static void Main(string[] args)
        {
            var timer = Stopwatch.StartNew();
            try
            {
                Initialize();
                Logger.InitializeLogging();
                if (ValidateUserInput(args))
                {
                    CatalogImportProcessor.Process(CommandLineParser.Mode, CommandLineParser.ImportFilePath, CommandLineParser.ImageLookupPath, CommandLineParser.ImportType, CommandLineParser.PdfLookupPath);
                }

                timer.Stop();
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total Time Elapsed:{0}", timer.ElapsedMilliseconds) });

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
        }

        /// <summary>
        /// Validates the input.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns user choice based on user input. 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Wrapper.IConsoleWrapper.WriteLine(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Wrapper.IConsoleWrapper.Write(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.Write(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        private static bool ValidateUserInput(string[] args)
        {
            if (!CommandLineParser.Parse(args))
            {
                return false;
            }
            if (!CommandLineValidator.Validate(CommandLineParser.CompanyId, CommandLineParser.Mode, CommandLineParser.ImportFilePath, CommandLineParser.ImageLookupPath, CommandLineParser.ImportType, CommandLineParser.PdfLookupPath))
            {
                return false;
            }
            var userConfirmation = MessageConstants.UserConfirmation.Replace("@_@", GlobalSetting.CompanyName);
            Console.Write(userConfirmation);
            return string.Equals(ConsoleWrapper.ReadLine(), "y", StringComparison.OrdinalIgnoreCase);
        }

        #endregion
    }

}
