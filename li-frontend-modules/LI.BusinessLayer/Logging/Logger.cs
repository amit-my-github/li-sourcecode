using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Logging;
using System;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Logger class
    /// </summary>
    public class Logger : BusinessBase, ILogger
    {
        #region Member variables

        /// <summary>
        /// The message queue sender
        /// </summary>
        private readonly IMessageQueueSender _messageQueueSender;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Logger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="messageQueueSender">The message queue sender.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public Logger(string subSiteCode, IMessageQueueSender messageQueueSender, ISubSiteInformation subSiteInformation)
        {
            _messageQueueSender = messageQueueSender;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _messageQueueSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _messageQueueSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the applications usage.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void LogApplicationUsage(ApplicationUsageLog logData)
        {
            if (logData.Timestamp == DateTime.MinValue)
            {
                logData.Timestamp = DateTime.Now;
            }
            Send(MessageQueueType.ApplicationUsageLog, logData);
        }

        /// <summary>
        /// Logs the application usage.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void LogApplicationUsage(AppUsageLogRequest logData)
        {
            if (logData != null)
            {
                var data = new ApplicationUsageLog
                {
                    Timestamp = DateTime.Now,
                    EventId = logData.EventId,
                    UserId = logData.UserId,
                    ChangesMadeByUserId = logData.ChangeByUserId,
                    ChangesMade = logData.ChangesMade,
                    CompanyId = logData.CompanyId,
                    Department = logData.Department,
                    FunctionArea = logData.FunctionArea,
                    IsUserDataSet = logData.IsUserDataSet,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    DocumentUrl = logData.DocumentUrl,
                    DocumentSource = logData.DocumentSource,
                    SearchTypeId = (int)logData.SearchTypeId,
                    DocumentId = logData.DocumentId,
                    Remarks = logData.Remarks,
                    DocumentPosition = logData.DocumentPosition,
                    SearchSessionId = logData.SearchSessionId,
                    DwellId = logData.DwellId,
                    Duration = logData.Duration,
                    PaginationCount = logData.PaginationCount,
                    Difference = logData.Difference,
                    IsRemoved = logData.IsRemoved,
                    SearchText = logData.SearchText,
                    FilterPath = logData.FilterPath,
                    TotalResult = logData.TotalResult,
                    AutoCompleteSearchText = logData.AutoCompleteSearchText,
                    AutoCompleteResultPosition = logData.AutoCompleteResultPosition,
                    AutoCompleteCategory = logData.AutoCompleteCategory,
                    CustomerSegment = logData.CustomerSegment,
                    CustomerSegmentUnit = logData.CustomerSegmentUnit,
                    SatisfactionScore = logData.SatisfactionScore,
                    AutoCompletePreSearchText = logData.AutoCompletePreSearchText,
                    AutoCompleteKeystrokesSaved = logData.AutoCompleteKeystrokesSaved,
                    LanguageCode = logData.LanguageCode,
                    Browser = logData.Browser,
                    IpAddress = logData.IpAddress,
                    Query = logData.Query,
                    ModifiedQuery = logData.ModifiedQuery
                };
                data.IsbnIssn.AddRange(logData.IsbnIssn);
                data.LawAreas.AddRange(logData.LawAreas);
                data.ModifiedLawAreas.AddRange(logData.ModifiedLawAreas);
                LogApplicationUsage(data);
            }
        }

        /// <summary>
        /// Logs the security.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void LogSecurity(SecurityLog logData)
        {
            if (logData.Timestamp == DateTime.MinValue)
            {
                logData.Timestamp = DateTime.Now;
            }
            Send(MessageQueueType.SecurityLog, logData);
        }

        /// <summary>
        /// Logs the security.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void LogSecurity(SecurityLogRequest logData)
        {
            if (logData != null)
            {
                var data = new SecurityLog
                {
                    Timestamp = DateTime.Now,
                    EventId = logData.EventId,
                    UserId = logData.UserId,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    Remark = logData.Remark,
                    EmailTemplate = logData.EmailTemplate
                };
                data.EmailAddresses.AddRange(logData.EmailAddresses);
                LogSecurity(data);
            }
        }

        /// <summary>
        /// Sends the specified log data.
        /// </summary>
        /// <typeparam name="T">Type of data.</typeparam>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="logData">The log data.</param>
        private void Send<T>(string messageType, T logData)
        {
            _messageQueueSender.Send(messageType, logData);
        }

        #endregion

    }
}
