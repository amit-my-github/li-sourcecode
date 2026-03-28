using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Activate user account class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IActivateUserAccount" />
    public class ActivateUserAccount : BusinessBase, IActivateUserAccount
    {
        #region Member variables

        /// <summary>
        /// The activate user account unit of work
        /// </summary>
        private readonly IActivateUserAccountUnitOfWork _activateUserAccountUnitOfWork;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The dependency adjustment
        /// </summary>
        private readonly IDependencyAdjustment _dependencyAdjustment;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private readonly IUserDetailProvider _userDetailProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        /// <summary>
        /// Gets the email regex.
        /// </summary>
        /// <value>
        /// The email regex.
        /// </value>
        private static Regex EmailRegex
        {
            get { return new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60)); }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivateUserAccount" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="activateUserAccountUnitOfWork">The activate user account unit of work.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="dependencyAdjustment">The dependency adjustment.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="batchJobProvider">The batch job provider</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        /// <param name="batchJobManger">The batch job manger.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public ActivateUserAccount(string subSiteCode, IActivateUserAccountUnitOfWork activateUserAccountUnitOfWork, IMailManager mailManager, IDependencyAdjustment dependencyAdjustment, ISubSiteInformation subSiteInformation, IBatchJobProvider batchJobProvider, IUserDetailProvider userDetailProvider, IBatchJobManager batchJobManger, IBatchJobReportUploader batchJobReportUploader)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _activateUserAccountUnitOfWork = activateUserAccountUnitOfWork;
            _mailManager = mailManager;
            _dependencyAdjustment = dependencyAdjustment;
            _subSiteInformation = subSiteInformation;
            _batchJobProvider = batchJobProvider;
            _userDetailProvider = userDetailProvider;
            _batchJobManager = batchJobManger;
            _batchJobReportUploader = batchJobReportUploader;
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
            _dependencyAdjustment.SubSiteCode = subSiteCode;
            _batchJobProvider.SubSiteCode = subSiteCode;
            _userDetailProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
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
            _dependencyAdjustment.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _userDetailProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the activate user accounts.
        /// </summary>
        /// <returns>
        /// Returns Activate user response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.User.ActivateUserResponse.set_Message(System.String)")]
        public ActivateUserResponse GetActivateUserAccounts()
        {
            var activateUserResponse = new ActivateUserResponse();
            if (_batchJobProvider.GetStatus(BatchJobCodes.ActiveUserAccountsService))
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.ActiveUserAccountsService
                };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                var activatedUserAccounts = Activate();
                if (activatedUserAccounts != null && activatedUserAccounts.Count > 0)
                {
                    activateUserResponse.ActivateUsers.AddRange(activatedUserAccounts);
                    var reportData = GenerateReport(activatedUserAccounts);
                    var fileName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Txt);
                    var isFileUploaded = UploadReport(reportData, fileName);
                    batchJobRunData.FileName = fileName;
                    batchJobRunData.IsFileUploaded = isFileUploaded;
                }
                else
                {
                    activateUserResponse.Message = ResponseStatus.UserNotFound;
                }
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            }
            else
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.ActiveUserAccountsService,
                    Status = BatchJobExecutionStatus.Inactive,
                    EndTime = DateTime.Now
                };
                activateUserResponse.Message = ResponseStatus.BatchJobNotActive;
                _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            }
           
            return activateUserResponse;
        }

        /// <summary>
        /// Activates this instance.
        /// </summary>
        /// <returns>
        /// Returns activated user accounts.
        /// </returns>
        private ICollection<ActivatedUserAccount> Activate()
        {
            var activatedUserAccounts = new List<ActivatedUserAccount>();
            _activateUserAccountUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var futureUsers = _activateUserAccountUnitOfWork.AppUserRepository.GetFutureUsers();
            var activateUsers = new List<ActivateUser>();
            if (futureUsers.HasData())
            {
                activateUsers.AddRange(futureUsers.Tables[0].Rows.Cast<DataRow>().Select(item => new { item, isFutureUser = IsFutureUser(item.Field<DateTime?>("StartDate"), item.Field<DateTime?>("ContractStartDate")) }).Where(data => data.isFutureUser).Select(data => new ActivateUser
                {
                    UserId = data.item.Field<int>("UserId"),
                    CompanyId = data.item.Field<int>("CompanyId"),
                    Department = data.item.Field<string>("Department"),
                    FullName = data.item.Field<string>("FullName"),
                    Email = data.item.Field<string>("Email"),
                    CompanyName = data.item.Field<string>("CompanyName"),
                    UserSsoStatus = data.item.Field<string>("UserSsoStatus"),
                    CompanySsoStatus = data.item.Field<bool>("CompanySsoStatus"),
                    SubscriptionType = data.item.Field<string>("SubscriptionType"),
                    IsIgnoreSso = data.item.Field<bool>("IsIgnoreSso"),
                    VerifiedEmail = data.item.Field<string>("VerifiedEmail"),
                    IsSsoPasswordGenerated = data.item.Field<bool?>("IsSsoPasswordGenerated"),
                    IsMailtoAdmin = data.item.Field<bool>("IsMailToAdmins"),
                    Status = UserStatusCode.NotYetActive
                }));
                if (activateUsers.HasItem())
                {
                    activatedUserAccounts.AddRange(ActivateUserAccounts(activateUsers));
                }
            }
            return activatedUserAccounts;
        }

        /// <summary>
        /// Determines whether is future user based on user start date and contract start date.
        /// </summary>
        /// <param name="userStartDate">The user start date.</param>
        /// <param name="contractStartDate">The contract start date.</param>
        /// <returns>
        /// Returns <c>true</c> if future user based on user start date and contract start date; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsFutureUser(DateTime? userStartDate, DateTime? contractStartDate)
        {
            var isFutureUser = false;
            if (userStartDate.HasValue)
            {
                if (userStartDate.Value.Equals(DateTime.MinValue))
                {
                    isFutureUser = contractStartDate.HasValue && (contractStartDate.Value - DateTime.Now.Date).TotalMinutes <= 0;
                }
                else if ((userStartDate.Value - DateTime.Now.Date).TotalDays <= 0)
                {
                    isFutureUser = contractStartDate.HasValue && (contractStartDate.Value - DateTime.Now.Date).TotalMinutes <= 0;
                }
            }
            else
            {
                isFutureUser = contractStartDate.HasValue && (contractStartDate.Value - DateTime.Now.Date).TotalMinutes <= 0;
            }
            return isFutureUser;
        }

        /// <summary>
        /// Activates the user accounts.
        /// </summary>
        /// <param name="activateUsers">The activate users.</param>
        /// <returns>
        /// Returns activated user accounts.
        /// </returns>
        private ICollection<ActivatedUserAccount> ActivateUserAccounts(IEnumerable<ActivateUser> activateUsers)
        {
            var activatedUserAccounts = new Collection<ActivatedUserAccount>();
            foreach (var activateUser in activateUsers)
            {
                UpdatePassword(activateUser);
                var userLanguage = _userDetailProvider.GetLanguage(activateUser.UserId);
                var shouldAdjustRights = false;
                if (!string.IsNullOrWhiteSpace(activateUser.VerifiedEmail))
                {
                    if (EmailRegex.IsMatch(activateUser.Email))
                    {
                        shouldAdjustRights = SendMail(activateUser, activatedUserAccounts, userLanguage);
                    }
                    else
                    {
                        AddActivateUserAccountResponseData(activatedUserAccounts, activateUser, false);
                    }
                }
                else
                {
                    _activateUserAccountUnitOfWork.AppUserRepository.UpdateUserStatusByUserId(activateUser.UserId, UserStatusCode.Released);
                    shouldAdjustRights = true;
                    AddActivateUserAccountResponseData(activatedUserAccounts, activateUser, false);
                }
                if (shouldAdjustRights)
                {
                    AdjustShareRights(activateUser);
                }

            }
            return activatedUserAccounts;
        }

        /// <summary>
        /// Updates the password.
        /// </summary>
        /// <param name="activateUser">The activate user.</param>
        private void UpdatePassword(ActivateUser activateUser)
        {
            activateUser.Password = Core.Text.PasswordGenerator.GeneratePassword();
            var userData = _activateUserAccountUnitOfWork.AppUserRepository.GetUserStatusAndSelfServiceById(activateUser.UserId);
            if (userData != null && userData.AllowSelfService && !string.IsNullOrWhiteSpace(userData.Status) && string.Equals(userData.Status, UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase))
            {
                activateUser.IsUpdateSsoUserLastActivateDate = true;
            }
            var appUser = new AppUserDTO { UserID = activateUser.UserId, Password = CryptoServiceProvider.CreatePbkdf2Hash(activateUser.Password), Status = activateUser.Status, InvLogOnCount = 0, IsSsoPasswordGenerated = activateUser.IsSsoPasswordGenerated, IsUpdateSsoUserLastActivateDate = activateUser.IsUpdateSsoUserLastActivateDate };
            _activateUserAccountUnitOfWork.AppUserRepository.UpdateUserDetailsForGeneratedPassword(appUser);
            if (userData != null && string.Equals(userData.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase))
            {
                var userSsoDetails = _activateUserAccountUnitOfWork.AppUserRepository.GetUserSsoDetails(activateUser.UserId);
                SetSsoPasswordGenerated(activateUser.UserId, !(activateUser.IsSsoPasswordGenerated.HasValue && activateUser.IsSsoPasswordGenerated.Value) && AllowPasswordGeneration(userSsoDetails.SsoPasswordGeneration, userSsoDetails.IsAllowUserLevelPasswordGeneration.HasValue && userSsoDetails.IsAllowUserLevelPasswordGeneration.Value), userSsoDetails);
            }
        }

        /// <summary>
        /// Sets the sso password generated for the specified user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="updateSsoPasswordGeneration">if set to <c>true</c> update sso password generation.</param>
        /// <param name="userSsoDetails">The user sso details.</param>
        private void SetSsoPasswordGenerated(int userId, bool updateSsoPasswordGeneration, AppUserDTO userSsoDetails)
        {
            if (userSsoDetails != null && !(userSsoDetails.IsIgnoreSSO.HasValue && userSsoDetails.IsIgnoreSSO.Value) && updateSsoPasswordGeneration)
            {
                _activateUserAccountUnitOfWork.AppUserRepository.SetSsoPasswordGenerated(userId);
            }
        }

        /// <summary>
        /// Allows the password generation.
        /// </summary>
        /// <param name="ssoPasswordGeneration">The sso password generation.</param>
        /// <param name="isAllowUserLevelPasswordGeneration">Allow user level password generation</param>
        /// <returns>
        /// Returns true if allow password generation enable otherwise return false
        /// </returns>
        private static bool AllowPasswordGeneration(string ssoPasswordGeneration, bool isAllowUserLevelPasswordGeneration)
        {
            return string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.Company) || (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.User) && isAllowUserLevelPasswordGeneration);
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="activateUser">The activate user.</param>
        /// <param name="activatedUserAccounts">The activated user accounts.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns true if mail send otherwise return false.
        /// </returns>
        private bool SendMail(ActivateUser activateUser, ICollection<ActivatedUserAccount> activatedUserAccounts, string cultureCode)
        {
            var mailData = GetMailData(activateUser, cultureCode);
            if (_mailManager.SendMail(mailData))
            {
                _activateUserAccountUnitOfWork.AppUserRepository.UpdateUserStatusByUserId(activateUser.UserId, UserStatusCode.Released);
                AddActivateUserAccountResponseData(activatedUserAccounts, activateUser, true);
                return true;
            }
            AddActivateUserAccountResponseData(activatedUserAccounts, activateUser, false);
            return false;
        }

        /// <summary>
        /// Gets the mail data.
        /// </summary>
        /// <param name="activateUser">The activate user.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns Mail data
        /// </returns>
        private MailData GetMailData(ActivateUser activateUser, string cultureCode)
        {
            var templatePlaceHolders = new Dictionary<string, string> { { Placeholder.UserEmail, activateUser.Email } };
            string templateKey;

            if (IsSsoUser(activateUser) && !activateUser.IsIgnoreSso)
            {
                templateKey = Template.SsoNewAccountCreated;
            }
            else
            {
                templatePlaceHolders.Add(Placeholder.Password, activateUser.Password);
                templateKey = Template.NewUserGeneratePassword;
            }
            var accessibleSubSites = _activateUserAccountUnitOfWork.CompanySiteAccessRepository.GetAccessibleSitesForUser(activateUser.UserId);
            var subSiteCode = string.Empty;
            if (accessibleSubSites.HasItem())
            {
                var subSiteInformation = accessibleSubSites.FirstOrDefault();
                subSiteCode = subSiteInformation != null ? subSiteInformation.Code : _subSiteInformation.GetDefaultSite().Code;
            }
            _mailManager.SubSiteCode = subSiteCode;
            _mailManager.TemplateKey = templateKey;
            _mailManager.TemplatePlaceholders = templatePlaceHolders;
            _mailManager.UiCultureCode = cultureCode;
            _mailManager.SetTemplate();
            var fromMailAddress = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode);
            var mailData = new MailData
            {
                FromEmail = fromMailAddress,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = activateUser.Email,
                Bcc = fromMailAddress
            };
            if (activateUser.IsMailtoAdmin)
            {
                var adminEmailAddresses = _activateUserAccountUnitOfWork.AppUserRepository.GetAdminEmailAddress(activateUser.Email);
                if (adminEmailAddresses.HasData())
                {
                    var adminEmailIds = adminEmailAddresses.Tables[0].Rows.Cast<DataRow>().Where(dr => EmailRegex.IsMatch(dr.Field<string>("Email"))).Select(dr => dr.Field<string>("Email")).ToList();
                    mailData.Cc = string.Join(",", adminEmailIds);
                }
            }
            return mailData;
        }

        /// <summary>
        /// Adjusts the share rights.
        /// </summary>
        /// <param name="activateUser">The activate user.</param>
        private void AdjustShareRights(ActivateUser activateUser)
        {
            var departmentName = string.IsNullOrWhiteSpace(activateUser.Department) ? TextResourceManager.GetResource(TextResourceKeys.ActivateUserAccountNoSelectionText, UiCultureCode) : activateUser.Department;
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = activateUser.UserId,
                CompanyId = activateUser.CompanyId,
                DepartmentName = departmentName,
                OldDepartmentName = departmentName,
                IsEditWithMove = false
            };
            _dependencyAdjustment.AdjustDossierAccess(dependencyAdjustmentInfo);
            _dependencyAdjustment.AdjustAlertAccess(dependencyAdjustmentInfo);
        }

        /// <summary>
        /// Adds the activate user account response data.
        /// </summary>
        /// <param name="activatedUserAccounts">The activated user accounts.</param>
        /// <param name="activateUser">The activate user.</param>
        /// <param name="isSuccess">if set to <c>true</c> is success.</param>
        private static void AddActivateUserAccountResponseData(ICollection<ActivatedUserAccount> activatedUserAccounts, ActivateUser activateUser, bool isSuccess)
        {
            activatedUserAccounts.Add(new ActivatedUserAccount
            {
                CompanyName = activateUser.CompanyName,
                Email = activateUser.Email,
                EmailStatus = isSuccess ? ResponseStatus.Success : ResponseStatus.Failure
            });
        }

        /// <summary>
        /// Determines whether the specified activate user is sso user or not.
        /// </summary>
        /// <param name="activateUser">The activate user.</param>
        /// <returns>
        /// Returns <c>true</c> if the specified activate user is sso user; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSsoUser(ActivateUser activateUser)
        {
            return !string.IsNullOrWhiteSpace(activateUser.SubscriptionType) && string.Equals(activateUser.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && activateUser.CompanySsoStatus && !string.IsNullOrWhiteSpace(activateUser.UserSsoStatus) && (string.Equals(activateUser.UserSsoStatus, CompanySsoStatusCode.MigratedSso, StringComparison.OrdinalIgnoreCase) || string.Equals(activateUser.UserSsoStatus, CompanySsoStatusCode.AutomaticSso, StringComparison.OrdinalIgnoreCase));
        }


        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="activatedUserAccounts">The activated user accounts.</param>
        /// <returns>
        /// Returns the report data.
        /// </returns>
        private byte[] GenerateReport(ICollection<ActivatedUserAccount> activatedUserAccounts)
        {
            byte[] reportData = null;
            using (var memoryStream = new MemoryStream())
            {
                var writer = new StreamWriter(memoryStream);
                if (activatedUserAccounts.HasItem())
                {
                    writer.Write(TextResourceManager.GetResource(TextResourceKeys.ActivatedUsersCountText, UiCultureCode) + ": " + activatedUserAccounts.Count.ToString(CultureInfo.InvariantCulture));
                    foreach (var activateUser in activatedUserAccounts)
                    {
                        writer.Write(Environment.NewLine);
                        writer.Write(TextResourceManager.GetResource(TextResourceKeys.Company, UiCultureCode) + ": " + activateUser.CompanyName + ", ");
                        writer.Write(TextResourceManager.GetResource(TextResourceKeys.EmailStatusReportEmailStatusHeader, UiCultureCode) + ": " + activateUser.EmailStatus + ", ");
                        writer.Write(TextResourceManager.GetResource(TextResourceKeys.Email, UiCultureCode) + ": " + activateUser.Email + ". ");
                    }

                    writer.Flush();
                    reportData = memoryStream.ToArray();
                }
            }

            return reportData;
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.ActiveUserAccountsService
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
