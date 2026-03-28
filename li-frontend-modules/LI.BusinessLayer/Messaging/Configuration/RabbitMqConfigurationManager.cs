using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.BusinessLayer.Messaging.Configuration
{
    /// <summary>
    /// Rabbit mq configuration manager class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class RabbitMqConfigurationManager
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private static readonly RabbitMqConfiguration Configuration = GetConfiguration();

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the connection URL.
        /// </summary>
        /// <value>
        /// The connection URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string ConnectionUrl => Configuration.ConnectionUrl;

        /// <summary>
        /// Gets or sets the number of consumers per machine.
        /// </summary>
        /// <value>
        /// The number of consumers per machine.
        /// </value>
        public static int NumberOfConsumersPerMachine => Configuration.NumberOfConsumersPerMachine;

        /// <summary>
        /// Gets or sets the default exchange.
        /// </summary>
        /// <value>
        /// The default exchange.
        /// </value>
        public static string DefaultExchange => Configuration.DefaultExchange;

        /// <summary>
        /// Gets or sets the export report queue.
        /// </summary>
        /// <value>
        /// The export report queue.
        /// </value>
        public static string ExportReportQueue => Configuration.ExportReportQueue;

        /// <summary>
        /// Gets the API base URL.
        /// </summary>
        /// <value>
        /// The API base URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string ApiBaseUrl => Configuration.ApiBaseUrl;

        /// <summary>
        /// Gets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public static string UserName => Configuration.UserName;

        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public static string Password => Configuration.Password;

        #endregion

        #region Methods

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <returns>
        /// Returns Rabbit mq configuration
        /// </returns>
        /// <exception cref="FileNotFoundException">Missing RabbitMQConfiguration.json file.</exception>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RabbitMQConfiguration")]
        private static RabbitMqConfiguration GetConfiguration()
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Config\RabbitMQConfiguration.json");
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Missing RabbitMQConfiguration.json file.");
            }
            var content = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<RabbitMqConfiguration>(content);
        }

        #endregion

    }
}
