using LI.Core.Common.Constants;
using Microsoft.Owin.Hosting;
using System;
using System.Globalization;
using System.ServiceProcess;

namespace LI.ApiHostService
{
    /// <summary>
    /// Main service class
    /// </summary>
    public partial class MainService : ServiceBase
    {
        /// <summary>
        /// The web application
        /// </summary>
        private IDisposable _webApplication;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To diagnosis error while service start/stop we need to log error in file.")]
        protected override void OnStart(string[] args)
        {
            try
            {
                //Set culture at the app domain level and all the threads inside that appdomain will inherit that culture
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
                CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);

                log4net.GlobalContext.Properties["Application"] = "LI.ApiHostService";

                var baseAddress = System.Configuration.ConfigurationManager.AppSettings["BaseAddress"];
                _webApplication = WebApp.Start<BusinessApi.Configuration.Startup>(baseAddress);

                BusinessApi.Configuration.AutoMapperConfiguration.Configure();
                BusinessApi.Configuration.DependencyConfiguration.Configure();
            }
            catch (Exception ex)
            {
                WriteError(ex.ToString());
            }            
        }
        
        /// <summary>
        /// When implemented in a derived class, executes when a Stop command is sent to the service by the Service Control Manager (SCM). Specifies actions to take when a service stops running.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To diagnosis error while service start/stop we need to log error in file.")]
        protected override void OnStop()
        {
            try
            {
                if (_webApplication != null)
                {
                    _webApplication.Dispose();
                }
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
            Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(errorMessage);
        }
    }
}
