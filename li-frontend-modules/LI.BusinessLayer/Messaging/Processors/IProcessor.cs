namespace LI.BusinessLayer.Messaging.Processors
{
    /// <summary>
    /// Interface for the processor.
    /// </summary>
    /// <typeparam name="TEvent">The type of the event.</typeparam>
    /// <seealso cref="IBusinessBase" />
    public interface IProcessor<in TEvent> : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        void Process(TEvent eventData);

        #endregion
    }
}
