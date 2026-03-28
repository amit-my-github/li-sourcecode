using System.Messaging;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the MSMQ message handler.
    /// </summary>
    public interface IMsmqMessageHandler : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Processes the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>Returns true if message processed successfully; otherwise false.</returns>
        bool Process(Message message);

        #endregion
    }
}
