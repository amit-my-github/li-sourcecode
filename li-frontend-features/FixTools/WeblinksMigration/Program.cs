using StructureMap;
using System;
using System.Globalization;
using WeblinksMigration.Ioc;
using WeblinksMigration.Logging;

namespace WeblinksMigration
{
    /// <summary>
    /// Program class
    /// </summary>
    public class Program
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private static ILogger _logManager;

        /// <summary>
        /// The command line parser
        /// </summary>
        private static ICommandLineParser _commandLineParser;

       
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
        public static ICommandLineParser CommandLineParser
        {
            get { return _commandLineParser ?? (_commandLineParser = ObjectFactory.GetInstance<ICommandLineParser>()); }
            set { _commandLineParser = value; }
        }

        #endregion


        /// <summary>
        /// Mains the specified arguments.
        /// </summary>
        static void Main(string[] args)
        { 
            Initialization();
            
            try
            {
                if (!CommandLineParser.Parser(args))
                {
                    return;
                }
                var processor = ObjectFactory.GetInstance<IProcessor>();
                processor.Process(CommandLineParser.DossierIds);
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
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            DependencyConfiguration.Configure();
            LogManager.InitializeLogging();
        }
    }
}
