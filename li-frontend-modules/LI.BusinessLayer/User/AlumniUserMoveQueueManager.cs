using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.User;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Alumni user move queue manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlumniUserMoveQueueManager" />
    public class AlumniUserMoveQueueManager : BusinessBase, IAlumniUserMoveQueueManager
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The move to alumni company manager
        /// </summary>
        private readonly IMoveToAlumniCompanyManager _moveToAlumniCompanyManager;

        /// <summary>
        /// The move to alumni company unit of work
        /// </summary>
        private readonly IMoveToAlumniCompanyUnitOfWork _moveToAlumniCompanyUnitOfWork;

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlumniUserMoveQueueManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="moveToAlumniCompanyManager">The move to alumni company manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        /// <param name="moveToAlumniCompanyUnitOfWork">The move to alumni company unit of work.</param>
        public AlumniUserMoveQueueManager(string subSiteCode, IMailManager mailManager, ILogger logger, ISubSiteInformation subSiteInformation, IMoveToAlumniCompanyManager moveToAlumniCompanyManager, IBatchJobReportUploader batchJobReportUploader, IMoveToAlumniCompanyUnitOfWork moveToAlumniCompanyUnitOfWork)
        {
            _mailManager = mailManager;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _moveToAlumniCompanyManager = moveToAlumniCompanyManager;
            _batchJobReportUploader = batchJobReportUploader;
            _moveToAlumniCompanyUnitOfWork = moveToAlumniCompanyUnitOfWork;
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
            _mailManager.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _moveToAlumniCompanyManager.SubSiteCode = subSiteCode;
            _batchJobReportUploader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _moveToAlumniCompanyManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the pending request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string GetPendingRequestStatus(int userId)
        {
            var status = ResponseStatus.NoDataFound;
            var data = _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.GetPendingRequestStatus(userId);
            if(data != null)
            {
                if(string.Equals(data.Status, AlumniUserMoveQueueStatus.Pending, StringComparison.OrdinalIgnoreCase))
                {
                    status = ResponseStatus.RequestPending;
                }
                else if(string.Equals(data.Status, AlumniUserMoveQueueStatus.Verified, StringComparison.OrdinalIgnoreCase))
                {
                    status = string.Equals(data.TriggerType, MoveUserScheduleType.Schedule, StringComparison.OrdinalIgnoreCase) ? ResponseStatus.RequestVerifiedAndScheduled : ResponseStatus.RequestVerified;
                }
            }
            return status;
        }

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAlumniCompanyExist()
        {
            return _moveToAlumniCompanyUnitOfWork.CompanyRepository.IsAlumniCompanyExist();
        }

        /// <summary>
        /// Determines whether the specified email address exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        ///   <c>true</c> if the specified email address exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEmailAddressExist(int userId, string emailAddress)
        {
            return _moveToAlumniCompanyUnitOfWork.AppUserRepository.IsEmailAlreadyExist(userId, emailAddress);
        }

        /// <summary>
        /// Moves to alumni company.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string MoveToAlumniCompany(MoveToAlumniCompanyRequest request)
        {
            if(request != null)
            {
                var queueId = SaveQueue(request);
                if (queueId.HasValue)
                {
                    return SendVerificationEmail(queueId.Value, request) ? ResponseStatus.Success : ResponseStatus.FailedToSendEmail;
                }                
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Validates the specified queue.
        /// </summary>
        /// <param name="queueId">The queue identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string Validate(long queueId)
        {
            if(queueId > 0)
            {
                var data = _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.GetQueue(queueId);
                if (data != null)
                {
                    var companyId = _moveToAlumniCompanyUnitOfWork.AppUserRepository.GetCompanyId(data.UserId);
                    if (companyId.HasValue)
                    {                        
                        if (string.Equals(data.Status, AlumniUserMoveQueueStatus.Pending, StringComparison.OrdinalIgnoreCase))
                        {
                            if (data.RequestedOn < DateTime.Now.AddHours(-24))
                            {
                                _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(data.Id, AlumniUserMoveQueueStatus.CancelLinkExpired);
                                LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = data.UserId, CompanyId = companyId, Remark = ResponseStatus.LinkExpired });
                                return ResponseStatus.LinkExpired;
                            }
                            if (IsEmailAddressExist(data.UserId, data.EmailAddress))
                            {
                                _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(data.Id, AlumniUserMoveQueueStatus.CancelEmailAddressRegistered);
                                LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = data.UserId, CompanyId = companyId, Remark = ResponseStatus.EmailAlreadyExist });
                                return ResponseStatus.EmailAlreadyExist;
                            }
                            return UpdateAndMove(data, companyId.Value);
                        }
                        else
                        {
                            LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = data.UserId, CompanyId = companyId, Remark = ResponseStatus.LinkAlreadyUsed });
                            return ResponseStatus.LinkAlreadyUsed;
                        }
                    }
                    else if (string.Equals(data.Status, AlumniUserMoveQueueStatus.Pending, StringComparison.OrdinalIgnoreCase))
                    {
                        _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(data.Id, AlumniUserMoveQueueStatus.CancelUserNotFound);
                        LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = data.UserId, Remark = ResponseStatus.UserNotFound });
                    }
                }
            }
            return ResponseStatus.NoDataFound;
        }

        /// <summary>
        /// Processes the move to alumni company queue.
        /// </summary>
        /// <returns>
        /// Returns Move to alumni company queue process response
        /// </returns>
        public MoveToAlumniCompanyQueueProcessResponse ProcessMoveToAlumniCompanyQueue()
        {
            var response = new MoveToAlumniCompanyQueueProcessResponse
            {
                Status = ResponseStatus.NoDataFound
            };
            var processedItems = new List<MoveToAlumniCompanyQueueProcessStatus>();
            ProcessScheduledQueue(processedItems);
            ProcessExpiredQueue(processedItems);
            if(processedItems.Count > 0)
            {
                var reportData = GenerateReport(processedItems);
                var fileName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Csv);
                var isFileUploaded = UploadReport(reportData, fileName);
                response.ReportFileName = fileName;
                response.IsReportFileUploaded = isFileUploaded;
                response.Status = ResponseStatus.Success;
            }
            return response;
        }

        /// <summary>
        /// Cancels the move to alumni company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns True if Move to alumni company cancels; otherwise false
        /// </returns>
        public bool CancelMoveToAlumniCompany(int id)
        {
            var data = _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.GetPendingRequestStatus(id);
            if (data != null && (string.Equals(data.Status, AlumniUserMoveQueueStatus.Pending, StringComparison.OrdinalIgnoreCase) || string.Equals(data.Status, AlumniUserMoveQueueStatus.Verified, StringComparison.OrdinalIgnoreCase)))
            {
                _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.CancelMoveToAlumniCompany(id);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Updates the and move.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string UpdateAndMove(AlumniUserMoveQueue data, int companyId)
        {
            _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(data.Id, AlumniUserMoveQueueStatus.Verified);
            LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerified, UserId = data.UserId, CompanyId = companyId });
            if (string.Equals(data.TriggerType, MoveUserScheduleType.Schedule, StringComparison.OrdinalIgnoreCase) && data.ScheduleDate.HasValue && data.ScheduleDate.Value > DateTime.Now)
            {
                return ResponseStatus.RequestVerifiedAndScheduled;
            }
            else
            {
                _moveToAlumniCompanyManager.Move(new AlumniUserMoveRequest { AlumniUserMoveQueueId = data.Id });
                return ResponseStatus.Success;
            }            
        }

        /// <summary>
        /// Saves the queue.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns queue ID
        /// </returns>
        private long? SaveQueue(MoveToAlumniCompanyRequest request)
        {
            var queue = new AlumniUserMoveQueue { 
                UserId= request.UserId,
                EmailAddress= request.EmailAddress,
                Status = AlumniUserMoveQueueStatus.Pending,
                TriggerType = request.WhenToMove,
                RequestedOn = DateTime.Now
            };
            if(string.Equals(request.WhenToMove, MoveUserScheduleType.Schedule, StringComparison.OrdinalIgnoreCase))
            {
                queue.ScheduleDate = request.ScheduledOn;
            }
            if (request.FieldData != null && request.FieldData.Count > 0)
            {
                var data = Mapper.Map<ICollection<MoveToAlumniCompanyFieldData>, ICollection<FieldData>>(request.FieldData);
                var otherInformation = new MoveToAlumniCompanyOtherInformation();
                otherInformation.Fields.AddRange(data);
                queue.OtherInformation = JsonConvert.SerializeObject(otherInformation);
            }
            return _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.Add(queue);
        }

        /// <summary>
        /// Sends the verification email.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if mail sent; otherwise false.
        /// </returns>
        private bool SendVerificationEmail(long value, MoveToAlumniCompanyRequest request)
        {
            var queryParameter = new Dictionary<string, string> { { "i", CryptoServiceProvider.EncryptAES(value.ToString(CultureInfo.InvariantCulture)) } };
            var url = string.Format(CultureInfo.InvariantCulture, "{0}/AlumniCompanyMoveValidation?{1}", ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode), QueryStringValidator.GetQueryStringWithChecksum(queryParameter));
            var templatePlaceholder = new Dictionary<string, string>
            {
                {Core.Common.Constants.Placeholder.MoveToAlumniCompanyValidationLink, url}
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.MoveToAlumniCompanyValidation;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.GlobalPlaceholders = request.EmailTemplateData.GlobalPlaceholders.HasItem() ? request.EmailTemplateData.GlobalPlaceholders : null;
            _mailManager.SetTemplate();
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = request.EmailAddress
            };
            return _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Logs the security event.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void LogSecurityEvent(SecurityLog logData)
        {
            logData.Timestamp = DateTime.Now;
            logData.SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            _logger.LogSecurity(logData);
        }

        /// <summary>
        /// Processes the scheduled queue.
        /// </summary>
        /// <param name="processedItems">The processed items.</param>
        private void ProcessScheduledQueue(List<MoveToAlumniCompanyQueueProcessStatus> processedItems)
        {
            var queues = _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.GetScheduledQueues();
            if (queues != null && queues.Count > 0)
            {
                foreach (var queue in queues)
                {
                    var companyId = _moveToAlumniCompanyUnitOfWork.AppUserRepository.GetCompanyId(queue.UserId);
                    if (companyId.HasValue)
                    {
                        if (IsEmailAddressExist(queue.UserId, queue.EmailAddress))
                        {
                            _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(queue.Id, AlumniUserMoveQueueStatus.CancelEmailAddressRegistered);
                            LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = queue.UserId, CompanyId = companyId, Remark = ResponseStatus.EmailAlreadyExist });
                            processedItems.Add(new MoveToAlumniCompanyQueueProcessStatus { QueueId = queue.Id, UserId = queue.UserId, Status = ResponseStatus.EmailAlreadyExist });
                        }
                        else
                        {
                            _moveToAlumniCompanyManager.Move(new AlumniUserMoveRequest { AlumniUserMoveQueueId = queue.Id });
                            processedItems.Add(new MoveToAlumniCompanyQueueProcessStatus { QueueId = queue.Id, UserId = queue.UserId, Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(queue.Id, AlumniUserMoveQueueStatus.CancelUserNotFound);
                        LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = queue.UserId, Remark = ResponseStatus.UserNotFound });
                        processedItems.Add(new MoveToAlumniCompanyQueueProcessStatus { QueueId = queue.Id, UserId = queue.UserId, Status = ResponseStatus.UserNotFound });
                    }
                }
            }
        }

        /// <summary>
        /// Processes the expired queue.
        /// </summary>
        /// <param name="processedItems">The processed items.</param>
        private void ProcessExpiredQueue(List<MoveToAlumniCompanyQueueProcessStatus> processedItems)
        {
            var queues = _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.GetExpiredQueues();
            if (queues != null && queues.Count > 0)
            {
                foreach (var queue in queues)
                {
                    var companyId = _moveToAlumniCompanyUnitOfWork.AppUserRepository.GetCompanyId(queue.UserId);
                    _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(queue.Id, AlumniUserMoveQueueStatus.CancelLinkExpired);
                    LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyEmailAddressVerificationFailed, UserId = queue.UserId, CompanyId = companyId, Remark = $"{ResponseStatus.LinkExpired} (from service)" });
                    processedItems.Add(new MoveToAlumniCompanyQueueProcessStatus { QueueId = queue.Id, UserId = queue.UserId, Status = ResponseStatus.LinkExpired });
                }
            }
        }

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="processedItems">The processed items.</param>
        /// <returns>
        /// Returns Bytes
        /// </returns>
        private byte[] GenerateReport(List<MoveToAlumniCompanyQueueProcessStatus> processedItems)
        {
            byte[] reportData = null;
            using (var memoryStream = new MemoryStream())
            {
                var writer = new StreamWriter(memoryStream);
                writer.Write($"{TextResourceManager.GetResource(TextResourceKeys.Id, UiCultureCode)},{TextResourceManager.GetResource(TextResourceKeys.UserId, UiCultureCode)},{TextResourceManager.GetResource(TextResourceKeys.Status, UiCultureCode)}");
                foreach (var item in processedItems)
                {
                    writer.Write(Environment.NewLine);
                    writer.Write($"{item.QueueId.ToString(CultureInfo.InvariantCulture)},{item.UserId.ToString(CultureInfo.InvariantCulture)},{item.Status}");
                }
                writer.Flush();
                reportData = memoryStream.ToArray();
            }
            return reportData;
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] data, string fileName)
        {
            var isFileUploaded = false;
            if (data != null && data.Length > 0)
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = data,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.MoveToAlumniCompanyQueueProcessingService
                };
                try
                {
                    isFileUploaded = _batchJobReportUploader.Upload(batchReportDetails);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error(ex);
                }
            }
            return isFileUploaded;
        }

        #endregion
    }
}
