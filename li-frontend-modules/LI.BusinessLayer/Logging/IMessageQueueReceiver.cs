namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the message queue receiver.
    /// </summary>
    public interface IMessageQueueReceiver : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Receives message.
        /// </summary>
        /// <returns>Returns true if message received from queue; otherwise false.</returns>
        bool Receive();

        #endregion
    }
}
