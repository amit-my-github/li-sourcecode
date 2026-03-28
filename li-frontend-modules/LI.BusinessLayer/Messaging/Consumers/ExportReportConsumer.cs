using LI.BusinessLayer.Messaging.Configuration;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.EventHandlers;
using LI.BusinessLayer.Messaging.Models;
using LI.Logging.Log4NetLogger;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using static System.FormattableString;

namespace LI.BusinessLayer.Messaging.Consumers
{
    /// <summary>
    /// Export report consumer class
    /// </summary>
    /// <seealso cref="IConsumer" />
    [ExcludeFromCodeCoverage]
    public class ExportReportConsumer : IConsumer
    {
        #region Methods

        /// <summary>
        /// Consumes the specified channel.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="channel">The channel.</param>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
#pragma warning disable CS3001 // Argument type is not CLS-compliant
        public void Consume(int id, IModel channel)
#pragma warning restore CS3001 // Argument type is not CLS-compliant
        {
            var exchange = RabbitMqConfigurationManager.DefaultExchange;
            var queue = RabbitMqConfigurationManager.ExportReportQueue;
            channel.ExchangeDeclare(exchange, ExchangeType.Topic, durable: true);
            channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false, arguments: null);

            channel.QueueBind(queue, exchange, routingKey: ExportReportRoutingKey.GetMatchExpression());
            channel.BasicQos(0, 10, false);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (sender, e) =>
            {
                var routingKey = e.RoutingKey;
                var body = e.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                ApplicationLogManager.Logger.Info(Invariant($"Message is received in ExportReport consumer. [ConsumerId]: {id} [key]: {routingKey} [Message]: {message}"));
                try
                {
                    var eventHandler = ObjectFactory.GetInstance<IEventHandler>();
                    eventHandler.Handle(new ExportReportRequest { RoutingKey = routingKey, Message = message });
                }
                catch (Exception exception)
                {
                    ApplicationLogManager.Logger.Error("Consumer exception: " + exception + Environment.NewLine + "[ConsumerId]: " + id.ToString(CultureInfo.InvariantCulture) + Environment.NewLine + "[RoutingKey]: " + routingKey + Environment.NewLine + "[Message]: " + message);
                }
            };
            channel.BasicConsume(queue, autoAck: true, consumer);
            ApplicationLogManager.Logger.Info(Invariant($"ExportReport consumer #{id} is started."));
        }

        #endregion

    }
}
