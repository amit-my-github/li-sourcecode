using LI.BusinessLayer.Logging;
using LI.Core.Common.Constants;
using LI.Logging.Log4NetLogger;
using StructureMap;
using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;

namespace LI.MQListenerService
{
    /// <summary>
    /// Main service class
    /// </summary>
    public partial class MainService : ServiceBase
    {
        /// <summary>
        /// The timer
        /// </summary>
        private readonly System.Timers.Timer _timer;

        /// <summary>
        /// The message queue receiver
        /// </summary>
        private IMessageQueueReceiver _messageQueueReceiver;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainService"/> class.
        /// </summary>
        public MainService()
        {
            InitializeComponent();
            _timer = new System.Timers.Timer();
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

                //Overwrite logger
                log4net.GlobalContext.Properties["Application"] = "LI.MQListenerService";
                ApplicationLogSettings.LoggerName = "LIMQListenerServiceLogger";
                ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\LIMQListenerServiceLog4Net.config";

                AutoMapperConfiguration.Configure();
                BusinessLayer.Ioc.ContainerBootstrapper.Initialize();

                _timer.Elapsed += OnTimedEvent;
                _timer.Interval = 1000;
                _timer.Enabled = true;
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
                _timer.Enabled = false;
                _messageQueueReceiver = null;
            }
            catch (Exception ex)
            {
                WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Called when [timed event].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Timers.ElapsedEventArgs"/> instance containing the event data.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To diagnosis error while service start/stop we need to log error in file.")]
        private void OnTimedEvent(object sender, System.Timers.ElapsedEventArgs e)
        {
            _timer.Enabled = false;
            ProcessQueue();
        }

        /// <summary>
        /// Processes the queue.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To diagnosis error while service start/stop we need to log error in file.")]
        private void ProcessQueue()
        {
            const int threadCount = 5;
            var results = new ConcurrentStack<bool>();
            do
            {
                results.Clear();
                Parallel.For(0, threadCount, i =>
                {
                    ApplicationLogManager.Logger.Debug("Thread=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " Started.");
                    var result = false;
                    try
                    {
                        
                        if (_messageQueueReceiver == null)
                        {
                            _messageQueueReceiver = ObjectFactory.Container.GetInstance<IMessageQueueReceiver>();
                        }
                        result = _messageQueueReceiver.Receive();
                        results.Push(result);
                    }
                    catch (Exception ex)
                    {
                        WriteError(ex.ToString());
                    }
                    ApplicationLogManager.Logger.Debug("Thread=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " Completed. Message status=" + result);

                });
                if (results.Count == threadCount && results.All(x => !x))
                {
                    ApplicationLogManager.Logger.Debug("There is no queue. Thread.Sleep is triggered.");
                    Thread.Sleep(new TimeSpan(0, 1, 0));
                }
            } while (true);
            // ReSharper disable once FunctionNeverReturns
        }

        /// <summary>
        /// Writes the error.
        /// </summary>
        /// <param name="errorMessage">The error message.</param>
        private static void WriteError(string errorMessage)
        {
            ApplicationLogManager.Logger.Error(errorMessage);
        }

    }
}
