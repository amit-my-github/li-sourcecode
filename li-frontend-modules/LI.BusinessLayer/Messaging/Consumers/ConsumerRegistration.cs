using LI.BusinessLayer.Messaging.Configuration;
using RabbitMQ.Client;
using StructureMap;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Messaging.Consumers
{
    /// <summary>
    /// Consumer registration class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ConsumerRegistration
    {
        #region Member variables

        /// <summary>
        /// The connection
        /// </summary>
        private static IConnection _connection;

        /// <summary>
        /// The channels
        /// </summary>
        private static ICollection<IModel> _channels = new List<IModel>();

        #endregion
        
        #region Methods

        /// <summary>
        /// Registers consumer.
        /// </summary>
        public static void Register()
        {
            var maxChannel = RabbitMqConfigurationManager.NumberOfConsumersPerMachine;
            if(maxChannel < 1) return;
            var factory = ObjectFactory.GetInstance<Core.IConnectionFactory>().GetFactory();
            _connection = factory.CreateConnection();
            _channels = new List<IModel>();
            var exportReportConsumer = ObjectFactory.GetNamedInstance<IConsumer>("ExportReportConsumer");
            for (var i = 0; i < maxChannel; i++)
            {
                var exportReportConsumeChannel = _connection.CreateModel();
                exportReportConsumer.Consume(i, exportReportConsumeChannel);
                _channels.Add(exportReportConsumeChannel);
            }
        }

        /// <summary>
        /// Deregisters consumer.
        /// </summary>
        public static void Deregister()
        {
            if (_channels != null)
            {
                foreach (var channel in _channels)
                {
                    if (channel.IsOpen)
                    {
                        channel.Close();
                    }
                }
            }
            if (_connection != null && _connection.IsOpen)
            {
                _connection.Close();
            }
        }

        #endregion

    }
}
