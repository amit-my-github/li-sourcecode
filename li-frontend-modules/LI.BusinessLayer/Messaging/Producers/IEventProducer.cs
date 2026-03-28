namespace LI.BusinessLayer.Messaging.Producers
{
    /// <summary>
    /// Interface for the event producer.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IEventProducer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Produces the specified name.
        /// </summary>
        /// <typeparam name="TEvent">The type of the event.</typeparam>
        /// <param name="name">The name.</param>
        /// <param name="routingKey">The routing key.</param>
        /// <param name="eventData">The event data.</param>
        void Produce<TEvent>(string name, string routingKey, TEvent eventData);

        #endregion
    }
}
