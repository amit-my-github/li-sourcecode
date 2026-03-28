using AutoMapper;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company setting management class
    /// </summary>
    public class CompanySettingManagement : BusinessBase, ICompanySettingManagement
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The logeer
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// When log visited document and source is true
        /// </summary>
        private const string On = "On";

        /// <summary>
        /// When log visited document and source is false
        /// </summary>
        private const string Off = "Off";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanySettingManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="log">The logeer.</param>
        /// <param name="appUserRepository">The appuser information.</param>
        public CompanySettingManagement(string subSiteCode, ICompanyRepository companyRepository, ICompanySiteAccessRepository companySiteAccessRepository, ILogger log, IAppUserRepository appUserRepository)
        {
            _companyRepository = companyRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _log = log;
            _appUserRepository = appUserRepository;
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
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the company settings data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company settings data. 
        /// </returns>
        public CompanySettingData GetCompanySettings(int id)
        {
            var companyData = _companyRepository.GetCompanySettings(id);
            CompanySettingData companySettingData = null;
            if (companyData != null)
            {
                companySettingData = Mapper.Map<CompanyDTO, CompanySettingData>(companyData);
                companySettingData.CompanySettingSiteConfiguration = GetCompanySiteAccessByCompanyId(id);
                if (companySettingData.CompanySettingSiteConfiguration != null)
                {
                    foreach (var companySetting in companySettingData.CompanySettingSiteConfiguration)
                    {
                        companySetting.IsLogoExists = _companyRepository.IsCompanyLogoExist(id, companySetting.SubSiteId);
                    }
                }
            }
            return companySettingData;
        }

        /// <summary>
        /// Update company setting data.
        /// </summary>
        /// <param name="companySettingData">The company setting data.</param>
        /// <returns>Returns response status</returns>
        public string UpdateCompanySettings(CompanySettingData companySettingData)
        {
            if (companySettingData == null)
            {
                return ResponseStatus.NotFound;
            }
            var siteAccessDetail = _companySiteAccessRepository.GetCompanySiteAccessData(companySettingData.Id);
            var siteIds = siteAccessDetail.Select(x => x.SiteID).ToList();
            companySettingData.CompanySettingSiteConfiguration = companySettingData.CompanySettingSiteConfiguration.Where(x => siteIds.Contains(x.SubSiteId)).ToList();
            var companySetting = Mapper.Map<CompanySettingData, Data.Entity.Company>(companySettingData);
            companySetting.ModifiedOn = DateTime.Now;
            if (IsCompanyNameExist(companySetting))
            {
                return ResponseStatus.Duplicate;
            }
            var isUpdated = _companyRepository.UpdateCompanySettings(companySetting);
            if (isUpdated)
            {
                UpdateCompanySiteAccess(companySettingData.CompanySettingSiteConfiguration, companySettingData.Id);
                SetCompanySettingLog(companySettingData);
                UpdateCompanyLogo(companySettingData.CompanySettingSiteConfiguration, companySetting.CompID);
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Update company Logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteCompanyLogo(int companyId, int subSiteId)
        {
            var status = _companyRepository.DeleteCompanyLogo(companyId, subSiteId);
            _companyRepository.UpdateModifiedOn(companyId);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the company site access information list.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company site access list based on company identifier.
        /// </returns>
        private ICollection<CompanySettingSiteConfiguration> GetCompanySiteAccessByCompanyId(int id)
        {
            ICollection<CompanySettingSiteConfiguration> companySettingSiteConfigurationData = null;
            var companySettingData = _companySiteAccessRepository.GetCompanySiteAccessByCompanyId(id);
            if (companySettingData.HasItem())
            {
                companySettingSiteConfigurationData = Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<CompanySettingSiteConfiguration>>(companySettingData);
            }
            return companySettingSiteConfigurationData;
        }

        /// <summary>
        /// Determines whether the specified company name is exist.
        /// </summary>
        /// <param name="company">company.</param>
        /// <returns>Returns true if exists; otherwise false.</returns>
        private bool IsCompanyNameExist(Data.Entity.Company company)
        {
            return _companyRepository.IsCompanyNameExist(company);
        }

        /// <summary>
        /// Update company site access.
        /// </summary>
        /// <param name="companySettingSiteConfiguration">The company setting site configuration list.</param>
        /// <param name="id">The identifier.</param>
        private void UpdateCompanySiteAccess(ICollection<CompanySettingSiteConfiguration> companySettingSiteConfiguration, int id)
        {
            var companySiteAccess = Mapper.Map<ICollection<CompanySettingSiteConfiguration>, ICollection<CompanySiteAccess>>(companySettingSiteConfiguration);
            if (companySiteAccess != null)
            {
                foreach (var siteAccess in companySiteAccess)
                {
                    siteAccess.CompID = id;
                }
                _companyRepository.UpdateCompanySiteAccess(companySiteAccess);
            }
        }

        /// <summary>
        /// Update company Logo.
        /// </summary>
        /// <param name="companySettingSiteConfiguration">The company setting site configuration.</param>
        /// <param name="id">The identifier.</param>
        private void UpdateCompanyLogo(ICollection<CompanySettingSiteConfiguration> companySettingSiteConfiguration, int id)
        {
            var companyLogo = Mapper.Map<ICollection<CompanySettingSiteConfiguration>, ICollection<Data.Entity.CompanyData>>(companySettingSiteConfiguration);
            if (companyLogo.Any())
            {
                foreach (var l in companyLogo.Where(l => l.LogoImage != null && l.LogoImageContentType != null))
                {
                    l.CompID = id;
                    _companyRepository.UpdateCompanyLogo(l);
                }
                _companyRepository.UpdateModifiedOn(id);
            }
        }

        /// <summary>
        /// Set the company setting log details
        /// </summary>
        /// <param name="companySettingData">The company setting data</param>
        private void SetCompanySettingLog(CompanySettingData companySettingData)
        {
            var userDetail = _appUserRepository.GetBasicInformation(companySettingData.UserId);
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.ChangePrimaryContactDetails,
                UserId = companySettingData.UserId,
                ChangesMadeByUserId = companySettingData.UserId,
                ChangesMade = ChangePrimaryContactDetails(companySettingData, EventType.ChangePrimaryContactDetails),
                Timestamp = DateTime.Now,
                AdministratorName = userDetail.FullName,
                AdministratorCompanyName = companySettingData.Name,
                CustomerCompanyName = companySettingData.Name,
                CustomerCompanyId = companySettingData.Id
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// get the change mode details
        /// </summary>
        /// <param name="companySettingData">The company setting data</param>
        /// <param name="eventId">The event identifier</param>
        /// <returns>The change mode detail</returns>
        private static string ChangePrimaryContactDetails(CompanySettingData companySettingData, int eventId)
        {
            var stringBuilder = new StringBuilder();
            if (companySettingData != null)
            {
                stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", eventId == EventType.CompanyCreated ? CompanyLoggingInfo.PrimaryContactDetails : CompanyLoggingInfo.ChangePrimaryContact, ' ', UsageLoggingControlCharacters.Linefeed);
                if (companySettingData.ContactPersonName != null)
                {
                    stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", CompanyLoggingInfo.Name, companySettingData.ContactPersonName);
                }
                if (companySettingData.PhoneNumber != null)
                {
                    stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.Telephone, companySettingData.PhoneNumber);
                }
                if (companySettingData.ContactPersonEmailAddress != null)
                {
                    stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.EmailAddress, companySettingData.ContactPersonEmailAddress);
                }
                if (companySettingData.Address != null)
                {
                    stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.PostAddress, companySettingData.Address);
                }
                if (companySettingData.Postcode != null)
                {
                    stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.Postcode, companySettingData.Postcode);
                }
                if (companySettingData.City != null)
                {
                    stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.Town, companySettingData.City);
                }
                stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.LogVisitedDocumentAndSource, companySettingData.LogVisitedDocumentAndSource ? On : Off);
                stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", ',', CompanyLoggingInfo.IsShowSeparateWidgetForCompanyInternalNews, companySettingData.IsShowSeparateWidgetForCompanyInternalNews ? On : Off);
            }
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Gets the Company settings data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company settings data. 
        /// </returns>
        public Logo GetLogoByCompanyId(int companyId)
        {
            var companyData = _companyRepository.GetCompanySettingsData(companyId, SubSiteCode);
            var logoDetail = Mapper.Map<CompanyDataDTO, Logo>(companyData);
            return logoDetail;
        }

        /// <summary>
        /// Gets the logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Logo
        /// </returns>
        public Logo GetLogo(int companyId, int subSiteId)
        {
            var logoDetail = _companyRepository.GetLogo(companyId, subSiteId);
            return Mapper.Map<CompanyDataDTO, Logo>(logoDetail);
        }

        /// <summary>
        /// Determines whether is company logo exist the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// True if is company logo exist the specified company identifier otherwise, false.
        /// </returns>
        public bool IsCompanyLogoExist(int companyId, int subSiteId)
        {
            return _companyRepository.IsCompanyLogoExist(companyId, subSiteId);
        }

        /// <summary>
        /// Determines whether is authorized to retrieve library books via API the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if the specified user identifier is authorized to retrieve library books via API otherwise false.
        /// </returns>
        public bool IsAuthorizedToRetrieveLibraryBooksViaApi(int userId)
        {
            if (userId > 0)
            {
                return _companyRepository.IsAllowLibraryBooksViaApi(userId);
            }
            return false;
        }

        #endregion
    }
}
