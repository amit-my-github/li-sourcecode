using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.User;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.FormattableString;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Move to alumni company manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IMoveToAlumniCompanyManager" />
    public class MoveToAlumniCompanyManager : BusinessBase, IMoveToAlumniCompanyManager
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
        /// The move user manager
        /// </summary>
        private readonly IMoveUserManager _moveUserManager;

        /// <summary>
        /// The user level access rights helper
        /// </summary>
        private readonly IUserLevelAccessRightsHelper _userLevelAccessRightsHelper;

        /// <summary>
        /// The move to alumni company unit of work
        /// </summary>
        private readonly IMoveToAlumniCompanyUnitOfWork _moveToAlumniCompanyUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveToAlumniCompanyManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="moveUserManager">The move user manager.</param>
        /// <param name="userLevelAccessRightsHelper">The user level access rights helper.</param>
        /// <param name="moveToAlumniCompanyUnitOfWork">The move to alumni company unit of work.</param>
        public MoveToAlumniCompanyManager(string subSiteCode, IMailManager mailManager, ILogger logger, ISubSiteInformation subSiteInformation, IMoveUserManager moveUserManager, IUserLevelAccessRightsHelper userLevelAccessRightsHelper, IMoveToAlumniCompanyUnitOfWork moveToAlumniCompanyUnitOfWork)
        {
            _mailManager = mailManager;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _moveUserManager = moveUserManager;
            _userLevelAccessRightsHelper = userLevelAccessRightsHelper;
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
            _moveUserManager.SubSiteCode = subSiteCode;
            _userLevelAccessRightsHelper.SubSiteCode = subSiteCode;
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
            _moveUserManager.UiCultureCode = uiCultureCode;
            _userLevelAccessRightsHelper.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Moves the user.
        /// </summary>
        /// <param name="request">The request.</param>
        public void Move(AlumniUserMoveRequest request)
        {
            if(request != null && request.AlumniUserMoveQueueId > 0)
            {
                InitializeConnectionString();
                var queueData = _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.GetQueue(request.AlumniUserMoveQueueId);
                if(queueData != null)
                {
                    var user = _moveToAlumniCompanyUnitOfWork.AppUserRepository.GetUserDetailForMove(queueData.UserId);
                    var alumniCompany = _moveToAlumniCompanyUnitOfWork.CompanyRepository.GetAlumniCompany();
                    if (user != null && alumniCompany != null)
                    {
                        var defaultLanguage = _moveToAlumniCompanyUnitOfWork.CompanyLanguageAccessRepository.GetCompanyDefaultLanguage(alumniCompany.CompID);
                        PerformCleanup(queueData.UserId);
                        RemoveOpenAccessBook(queueData.UserId);
                        UpdateUserInformation(queueData, user, alumniCompany, defaultLanguage);
                        UpdateStatusAndLog(queueData, alumniCompany.CompID);
                        SendMoveNotification(queueData, defaultLanguage);
                        SendPassword(queueData, defaultLanguage);
                        _moveUserManager.ExpireUserCache(queueData.UserId);
                    }
                }
            }
        }              

        /// <summary>
        /// Initializes the connection string.
        /// </summary>
        private void InitializeConnectionString()
        {
            _moveToAlumniCompanyUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _moveToAlumniCompanyUnitOfWork.NewsletterRecipientRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _moveToAlumniCompanyUnitOfWork.NewsletterExternalRecipientRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _moveToAlumniCompanyUnitOfWork.SharedAlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _moveToAlumniCompanyUnitOfWork.ShareAlertDeptRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _moveToAlumniCompanyUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
        }

        /// <summary>
        /// Performs the cleanup.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void PerformCleanup(int userId)
        {
            _moveUserManager.DeletePreviousDetailsOfUser(userId);
            _moveToAlumniCompanyUnitOfWork.AppUserRoleRepository.DeleteAllUserRolesByUserId(userId);
            _moveToAlumniCompanyUnitOfWork.FeatureUserAccessRepository.DeleteFeatureUserAccessByUserIds(new List<int> { userId });

            _moveToAlumniCompanyUnitOfWork.SharedDossierRepository.Delete(userId);
            _moveToAlumniCompanyUnitOfWork.SharedDossierRepository.DeleteDossierByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.SharedDossierRepository.DeleteDepartmentSharing(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.NewsletterRecipientRepository.Delete(userId);
            _moveToAlumniCompanyUnitOfWork.NewsletterRecipientRepository.DeleteDossierByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.NewsletterRecipientRepository.DeleteDepartmentByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.NewsletterExternalRecipientRepository.DeleteByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.DossierRepository.SetDossierAsPrivate(userId);

            _moveToAlumniCompanyUnitOfWork.SharedAlertRepository.Delete(userId);
            _moveToAlumniCompanyUnitOfWork.SharedAlertRepository.DeleteByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.ShareAlertDeptRepository.DeleteDepartmentSharing(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.AlertRepository.SetAlertAsPrivate(userId);

            _moveToAlumniCompanyUnitOfWork.PreSelectionProfilesRepository.DeleteSharePreSelectionProfilesByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.PreSelectionProfilesRepository.DeleteSharePreSelectionProfilesUserByCustomFilterId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.PreSelectionProfilesRepository.DeleteShareCustomFilterProfileDepartmentByUserId(new List<int> { userId });
            _moveToAlumniCompanyUnitOfWork.PreSelectionProfilesRepository.SetPreSelectionProfileAsPrivate(userId);
        }

        /// <summary>
        /// Removes the open access book.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void RemoveOpenAccessBook(int userId)
        {
            var user = _moveToAlumniCompanyUnitOfWork.AppUserRepository.GetAffiliationTypeOfUser(userId);
            if (user != null)
            {
                var universityUserType = UniversityUserAffiliationHelper.GetUniversityUserType(user.AffiliationType, user.UniversityEmployeeType);
                if(string.Equals(universityUserType, OpenAccessType.Teacher, StringComparison.OrdinalIgnoreCase) || string.Equals(universityUserType, OpenAccessType.Employee, StringComparison.OrdinalIgnoreCase))
                {
                    var orders = _moveToAlumniCompanyUnitOfWork.BookshopOrderRepository.GetOpenAccessBooks(userId);
                    if(orders != null && orders.Count > 0)
                    {
                        var productIds = orders.Select(x => x.ProductId).ToList();
                        _userLevelAccessRightsHelper.DeleteAccessOfBooks(userId, productIds, UserLevelAccessAddedFrom.MoveToAlumniCompany);

                        var orderIds = orders.Select(x => x.BookshopOrderId).Distinct().ToList();
                        foreach (var orderId in orderIds)
                        {
                            var order = orders.First(x => x.BookshopOrderId == orderId);
                            _moveToAlumniCompanyUnitOfWork.BookshopOrderRepository.UpdateOrderStatus(orderId, BookshopOrderStatus.AccessRevoked);
                            var logRequestData = new ApplicationUsageLog
                            {
                                EventId = EventType.OrderStatusUpdated,
                                Timestamp = DateTime.Now,
                                UserId = userId,
                                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                                LanguageCode = UiCultureCode,
                                OrderReferenceId = order.CustomerOrderReference,
                                OrderStatus = BookshopOrderStatus.AccessRevoked
                            };
                            _logger.LogApplicationUsage(logRequestData);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Updates the user information.
        /// </summary>
        /// <param name="queueData">The queue data.</param>
        /// <param name="user">The user.</param>
        /// <param name="alumniCompany">The alumni company.</param>
        /// <param name="defaultLanguage">The default language.</param>
        private void UpdateUserInformation(AlumniUserMoveQueue queueData, AppUserDTO user, CompanyDTO alumniCompany, string defaultLanguage)
        {
            var appUser = new LI.Data.Entity.AppUser
            {
                UserID = queueData.UserId,                
                CompID = alumniCompany.CompID,
                Email = queueData.EmailAddress,
                IsEmailVerified = true,
                OldEmailAddress = user.Email,
                OldSAMLSubject = user.SAMLSubject,
                UniversityCompanyId = user.CompID,
                AccountMovedOn = DateTime.Now,
                StartDate = user.StartDate,
                UserGUID = Guid.NewGuid().ToString()
            };
            if (user.StartDate.HasValue)
            {
                var startDate = user.StartDate.Value;
                if (startDate < alumniCompany.Contract_Start)
                {
                    appUser.StartDate = alumniCompany.Contract_Start;
                }
                else if (alumniCompany.Contract_End.HasValue && startDate > alumniCompany.Contract_End)
                {
                    appUser.StartDate = alumniCompany.Contract_Start;
                }
            }
            _moveToAlumniCompanyUnitOfWork.AppUserRepository.UpdateUserDetailsForAlumniCompany(appUser);            
            if (!string.IsNullOrWhiteSpace(defaultLanguage))
            {
                _moveToAlumniCompanyUnitOfWork.UserPreferencesRepository.UpdateDefaultLanguagePreference(queueData.UserId, defaultLanguage);
            }

            if (!string.IsNullOrWhiteSpace(queueData.OtherInformation))
            {
                var otherInformation = JsonConvert.DeserializeObject<MoveToAlumniCompanyOtherInformation>(queueData.OtherInformation);
                if(otherInformation != null && otherInformation.Fields.Count > 0)
                {
                    _moveToAlumniCompanyUnitOfWork.UserFieldRepository.Add(otherInformation.Fields.Select(x => new UserField { Field = x.Field, Level = x.Level, UserId = queueData.UserId }).ToList());
                }
            }
        }

        /// <summary>
        /// Sends the password.
        /// </summary>
        /// <param name="queueData">The queue data.</param>
        /// <param name="defaultLanguage">The default language.</param>
        private void SendPassword(AlumniUserMoveQueue queueData, string defaultLanguage)
        {
            var newPassword = Core.Text.PasswordGenerator.GeneratePassword();
            var appUser = new AppUserDTO
            {
                UserID = queueData.UserId,
                Password = CryptoServiceProvider.CreatePbkdf2Hash(newPassword),
                Status = UserStatusCode.Released,
                InvLogOnCount = 0
            };
            _moveToAlumniCompanyUnitOfWork.AppUserRepository.UpdateUserDetailsForGeneratedPassword(appUser);
            var templatePlaceholder = new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.UserEmail, queueData.EmailAddress},
                    {Core.Common.Constants.Placeholder.Password, newPassword}
                };
            _mailManager.TemplateKey = Core.Common.Constants.Template.UserGeneratePassword;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.UiCultureCode = !string.IsNullOrWhiteSpace(defaultLanguage) ? defaultLanguage : UiCultureCode;
            _mailManager.SetTemplate();
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = queueData.EmailAddress
            };
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Sends the move notification.
        /// </summary>
        /// <param name="queueData">The queue data.</param>
        /// <param name="defaultLanguage">The default language.</param>
        private void SendMoveNotification(AlumniUserMoveQueue queueData, string defaultLanguage)
        {
            _mailManager.TemplateKey = Core.Common.Constants.Template.MoveToAlumniCompanyAccountMoved;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string>();
            _mailManager.UiCultureCode = !string.IsNullOrWhiteSpace(defaultLanguage) ? defaultLanguage : UiCultureCode;
            _mailManager.SetTemplate();
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = queueData.EmailAddress
            };
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Updates the status and log.
        /// </summary>
        /// <param name="queueData">The queue data.</param>
        /// <param name="companyId">The company identifier.</param>
        private void UpdateStatusAndLog(AlumniUserMoveQueue queueData, int companyId)
        {
            _moveToAlumniCompanyUnitOfWork.AlumniUserMoveQueueRepository.UpdateStatus(queueData.Id, AlumniUserMoveQueueStatus.Done);
            LogSecurityEvent(new SecurityLog { EventId = EventType.MoveToAlumniCompanyAccountMoved, UserId = queueData.UserId, CompanyId = companyId, Remark = Invariant($"Queue ID={queueData.Id}") });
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

        #endregion
    }
}
