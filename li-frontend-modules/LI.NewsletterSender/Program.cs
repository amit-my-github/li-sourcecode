using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.NewsletterSender.Ioc;
using LI.NewsletterSender.Log;
using StructureMap;
using System;
using System.Globalization;
using ILogger = LI.NewsletterSender.Log.ILogger;

namespace LI.NewsletterSender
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
        /// The newsletter sender processor
        /// </summary>
        private static INewsletterSenderProcessor _newsletterSenderProcessor;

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
        /// Gets or sets the newsletter sender processor.
        /// </summary>
        /// <value>
        /// The newsletter sender processor.
        /// </value>
        public static INewsletterSenderProcessor NewsletterSenderProcessor
        {
            get { return _newsletterSenderProcessor ?? (_newsletterSenderProcessor = ObjectFactory.GetInstance<INewsletterSenderProcessor>()); }
            set { _newsletterSenderProcessor = value; }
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
            Initialization();
            try
            {
                if (BatchJobProvider.GetStatus(BatchJobCodes.NewsletterSender))
                {
                    if (!CommandLineParser.Parser(args))
                    {
                        return;
                    }
                    NewsletterSenderProcessor.Send(CommandLineParser.DossierIds);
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