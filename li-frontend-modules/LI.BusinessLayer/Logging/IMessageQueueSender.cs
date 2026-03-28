namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the message queue sender.
    /// </summary>
    public interface IMessageQueueSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the specified message.
        /// </summary>
        /// <typeparam name="T">Type of data.</typeparam>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="data">The data.</param>
        void Send<T>(string messageType, T data);

        #endregion
    }
}
