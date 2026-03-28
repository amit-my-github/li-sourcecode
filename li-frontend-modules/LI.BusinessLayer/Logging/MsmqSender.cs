using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;
using System.Messaging;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// MSMQ sender class
    /// </summary>
    public class MsmqSender : BusinessBase, IMessageQueueSender
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MsmqSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        [ExcludeFromCodeCoverage]
        public MsmqSender(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sends the specified message.
        /// </summary>
        /// <typeparam name="T">Type of data.</typeparam>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="data">The data.</param>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [ExcludeFromCodeCoverage]
        public void Send<T>(string messageType, T data)
        {
            var queuePath = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.MsmqLogPath, SubSiteCode);
            if (!MessageQueue.Exists(queuePath))
            {
                MessageQueue.Create(queuePath);
            }
            using (var messageQueue = new MessageQueue(queuePath))
            {
                messageQueue.Formatter = new XmlMessageFormatter();
                messageQueue.DefaultPropertiesToSend.Recoverable = true;
                var message = new Message
                {
                    Label = messageType,
                    Body = JsonConvert.SerializeObject(data)
                };
                messageQueue.Send(message);
            }
        }

        #endregion
        
    }
}
