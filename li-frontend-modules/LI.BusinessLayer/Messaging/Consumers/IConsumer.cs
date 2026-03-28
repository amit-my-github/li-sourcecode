using RabbitMQ.Client;

namespace LI.BusinessLayer.Messaging.Consumers
{
    /// <summary>
    /// Interface for the consumer.
    /// </summary>
    public interface IConsumer
    {
        #region Methods

        /// <summary>
        /// Consumes the specified channel.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="channel">The channel.</param>
#pragma warning disable CS3001 // Argument type is not CLS-compliant
        void Consume(int id, IModel channel);
#pragma warning restore CS3001 // Argument type is not CLS-compliant

        #endregion
    }
}
