using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Messaging;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// MSMQ receiver class
    /// </summary>
    public class MsmqReceiver : BusinessBase, IMessageQueueReceiver
    {
        #region Member variables

        /// <summary>
        /// The MSMQ message handler
        /// </summary>
        private readonly IMsmqMessageHandler _msmqMessageHandler;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MsmqReceiver" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="msmqMessageHandler">The MSMQ message handler.</param>
        [ExcludeFromCodeCoverage]
        public MsmqReceiver(string subSiteCode, IMsmqMessageHandler msmqMessageHandler)
        {
            _msmqMessageHandler = msmqMessageHandler;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        [ExcludeFromCodeCoverage]
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _msmqMessageHandler.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        [ExcludeFromCodeCoverage]
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _msmqMessageHandler.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Receives message.
        /// </summary>
        /// <returns>
        /// Returns true if message received from queue; otherwise false.
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [ExcludeFromCodeCoverage]
        public bool Receive()
        {
            var queuePath = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.MsmqLogPath, SubSiteCode);
            if (!MessageQueue.Exists(queuePath))
            {
                MessageQueue.Create(queuePath);
            }
            using (var messageQueue = new MessageQueue(queuePath))
            {
                var formatter = (XmlMessageFormatter)messageQueue.Formatter;
                formatter.TargetTypeNames = new[] { "System.String, mscorlib" };
                try
                {
                    var message = messageQueue.Receive(new TimeSpan(0, 0, 3));
                    _msmqMessageHandler.Process(message);
                }
                catch (MessageQueueException ex)
                {
                    // Do Nothing in case if queue is empty
                    if (ex.Message.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) == -1)
                    {
                        throw;
                    }
                    return false;
                }
            }
            return true;
        }

        #endregion
    }
}
