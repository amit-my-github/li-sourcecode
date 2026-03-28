using LI.BusinessLayer.Messaging.Configuration;
using LI.Logging.Log4NetLogger;
using RabbitMQ.Client;
using System;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Messaging.Core
{
    /// <summary>
    /// Rabbit mq connection factory class
    /// </summary>
    /// <seealso cref="IConnectionFactory" />
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Mq")]
    [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Mq")]
    [ExcludeFromCodeCoverage]
    public class RabbitMqConnectionFactory : IConnectionFactory
    {
        #region Member variables

        /// <summary>
        /// The connection factory
        /// </summary>
        private ConnectionFactory _connectionFactory;

        #endregion

        #region Methods

        /// <summary>
        /// Gets connection factory instance.
        /// </summary>
        /// <returns>
        /// Returns connection factory
        /// </returns>
#pragma warning disable CS3002 // Return type is not CLS-compliant
        public ConnectionFactory GetFactory()
#pragma warning restore CS3002 // Return type is not CLS-compliant
        {
            if (_connectionFactory == null)
            {
                _connectionFactory = new ConnectionFactory
                {
                    Uri = new Uri(RabbitMqConfigurationManager.ConnectionUrl),
                    AutomaticRecoveryEnabled = true,
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
                };
                ApplicationLogManager.Logger.Info("RabbitMQ ConnectionFactory has been initialized.");
            }
            return _connectionFactory;
        }

        #endregion
    }
}
