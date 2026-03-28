using LI.Core.Common.Constants;
using LI.Logging.Log4NetLogger;
using LI.Services;
using System;
using System.Globalization;
using System.ServiceModel;
using System.ServiceProcess;

namespace LI.WcfHostService
{
    /// <summary>
    /// Main service class
    /// </summary>
    /// <seealso cref="ServiceBase" />
    public partial class MainService : ServiceBase
    {
        #region Member Variables

        /// <summary>
        /// The document open service host
        /// </summary>
        private ServiceHost _documentOpenServiceHost;
        
        /// <summary>
        /// The health service host
        /// </summary>
        private ServiceHost _healthServiceHost;

        /// <summary>
        /// The batch operation service host
        /// </summary>
        private ServiceHost _batchOperationServiceHost;

        #endregion

        #region Methods

        /// <summary>
        /// Initializes a new instance of the <see cref="MainService"/> class.
        /// </summary>
        public MainService()
        {
            InitializeComponent();
        }

        /// <summary>
        /// When implemented in a derived class, executes when a Start command is sent to the service by the Service Control Manager (SCM) or when the operating system starts (for a service that starts automatically). Specifies actions to take when the service starts.
        /// </summary>
        /// <param name="args">Data passed by the start command.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        protected override void OnStart(string[] args)
        {
            try
            {
                //Set culture at the app domain level and all the threads inside that appdomain will inherit that culture
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
                CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);

                log4net.GlobalContext.Properties["Application"] = "LI.WcfHostService";
                ApplicationLogSettings.LoggerName = "WcfHostLogger";
                ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(@"\".ToCharArray()) + @"\Config\WcfHostLog4Net.config";

                CloseConnections();
                InitializeServices();
                OpenConnections();

                Services.Mapping.AutoMapperConfiguration.Configure();
                Services.Ioc.ContainerBootstrapper.Initialize();

                BusinessLayer.Messaging.Consumers.ConsumerRegistration.Register();
                BusinessLayer.Integrations.PDFNet.ConfigurationManager.Initialize();
            }
            catch (Exception ex)
            {
                WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// When implemented in a derived class, executes when a Stop command is sent to the service by the Service Control Manager (SCM). Specifies actions to take when a service stops running.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        protected override void OnStop()
        {
            try
            {
                CloseConnections();
                BusinessLayer.Messaging.Consumers.ConsumerRegistration.Deregister();
            }
            catch (Exception ex)
            {
                WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Writes the error.
        /// </summary>
        /// <param name="errorMessage">The error message.</param>
        private static void WriteError(string errorMessage)
        {
            ApplicationLogManager.Logger.Error(errorMessage);
        }

        /// <summary>
        /// Closes connections.
        /// </summary>
        private void CloseConnections()
        {
            if (_documentOpenServiceHost?.State == CommunicationState.Opened)
            {
                _documentOpenServiceHost.Close();
            }
            if (_healthServiceHost?.State == CommunicationState.Opened)
            {
                _healthServiceHost.Close();
            }
            if (_batchOperationServiceHost?.State == CommunicationState.Opened)
            {
                _batchOperationServiceHost.Close();
            }
        }

        /// <summary>
        /// Opens the connections.
        /// </summary>
        private void OpenConnections()
        {
            _documentOpenServiceHost?.Open();
            _healthServiceHost?.Open();
            _batchOperationServiceHost?.Open();
        }
        
        /// <summary>
        /// Initializes the services.
        /// </summary>
        private void InitializeServices()
        {
            _documentOpenServiceHost = new ServiceHost(typeof(DocumentOpenService));
            _healthServiceHost = new ServiceHost(typeof(HealthService));
            _batchOperationServiceHost = new ServiceHost(typeof(BatchOperationService));
        }

        #endregion

    }
}
