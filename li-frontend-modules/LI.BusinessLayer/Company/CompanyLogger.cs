using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company logger class.
    /// </summary>
    public class CompanyLogger : BusinessBase, ICompanyLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company unit of work
        /// </summary>
        private readonly ICompanyUnitOfWork _companyUnitOfWork;

        #endregion

        #region Constructors and Finalizers


        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companyUnitOfWork">The company unit of work.</param>
        public CompanyLogger(string subSiteCode, ILogger logger, ISubSiteInformation subSiteInformation, ICompanyUnitOfWork companyUnitOfWork)
        {
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _companyUnitOfWork = companyUnitOfWork;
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
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs for multiple delete user.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        public void LogForMultipleDeleteUser(ICollection<int> companyIds, int? loggedInUserId)
        {
            var userData = _companyUnitOfWork.AppUserRepository.GetUserDataForRemoveCompany(companyIds);
            if (userData.HasItem() && loggedInUserId.HasValue)
            {
                var loggedInUserDetails = _companyUnitOfWork.AppUserRepository.GetBasicInformation(loggedInUserId.Value);
                string loggedInUserCompanyName = _companyUnitOfWork.CompanyRepository.GetCompanyNameById(loggedInUserDetails.CompID);
                foreach (var appUserDto in userData)
                {
                    var logData = new ApplicationUsageLog
                    {
                        UserId = loggedInUserId,
                        EventId = EventType.UserDeleted,
                        ChangesMade = GetDeleteUserChangesMade(appUserDto),
                        Timestamp = DateTime.Now,
                        ChangesMadeByUserId = loggedInUserId,
                        SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                        CustomerCompanyId = appUserDto.CompID,
                        CustomerCompanyName = appUserDto.CompanyName,
                        AdministratorName = loggedInUserDetails.FullName,
                        AdministratorCompanyName = !string.IsNullOrWhiteSpace(loggedInUserCompanyName) ? loggedInUserCompanyName : string.Empty,
                    };
                    _logger.LogApplicationUsage(logData);
                }
            }
        }

        /// <summary>
        /// Logs for delete companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        public void LogForDeleteCompanies(ICollection<int> companyIds, int? loggedInUserId)
        {
            if (companyIds != null && companyIds.HasItem() && loggedInUserId.HasValue)
            {
                var loggedInUserDetails = _companyUnitOfWork.AppUserRepository.GetBasicInformation(loggedInUserId.Value);
                string loggedInUserCompanyName = _companyUnitOfWork.CompanyRepository.GetCompanyNameById(loggedInUserDetails.CompID);
                foreach (var companyId in companyIds)
                {
                    string companyName = _companyUnitOfWork.CompanyRepository.GetCompanyNameById(companyId);
                    var logData = new ApplicationUsageLog
                    {
                        UserId = loggedInUserId,
                        EventId = EventType.CompanyDeleted,
                        ChangesMade = string.Format(CultureInfo.InvariantCulture, "{0}{1}", "Remove company", UsageLoggingControlCharacters.Linefeed),
                        Timestamp = DateTime.Now,
                        ChangesMadeByUserId = loggedInUserId,
                        SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                        CustomerCompanyId = companyId,
                        CustomerCompanyName = companyName,
                        AdministratorName = loggedInUserDetails.FullName,
                        AdministratorCompanyName = !string.IsNullOrWhiteSpace(loggedInUserCompanyName) ? loggedInUserCompanyName : string.Empty,
                    };
                    _logger.LogApplicationUsage(logData);
                }
            }
        }

        /// <summary>
        /// Changes made for add company.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>
        /// Returns changes made string for add company.
        /// </returns>
        public string ChangesMadeForAddCompany(CompanyDetails companyDetail)
        {
            var changeString = new StringBuilder();
            changeString.Append(CompanyLoggingInfo.AddCompany + UsageLoggingControlCharacters.Linefeed);
            if (companyDetail != null)
            {
                changeString.Append(ChangeContractString(companyDetail, true));
                changeString.Append(ChangePrimaryContactDetails(companyDetail.PrimaryContact, true));
                changeString.Append(UsageLoggingControlCharacters.Linefeed);
                changeString.Append(ChangesMadeInBillingInformation(companyDetail.BillingInformation, true));
                changeString.Append(UsageLoggingControlCharacters.Linefeed);
                changeString.Append(ChangeCompanyOptionStringForAddCompany(companyDetail.CompanyOptions));
            }
            return changeString.ToString();
        }

        /// <summary>
        /// Companies the logging.
        /// </summary>
        /// <param name="isNewCompany">if set to <c>true</c> [is new company].</param>
        /// <param name="changesMade">The changes made.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="companyDetailsHistory">The company details history.</param>
        public void CompanyLogging(bool isNewCompany, string changesMade, CompanyDetails companyDetail, Data.Entity.Company companyDetailsHistory)
        {
            if (companyDetail != null && companyDetail.LoggedInUserId.HasValue && companyDetail.Id.HasValue)
            {
                var userDetails = _companyUnitOfWork.AppUserRepository.GetBasicInformation(companyDetail.LoggedInUserId.Value);
                if (!isNewCompany)
                {
                    if (companyDetailsHistory != null && ValidateContractDetailsChange(companyDetailsHistory, companyDetail))
                    {
                        var logChangeContractDetails = new ApplicationUsageLog
                        {
                            EventId = EventType.ChangeContractDetails,
                            UserId = companyDetail.LoggedInUserId,
                            ChangesMadeByUserId = companyDetail.LoggedInUserId,
                            ChangesMade = ChangeContractString(companyDetail, false),
                            Timestamp = DateTime.Now,
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                            AdministratorName = userDetails != null ? userDetails.FullName : string.Empty,
                            AdministratorCompanyName = userDetails != null ? _companyUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompID).Name : string.Empty,
                            CustomerCompanyName = companyDetail.Name,
                            CustomerCompanyId = companyDetail.Id.Value
                        };
                        _logger.LogApplicationUsage(logChangeContractDetails);
                    }
                    if (companyDetailsHistory != null && ValidatePrimaryContractDetailsChange(companyDetailsHistory, companyDetail.PrimaryContact))
                    {
                        var logChangePrimaryContactDetails = new ApplicationUsageLog
                        {
                            EventId = EventType.ChangePrimaryContactDetails,
                            UserId = companyDetail.LoggedInUserId,
                            ChangesMadeByUserId = companyDetail.LoggedInUserId,
                            ChangesMade = ChangePrimaryContactDetails(companyDetail.PrimaryContact, false),
                            Timestamp = DateTime.Now,
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                            AdministratorName = userDetails != null ? userDetails.FullName : string.Empty,
                            AdministratorCompanyName = userDetails != null ? _companyUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompID).Name : string.Empty,
                            CustomerCompanyName = companyDetail.Name,
                            CustomerCompanyId = companyDetail.Id.Value
                        };
                        _logger.LogApplicationUsage(logChangePrimaryContactDetails);
                    }
                    if (companyDetailsHistory != null && ValidateBillingInformationChange(companyDetailsHistory, companyDetail.BillingInformation))
                    {
                        companyDetail.BillingInformation.CompanyId = companyDetail.Id.Value;
                        companyDetail.BillingInformation.UserId = companyDetail.LoggedInUserId ?? 0;
                        LogChangesMadeInBillingInformation(companyDetail.Name, userDetails, companyDetail.BillingInformation);
                    }
                    string oldPublisherName = _companyUnitOfWork.PublisherRepository.GetPublisherName(companyDetailsHistory?.PublisherID);
                    string newPublisherName = _companyUnitOfWork.PublisherRepository.GetPublisherName(companyDetail.PublisherId);
                    var changeCompanyOptions = ChangeCompanyOptionStringForEditCompany(companyDetailsHistory, companyDetail.CompanyOptions, oldPublisherName, newPublisherName);
                    if (!string.IsNullOrWhiteSpace(changeCompanyOptions))
                    {
                        var logChangeCompanyOptionDetails = new ApplicationUsageLog
                        {
                            EventId = EventType.ChangeCompanyOptionsDetails,
                            UserId = companyDetail.LoggedInUserId,
                            ChangesMadeByUserId = companyDetail.LoggedInUserId,
                            ChangesMade = CompanyLoggingInfo.EditCompanyIndicatorDetails + UsageLoggingControlCharacters.Linefeed + changeCompanyOptions,
                            Timestamp = DateTime.Now,
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                            AdministratorName = userDetails != null ? userDetails.FullName : string.Empty,
                            AdministratorCompanyName = userDetails != null ? _companyUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompID).Name : string.Empty,
                            CustomerCompanyName = companyDetail.Name,
                            CustomerCompanyId = companyDetail.Id.Value
                        };
                        _logger.LogApplicationUsage(logChangeCompanyOptionDetails);
                    }
                }
                var logData = new ApplicationUsageLog
                {
                    EventId = isNewCompany ? EventType.CompanyCreated : EventType.CompanyEdited,
                    UserId = companyDetail.LoggedInUserId,
                    ChangesMadeByUserId = companyDetail.LoggedInUserId,
                    ChangesMade = changesMade + UsageLoggingControlCharacters.Linefeed + ChangeLanguageAccessDetails(companyDetail.CompanyLanguageAccesses),
                    Timestamp = DateTime.Now,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    AdministratorName = userDetails != null ? userDetails.FullName : string.Empty,
                    AdministratorCompanyName = userDetails != null ? _companyUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompID).Name : string.Empty,
                    CustomerCompanyName = companyDetail.Name,
                    CustomerCompanyId = companyDetail.Id.Value
                };
                _logger.LogApplicationUsage(logData);
            }
        }

        /// <summary>
        /// Logs the changes made in billing information.
        /// </summary>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="userDetails">The user details.</param>
        /// <param name="billingInformation">The billing information.</param>
        public void LogChangesMadeInBillingInformation(string companyName, AppUserDTO userDetails, BillingInformation billingInformation)
        {
            var logChangedBillingInformation = new ApplicationUsageLog
            {
                EventId = EventType.ChangedBillingInformation,
                UserId = billingInformation.UserId,
                ChangesMadeByUserId = billingInformation.UserId,
                ChangesMade = ChangesMadeInBillingInformation(billingInformation, false),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                AdministratorName = userDetails != null ? userDetails.FullName : string.Empty,
                AdministratorCompanyName = userDetails != null ? _companyUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompID).Name : string.Empty,
                CustomerCompanyName = companyName,
                CustomerCompanyId = billingInformation.CompanyId
            };
            _logger.LogApplicationUsage(logChangedBillingInformation);
        }

        /// <summary>
        /// Validates the billing information change.
        /// </summary>
        /// <param name="oldBillingInfo">The old billing information.</param>
        /// <param name="newBillingInfo">The new billing information.</param>
        /// <returns>
        /// Return true if billing information changed; Otherwise, false.
        /// </returns>
        public bool ValidateBillingInformationChange(Data.Entity.Company oldBillingInfo, BillingInformation newBillingInfo)
        {
            bool isValidate = false;
            if (!string.Equals(oldBillingInfo.InvoiceAddress, newBillingInfo.Address, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(oldBillingInfo.InvoicePostCode, newBillingInfo.Postcode, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(oldBillingInfo.InvoiceCity, newBillingInfo.City, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(oldBillingInfo.InvoiceEmailAddress, newBillingInfo.EmailAddress, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            return isValidate;
        }

        /// <summary>
        /// Gets the delete user changes made.
        /// </summary>
        /// <param name="appUserDto">The application user dto.</param>
        /// <returns>Returns Log of removed user</returns>
        private string GetDeleteUserChangesMade(AppUserDTO appUserDto)
        {
            var changesMade = new StringBuilder();
            changesMade.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", UserLoggingInfo.RemoveUser, UsageLoggingControlCharacters.Linefeed, UserLoggingInfo.UserId, appUserDto.UserID);
            changesMade.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", UserLoggingInfo.UserName, appUserDto.FullName);
            changesMade.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", ", ", UserLoggingInfo.EmailAddress, appUserDto.Email, UsageLoggingControlCharacters.Linefeed);
            changesMade.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", ", ", UserLoggingInfo.TotalPaidAccounts, _companyUnitOfWork.AppUserRepository.GetUserCountByCompany(appUserDto.CompID), UsageLoggingControlCharacters.Linefeed);
            changesMade.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", UserLoggingInfo.TotalFreeAccounts, _companyUnitOfWork.AppUserRepository.GetFreeUserCountByCompany(appUserDto.CompID));
            return changesMade.ToString();
        }

        /// <summary>
        /// Validates the contract details change.
        /// </summary>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>Returns boolean value for contract details change.</returns>
        private static bool ValidateContractDetailsChange(Data.Entity.Company companyDetailsHistory, CompanyDetails companyDetail)
        {
            bool isValidate = false;
            if (companyDetailsHistory != null)
            {
                if (!string.Equals(companyDetailsHistory.ContractAgreements, companyDetail.ContractAgreements, StringComparison.OrdinalIgnoreCase))
                {
                    isValidate = true;
                }
                else if (companyDetailsHistory.MaxUsers != companyDetail.MaxUsers)
                {
                    isValidate = true;
                }
                else if (companyDetailsHistory.Contract_Start != DateTime.MinValue && companyDetailsHistory.Contract_Start != companyDetail.ContractStartDate)
                {
                    isValidate = true;
                }
                else if (companyDetailsHistory.Contract_End != DateTime.MinValue && companyDetailsHistory.Contract_End != companyDetail.ContractEndDate)
                {
                    isValidate = true;
                }
                else if (!string.Equals(companyDetailsHistory.CompanyType, companyDetail.CompanyType, StringComparison.OrdinalIgnoreCase))
                {
                    isValidate = true;
                }
                else if (!string.Equals(companyDetailsHistory.PilotType, companyDetail.PilotType, StringComparison.OrdinalIgnoreCase))
                {
                    isValidate = true;
                }
            }
            return isValidate;
        }

        /// <summary>
        /// Validates the primary contract details change.
        /// </summary>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="primaryContactDetail">The primary contact detail.</param>
        /// <returns>Return boolen value for primary contact detail change.</returns>
        private static bool ValidatePrimaryContractDetailsChange(Data.Entity.Company companyDetailsHistory, CompanyContactDetail primaryContactDetail)
        {
            bool isValidate = false;
            if (!string.Equals(companyDetailsHistory.ConPerName, primaryContactDetail.Name, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(companyDetailsHistory.City, primaryContactDetail.City, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(companyDetailsHistory.PhoneNo, primaryContactDetail.PhoneNo, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(companyDetailsHistory.Address, primaryContactDetail.Address, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(companyDetailsHistory.PriContPerEmailAdd, primaryContactDetail.EmailAddress, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(companyDetailsHistory.PriContPerFunction, primaryContactDetail.FunctionArea, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            else if (!string.Equals(companyDetailsHistory.Postcode, primaryContactDetail.Postcode, StringComparison.OrdinalIgnoreCase))
            {
                isValidate = true;
            }
            return isValidate;
        }

        /// <summary>
        /// Changes the contract string.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="isNewCompany">if set to <c>true</c> is new company.</param>
        /// <returns>Returns change contract string.</returns>
        private static string ChangeContractString(CompanyDetails companyDetail, bool isNewCompany)
        {
            var changeString = new StringBuilder();
            if (isNewCompany)
            {
                changeString.Append(CompanyLoggingInfo.LiContractDetails + UsageLoggingControlCharacters.Linefeed);
            }
            else
            {
                changeString.Append(CompanyLoggingInfo.ChangeLiContract + UsageLoggingControlCharacters.Linefeed);
            }
            changeString.Append(CompanyLoggingInfo.StartDate + companyDetail.ContractStartDate.ToString(CultureInfo.InvariantCulture));
            changeString.Append(", " + CompanyLoggingInfo.EndDate + (companyDetail.ContractEndDate.HasValue ? companyDetail.ContractEndDate.Value.ToString(CultureInfo.InvariantCulture) : string.Empty));
            changeString.Append(", " + CompanyLoggingInfo.MaxUsers + companyDetail.MaxUsers.ToString(CultureInfo.InvariantCulture));
            if (isNewCompany)
            {
                if (!string.IsNullOrWhiteSpace(companyDetail.ContractAgreements))
                {
                    changeString.Append(", " + CompanyLoggingInfo.ContractNotes + companyDetail.ContractAgreements);
                }
                else
                {
                    changeString.Append(UsageLoggingControlCharacters.Linefeed);
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(companyDetail.ContractAgreements))
                {
                    changeString.Append(", " + CompanyLoggingInfo.ContractNotes + companyDetail.ContractAgreements);
                }
            }
            changeString.Append(UsageLoggingControlCharacters.Linefeed);
            CheckCustomerTypeChanges(companyDetail, isNewCompany, changeString);
            return changeString.ToString();
        }

        /// <summary>
        /// Checks the customer type changes.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="isNewCompany">true, if a company is new else false.</param>
        /// <param name="changeString">The change string.</param>
        private static void CheckCustomerTypeChanges(CompanyDetails companyDetail, bool isNewCompany, StringBuilder changeString)
        {
            if (isNewCompany)
            {
                changeString.Append(CompanyLoggingInfo.CustomerTypeDetail + UsageLoggingControlCharacters.Linefeed);
            }
            else
            {
                changeString.Append(CompanyLoggingInfo.ChangesInCustomerType + UsageLoggingControlCharacters.Linefeed);
            }
            changeString.Append(CompanyLoggingInfo.CompanyType + companyDetail.CompanyType);
            if (!string.IsNullOrWhiteSpace(companyDetail.PilotType))
            {
                changeString.Append(", " + CompanyLoggingInfo.PilotType + companyDetail.PilotType);
            }
            changeString.Append(UsageLoggingControlCharacters.Linefeed);
        }

        /// <summary>
        /// Changes the primary contact details.
        /// </summary>
        /// <param name="primaryContactDetail">The primary contact detail.</param>
        /// <param name="isNewCompany">if set to <c>true</c> is new company.</param>
        /// <returns>Returns change primary contact detail string.</returns>
        private static string ChangePrimaryContactDetails(CompanyContactDetail primaryContactDetail, bool isNewCompany)
        {
            var changeString = new StringBuilder();
            if (isNewCompany)
            {
                changeString.Append(CompanyLoggingInfo.PrimaryContactDetails + UsageLoggingControlCharacters.Linefeed);
            }
            else
            {
                changeString.Append(CompanyLoggingInfo.ChangePrimaryContact + UsageLoggingControlCharacters.Linefeed);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.Name))
            {
                changeString.Append(CompanyLoggingInfo.Name + primaryContactDetail.Name);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.FunctionArea))
            {
                changeString.Append(", " + CompanyLoggingInfo.CompFunction + primaryContactDetail.FunctionArea);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.PhoneNo))
            {
                changeString.Append(", " + CompanyLoggingInfo.Telephone + primaryContactDetail.PhoneNo);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.EmailAddress))
            {
                changeString.Append(", " + CompanyLoggingInfo.EmailAddress + primaryContactDetail.EmailAddress);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.Address))
            {
                changeString.Append(", " + CompanyLoggingInfo.PostAddress + primaryContactDetail.Address);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.Postcode))
            {
                changeString.Append(", " + CompanyLoggingInfo.Postcode + primaryContactDetail.Postcode);
            }
            if (!string.IsNullOrWhiteSpace(primaryContactDetail.City))
            {
                changeString.Append(", " + CompanyLoggingInfo.Town + primaryContactDetail.City);
            }
            return changeString.ToString();
        }

        /// <summary>
        /// Changes the company option string for add company.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <returns>Returns change company option string for add company</returns>
        private static string ChangeCompanyOptionStringForAddCompany(CompanyOption companyOption)
        {
            var changeString = new StringBuilder();
            changeString.Append(CompanyLoggingInfo.AddCompanyIndicatorDetails + UsageLoggingControlCharacters.Linefeed);
            ChangeCompanyOptionStringForAddCompanyFirstBlock(companyOption, changeString);
            ChangeCompanyOptionStringForAddCompanySecondBlock(companyOption, changeString);
            ChangeCompanyOptionStringForAddCompanyThirdBlock(companyOption, changeString);
            return changeString.ToString();
        }

        /// <summary>
        /// Changes the company option string for add company first block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForAddCompanyFirstBlock(CompanyOption companyOption, StringBuilder changeString)
        {
            if (companyOption.SendBlockNotification)
            {
                changeString.Append(CompanyLoggingInfo.SendBlockNotificationIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.EnableEnhancedInternalKnowhowAccess)
            {
                changeString.Append(CompanyLoggingInfo.EnableEnhancedInternalKnowhowAccessIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsDisplayKnowhowOnPhp)
            {
                changeString.Append(CompanyLoggingInfo.DisplayKnowhowOnPhpIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the company option string for add company second block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForAddCompanySecondBlock(CompanyOption companyOption, StringBuilder changeString)
        {
            if (companyOption.IsAllowSelfService)
            {
                changeString.Append(CompanyLoggingInfo.AllowSelfServiceIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsSendUserMailsForPilot)
            {
                changeString.Append(CompanyLoggingInfo.SendUserMailsForPilotIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsExcludeKluwerAccessRightsCheck)
            {
                changeString.Append(CompanyLoggingInfo.ExcludeKluwerAccessRightsCheckIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowInternalContent)
            {
                changeString.Append(CompanyLoggingInfo.AllowInternalContentIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the company option string for add company third block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForAddCompanyThirdBlock(CompanyOption companyOption, StringBuilder changeString)
        {
            if (companyOption.EnableHelpdeskChat)
            {
                changeString.Append(CompanyLoggingInfo.EnableHelpdeskChatIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowReportingToPublisher)
            {
                changeString.Append(CompanyLoggingInfo.AllowReportingToPublisherIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsNoAutocorrectKluwerAccessRights)
            {
                changeString.Append(CompanyLoggingInfo.AutocorrectKluwerAccessRightsIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.NotifyInternalNews)
            {
                changeString.Append(CompanyLoggingInfo.NotifyInternalNewsIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsUseKluwerEip)
            {
                changeString.Append(CompanyLoggingInfo.UseKluwerEipIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsMailtoAdmins)
            {
                changeString.Append(CompanyLoggingInfo.MailtoAdminsIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowAccountDeactivation)
            {
                changeString.Append(CompanyLoggingInfo.AllowAccountDeactivationIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.AllowInterCompanyDossierSharing)
            {
                changeString.Append(CompanyLoggingInfo.AllowInterCompanyDossierSharingIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.LogVisitedDocumentAndSource)
            {
                changeString.Append(CompanyLoggingInfo.LogVisitedDocumentAndSourceIndicator + CompanyLoggingInfo.AccessOn + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the company option string for edit company.
        /// </summary>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="companyOption">The company option.</param>
        /// <param name="oldPublisherName">The old publisher detail.</param>
        /// <param name="newPublisherName">The new publisher details.</param>
        /// <returns>Returns change company option string for edit company</returns>
        private static string ChangeCompanyOptionStringForEditCompany(Data.Entity.Company companyDetailsHistory, CompanyOption companyOption, string oldPublisherName, string newPublisherName)
        {
            var changeString = new StringBuilder();
            ChangeCompanyOptionStringForEditCompanyFirstBlock(companyOption, companyDetailsHistory, changeString);
            ChangeCompanyOptionStringForEditCompanySecondBlock(companyOption, companyDetailsHistory, changeString);
            ChangeCompanyOptionStringForEditCompanyThirdBlock(companyOption, companyDetailsHistory, changeString);
            ChangeCompanyOptionStringForEditCompanyFourthBlock(companyOption, companyDetailsHistory, changeString);
            ChangePublisherDetailForEditCompany(changeString, oldPublisherName, newPublisherName);
            return changeString.ToString();
        }

        /// <summary>
        /// Changes the company option string for change publisher detail for edit company.
        /// </summary>
        /// <param name="changeString">The change string.</param>
        /// <param name="oldPublisherName">The old publisher detail.</param>
        /// <param name="newPublisherName">The new publisher details.</param>
        /// <returns>Returns change company option string for edit company</returns>
        private static void ChangePublisherDetailForEditCompany(StringBuilder changeString, string oldPublisherName, string newPublisherName)
        {
            if (!string.Equals(oldPublisherName, newPublisherName, StringComparison.OrdinalIgnoreCase) && ((!string.IsNullOrWhiteSpace(oldPublisherName) && !string.IsNullOrWhiteSpace(newPublisherName)) || string.IsNullOrWhiteSpace(oldPublisherName)))
            {
                changeString.Append(CompanyLoggingInfo.PublisherName + oldPublisherName + CompanyLoggingInfo.To + CompanyLoggingInfo.PublisherName + newPublisherName);
            }
        }

        /// <summary>
        /// Changes the company option string for edit company first block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForEditCompanyFirstBlock(CompanyOption companyOption, Data.Entity.Company companyDetailsHistory, StringBuilder changeString)
        {
            if (companyOption.SendBlockNotification != companyDetailsHistory.SendBlockNotification)
            {
                changeString.Append(CompanyLoggingInfo.SendBlockNotificationIndicator + (companyOption.SendBlockNotification ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.EnableEnhancedInternalKnowhowAccess != companyDetailsHistory.EnableEnhancedInternalKnowHowAccess)
            {
                changeString.Append(CompanyLoggingInfo.EnableEnhancedInternalKnowhowAccessIndicator + (companyOption.EnableEnhancedInternalKnowhowAccess ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the company option string for edit company second block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForEditCompanySecondBlock(CompanyOption companyOption, Data.Entity.Company companyDetailsHistory, StringBuilder changeString)
        {
            if (companyOption.IsDisplayKnowhowOnPhp != companyDetailsHistory.IsDisplayKnowhowOnPhp)
            {
                changeString.Append(CompanyLoggingInfo.DisplayKnowhowOnPhpIndicator + (companyOption.IsDisplayKnowhowOnPhp ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowSelfService != companyDetailsHistory.AllowSelfService)
            {
                changeString.Append(CompanyLoggingInfo.AllowSelfServiceIndicator + (companyOption.IsAllowSelfService ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsSendUserMailsForPilot != companyDetailsHistory.IsSendUserMailsForPilot)
            {
                changeString.Append(CompanyLoggingInfo.SendUserMailsForPilotIndicator + (companyOption.IsSendUserMailsForPilot ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the company option string for edit company third block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForEditCompanyThirdBlock(CompanyOption companyOption, Data.Entity.Company companyDetailsHistory, StringBuilder changeString)
        {
            if (companyOption.IsExcludeKluwerAccessRightsCheck != companyDetailsHistory.IsExcludeKluwerAccessRightsCheck)
            {
                changeString.Append(CompanyLoggingInfo.ExcludeKluwerAccessRightsCheckIndicator + (companyOption.IsExcludeKluwerAccessRightsCheck ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowInternalContent != companyDetailsHistory.IsAllowInternalContent)
            {
                changeString.Append(CompanyLoggingInfo.AllowInternalContentIndicator + (companyOption.IsAllowInternalContent ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.EnableHelpdeskChat != companyDetailsHistory.EnableHelpDeskChat)
            {
                changeString.Append(CompanyLoggingInfo.EnableHelpdeskChatIndicator + (companyOption.EnableHelpdeskChat ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowReportingToPublisher != companyDetailsHistory.IsReportingtoPublisher)
            {
                changeString.Append(CompanyLoggingInfo.AllowReportingToPublisherIndicator + (companyOption.IsAllowReportingToPublisher ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the company option string for edit company fourth block.
        /// </summary>
        /// <param name="companyOption">The company option.</param>
        /// <param name="companyDetailsHistory">The company details history.</param>
        /// <param name="changeString">The change string.</param>
        private static void ChangeCompanyOptionStringForEditCompanyFourthBlock(CompanyOption companyOption, Data.Entity.Company companyDetailsHistory, StringBuilder changeString)
        {
            if (companyOption.IsNoAutocorrectKluwerAccessRights != companyDetailsHistory.IsNoAutocorrectKluwerAccessRights)
            {
                changeString.Append(CompanyLoggingInfo.AutocorrectKluwerAccessRightsIndicator + (companyOption.IsNoAutocorrectKluwerAccessRights ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.NotifyInternalNews != companyDetailsHistory.NotifyInternalNews)
            {
                changeString.Append(CompanyLoggingInfo.NotifyInternalNewsIndicator + (companyOption.NotifyInternalNews ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsUseKluwerEip != companyDetailsHistory.IsUseKluwerEIP)
            {
                changeString.Append(CompanyLoggingInfo.UseKluwerEipIndicator + (companyOption.IsUseKluwerEip ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsMailtoAdmins != companyDetailsHistory.IsMailtoAdmins)
            {
                changeString.Append(CompanyLoggingInfo.MailtoAdminsIndicator + (companyOption.IsMailtoAdmins ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.IsAllowAccountDeactivation != companyDetailsHistory.IsAllowAccountDeactivation)
            {
                changeString.Append(CompanyLoggingInfo.AllowAccountDeactivationIndicator + (companyOption.IsAllowAccountDeactivation ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.AllowInterCompanyDossierSharing != companyDetailsHistory.AllowInterCompanyDossierSharing)
            {
                changeString.Append(CompanyLoggingInfo.AllowInterCompanyDossierSharingIndicator + (companyOption.AllowInterCompanyDossierSharing ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
            if (companyOption.LogVisitedDocumentAndSource != companyDetailsHistory.LogVisitedDocumentAndSource)
            {
                changeString.Append(CompanyLoggingInfo.LogVisitedDocumentAndSourceIndicator + (companyOption.LogVisitedDocumentAndSource ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + UsageLoggingControlCharacters.Linefeed);
            }
        }

        /// <summary>
        /// Changes the language access details.
        /// </summary>
        /// <param name="companyLanguageAccess">The company language access.</param>
        /// <returns>Returns change language access detail string.</returns>
        private static string ChangeLanguageAccessDetails(ICollection<CompanyLanguageAccess> companyLanguageAccess)
        {
            var changeString = new StringBuilder();
            changeString.Append(CompanyLoggingInfo.LanguageAccessDetails + UsageLoggingControlCharacters.Linefeed);
            if (companyLanguageAccess != null && companyLanguageAccess.Count > 0)
            {
                var languageAccesses = companyLanguageAccess.Select(item => item.Name).ToList();
                changeString.Append(CompanyLoggingInfo.LanguageAccesses + string.Join(", ", languageAccesses));
                var defaultLanguage = companyLanguageAccess.Where(x => x.IsDefault).Select(x => x.Name).FirstOrDefault();
                changeString.Append(", " + CompanyLoggingInfo.DefaultLanguage + defaultLanguage);
            }
            return changeString.ToString();
        }

        /// <summary>
        /// The changes made in billing information.
        /// </summary>
        /// <param name="billingInformation">The billing information.</param>
        /// <param name="isNewCompany">if set to true, then it is new company.</param>
        /// <returns>
        /// Returns changes made in billing information.
        /// </returns>
        private static string ChangesMadeInBillingInformation(BillingInformation billingInformation, bool isNewCompany)
        {
            var changeString = new StringBuilder();
            if (isNewCompany)
            {
                changeString.Append(CompanyLoggingInfo.BillingInformation);
            }
            else
            {
                changeString.Append(CompanyLoggingInfo.ChangesInBillingInformation);
            }
            changeString.Append(UsageLoggingControlCharacters.Linefeed);
            changeString.Append(CompanyLoggingInfo.PostAddress + billingInformation.Address);
            changeString.Append(", " + CompanyLoggingInfo.Postcode + billingInformation.Postcode);
            changeString.Append(", " + CompanyLoggingInfo.Town + billingInformation.City);
            changeString.Append(", " + CompanyLoggingInfo.EmailAddress + billingInformation.EmailAddress);
            return changeString.ToString();
        }
        
        #endregion
    }
}
