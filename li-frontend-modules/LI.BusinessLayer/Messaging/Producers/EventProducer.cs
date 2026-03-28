using LI.BusinessLayer.Messaging.Configuration;
using LI.BusinessLayer.Messaging.Models;
using LI.Logging.Log4NetLogger;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.FormattableString;

namespace LI.BusinessLayer.Messaging.Producers
{
    /// <summary>
    /// Export search report event producer class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    [ExcludeFromCodeCoverage]
    public class EventProducer : BusinessBase, IEventProducer
    {
        #region Member variables

        /// <summary>
        /// The connection factory
        /// </summary>
        private readonly Core.IConnectionFactory _connectionFactory;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EventProducer" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="connectionFactory">The connection factory.</param>
        public EventProducer(string subSiteCode, Core.IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Produces the specified name.
        /// </summary>
        /// <typeparam name="TEvent">The type of the event.</typeparam>
        /// <param name="name">The name.</param>
        /// <param name="routingKey">The routing key.</param>
        /// <param name="eventData">The event data.</param>
        public void Produce<TEvent>(string name, string routingKey, TEvent eventData)
        {
            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(routingKey) && eventData != null)
            {
                var factory = _connectionFactory.GetFactory();
                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    var exchange = RabbitMqConfigurationManager.DefaultExchange;
                    channel.ExchangeDeclare(exchange, ExchangeType.Topic, durable: true);
                    var message = new Message<TEvent>
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = name,
                        SubSiteCode = SubSiteCode,
                        UiCultureCode = UiCultureCode,
                        Data = eventData
                    };
                    var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message));
                    var properties = channel.CreateBasicProperties();
                    properties.Persistent = true;
                    channel.BasicPublish(exchange: exchange, routingKey: routingKey, basicProperties: properties, body: body);
                    ApplicationLogManager.Logger.Info(Invariant($"RabbitMQ Producer - Message sent. [MessageId]: {message.Id} [key]: {routingKey}"));
                }
            }
        }

        #endregion
    }
}
