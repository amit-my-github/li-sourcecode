using LI.AwarenessBoxCleaner.Ioc;
using LI.AwarenessBoxCleaner.Log;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using StructureMap;
using System;
using System.Globalization;
using ILogger = LI.AwarenessBoxCleaner.Log.ILogger;

namespace LI.AwarenessBoxCleaner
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
        /// The awareness box cleaner processor
        /// </summary>
        private static IAwarenessBoxCleanerProcessor _awarenessBoxCleanerProcessor;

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
            get => _logManager ?? (_logManager = ObjectFactory.GetInstance<ILogger>());
            set => _logManager = value;
        }

        /// <summary>
        /// Gets or sets the awareness box cleaner processor.
        /// </summary>
        /// <value>
        /// The awareness box cleaner processor.
        /// </value>
        public static IAwarenessBoxCleanerProcessor AwarenessBoxCleanerProcessor
        {
            get => _awarenessBoxCleanerProcessor ?? (_awarenessBoxCleanerProcessor = ObjectFactory.GetInstance<IAwarenessBoxCleanerProcessor>());
            set => _awarenessBoxCleanerProcessor = value;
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

        #endregion

        #region Methods

        /// <summary>
        /// Main method of program.
        /// </summary>
        public static void Main()
        {
            Initialization();
            try
            {
                if (BatchJobProvider.GetStatus(BatchJobCodes.AwarenessBoxCleanup))
                {
                    AwarenessBoxCleanerProcessor.Cleanup();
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
