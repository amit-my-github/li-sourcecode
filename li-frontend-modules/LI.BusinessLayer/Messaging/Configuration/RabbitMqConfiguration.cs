namespace LI.BusinessLayer.Messaging.Configuration
{
    /// <summary>
    /// Rabbit mq configuration class
    /// </summary>
    public class RabbitMqConfiguration
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection URL.
        /// </summary>
        /// <value>
        /// The connection URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ConnectionUrl { get; set; }

        /// <summary>
        /// Gets or sets the number of consumers per machine.
        /// </summary>
        /// <value>
        /// The number of consumers per machine.
        /// </value>
        public int NumberOfConsumersPerMachine { get; set; }

        /// <summary>
        /// Gets or sets the default exchange.
        /// </summary>
        /// <value>
        /// The default exchange.
        /// </value>
        public string DefaultExchange { get; set; }

        /// <summary>
        /// Gets or sets the export report queue.
        /// </summary>
        /// <value>
        /// The export report queue.
        /// </value>
        public string ExportReportQueue { get; set; }

        /// <summary>
        /// Gets or sets the API base URL.
        /// </summary>
        /// <value>
        /// The API base URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ApiBaseUrl { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        #endregion
    }
}
