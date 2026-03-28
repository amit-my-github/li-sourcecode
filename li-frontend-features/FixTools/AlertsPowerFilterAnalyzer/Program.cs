using AlertsPowerFilterAnalyzer.Configuration;
using AlertsPowerFilterAnalyzer.Ioc;
using AlertsPowerFilterAnalyzer.Log;
using LI.Etiketta;
using StructureMap;
using System;
using System.Globalization;
using System.IO;
using System.Net;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Program class
    /// </summary>
    public class Program
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private static ILogger _logger;

        /// <summary>
        /// The processor
        /// </summary>
        private static IProcessor _processor;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public static ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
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
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void Main(string[] args)
        {
            
            Initialization();
            try
            {
                if (!CheckEtikettaService())
                {
                    Console.WriteLine(Common.MessageConstants.EtikettaService);
                    Logger.Error(new LogData { OtherDetails = Common.MessageConstants.EtikettaService });
                    return;
                }
                if (!IsConfigFileExist())
                {
                    Console.WriteLine(Common.MessageConstants.ConfigFileMissing);
                    Logger.Error(new LogData { OtherDetails = Common.MessageConstants.ConfigFileMissing });
                    return;
                }
                Processor.Process(args);
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { OtherDetails = ex.ToString() });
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
            Mapping.AutoMapperConfiguration.Configure();
            Logger.InitializeLogging();
        }
        
        /// <summary>
        /// Determines whether Etiketta service working or not.
        /// </summary>
        /// <returns>
        /// Returns boolean value indicate that an etiketta service working fine or not.
        /// </returns>
        private static bool CheckEtikettaService()
        {
            try
            {
                IEtikettaClient client = new EtikettaClient(new EtikettaReader());
                client.Url = ApplicationSetting.EtikettaUrl;
                client.Timeout = Convert.ToInt16(ApplicationSetting.EtikettaRequestTimeout);
                var result = client.ProcessText("hr recht gw nj fiets");
                return result != null;
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.Timeout)
                {
                    return false;
                }
                throw;
            }
        }
        
        /// <summary>
        /// Determines whether configuration file exist or not.
        /// </summary>
        /// <returns>
        /// true instance determine whether MetaSearchConfig.xml file exist in config folder or not.
        /// </returns>
        private static bool IsConfigFileExist()
        {
            var configFile = AppDomain.CurrentDomain.BaseDirectory.TrimEnd("\\".ToCharArray()) + "\\" + "Config\\" + LI.Configuration.ApplicationServer.Constants.MetaSearchConfiguration.ConfigFileName;
            return File.Exists(configFile);
        }

      
        #endregion
        
    }
}
