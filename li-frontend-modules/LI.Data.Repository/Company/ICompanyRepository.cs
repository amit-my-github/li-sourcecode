using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the company repository.
    /// </summary>
    public interface ICompanyRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the DeleteCompany SiteAccesses.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanySiteAccesses(ICollection<int> companyIds);

        /// <summary>
        /// Gets the color of the company theme.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Theme color code</returns>
        string GetCompanyThemeColor(int companyId, string subSiteCode);

        /// <summary>
        /// Gets the hard delete company list.
        /// </summary>
        /// <returns>
        /// Returns hard delete company ids.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetHardDeleteCompanyIds();

        /// <summary>
        /// Gets the soft delete company list.
        /// </summary>
        /// <returns>
        /// Returns soft delete company ids.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetCompaniesForSoftDeletion();

        /// <summary>
        /// Gets the recently viewed companies.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dataset of recently viewed company list by user
        /// </returns>
        DataSet GetRecentlyViewedCompanies(int userId);

        /// <summary>
        /// Gets the company list.
        /// </summary>
        /// <param name="filterType">Type of the filter.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <returns>
        /// Returns list of company based on searching, sorting and paging criteria
        /// </returns>
        DataSet GetCompanyList(string filterType, string searchText, string sortOrder, int startOffset, int endOffset);

        /// <summary>
        /// Gets the kluwer status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns true if use Kluwer ERP else false </returns>
        bool? GetKluwerStatus(int companyId);

        /// <summary>
        /// Gets soft delete company users
        /// </summary>
        /// <param name="companyIds">The company id identifier.</param>
        /// <returns>Returns the list of soft delete user list</returns>
        ICollection<AppUserDTO> GetSoftDeleteCompanyUsers(ICollection<int> companyIds);

        /// <summary>
        /// Displays the knowhow on PHP.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// if true then display knowhow content on php otherwise do not display
        /// </returns>
        bool DisplayKnowhowOnPhp(int companyId);

        /// <summary>
        /// Determines whether company exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true if company exist, else false</returns>
        bool IsCompanyExist(int companyId);

        /// <summary>
        /// Determines whether is company exist the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        /// <returns>Returns true if company exist, else false</returns>
        bool IsCompanyExist(int id, string name);

        /// <summary>
        /// Gets the company contact information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company contact information
        /// </returns>
        KnowhowCustomerDTO GetCompanyContactInformation(int companyId);

        /// <summary>
        /// Companies the details by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return company details based on company id.</returns>
        CompanyDTO CompanyDetailsByCompanyId(int companyId);

        /// <summary>
        /// Gets the company code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company code
        /// </returns>
        string GetCompanyCode(int companyId);

        /// <summary>
        /// Gets the company settings data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company settings data.
        /// </returns>
        CompanyDTO GetCompanySettings(int id);

        /// <summary>
        /// Determines whether company logo exist.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool IsCompanyLogoExist(int id, int subSiteId);

        /// <summary>
        /// Update company setting data.
        /// </summary>
        /// <param name="company">The company data.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool UpdateCompanySettings(Entity.Company company);

        /// <summary>
        /// Update company Logo.
        /// </summary>
        /// <param name="company">The company entity data.</param>
        void UpdateCompanyLogo(Entity.CompanyData company);

        /// <summary>
        /// Update company site access.
        /// </summary>
        /// <param name="companySiteAccess">The company site access data.</param>
        void UpdateCompanySiteAccess(ICollection<Entity.CompanySiteAccess> companySiteAccess);

        /// <summary>
        /// Delete company Logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool DeleteCompanyLogo(int companyId, int subSiteId);

        /// <summary>
        /// Determines whether company name exist.
        /// </summary>
        /// <param name="company">The company data.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool IsCompanyNameExist(Entity.Company company);

        /// <summary>
        /// Determines whether mail to company admins is enabled.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns true is ismailto company admin true else false.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MailTo"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "IsMail")]
        bool IsMailToCompanyAdminsEnabled(int companyId);

        /// <summary>
        /// Gets the company list excluding selected company.
        /// </summary>
        /// <param name="excludedCompanyId">The excludedCompanyId company identifier.</param>
        /// <returns>
        /// Returns list of companies excluding selected company
        /// </returns>
        ICollection<CompanyDTO> GetCompanyListExcludingSelectedCompany(int excludedCompanyId);

        /// <summary>
        /// Gets the company start date end date by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company contract start date and end date
        /// </returns>
        CompanyDTO GetCompanyContractDetail(int companyId);

        /// <summary>
        /// Gets the type of the company subscription.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns subscription type of selected company
        /// </returns>
        string GetCompanySubscriptionType(int companyId);

        /// <summary>
        /// Gets the company name by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company name
        /// </returns>
        string GetCompanyNameById(int id);

        /// <summary>
        /// Gets the companies for dossier report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for dossier report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyDTO> GetCompaniesForDossierReport();

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company identifier
        /// </returns>
        int GetCompanyId(int userId);

        /// <summary>
        /// Gets the access code related settings.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns access code related settings
        /// </returns>
        CompanyDTO GetAccessCodeRelatedSettings(int id);

        /// <summary>
        /// Gets the enhanced internal knowhow access enabled company ids.
        /// </summary>
        /// <returns>
        /// Returns company ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<int> GetEnhancedInternalKnowhowAccessEnabledCompanyIds();

        /// <summary>
        /// Gets the Company settings data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Company settings data.
        /// </returns>
        CompanyDataDTO GetCompanySettingsData(int companyId, string subSiteCode);

        /// <summary>
        /// Gets the companies by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="isShowInternalCompany">Parameter to identify whether to show internal company or not.</param>
        /// <returns>
        /// Returns the list of company based on name
        /// </returns>
        ICollection<CompanyDTO> GetCompaniesByName(string name, int publisherId, bool isShowInternalCompany);

        /// <summary>
        /// Gets the goverment companyies by name.
        /// </summary>
        /// <returns>Returns the list of all goverment companies</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyDTO> GetGovernmentCompanies();

        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanies(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void HardDeleteCompanies(ICollection<int> companyIds);

        /// <summary>
        /// Gets the company statistics data counts.
        /// </summary>
        /// <param name="logOnStatusToleranceTime">The log on status tolerance time.</param>
        /// <returns>Return company statistics data set.</returns>
        DataSet GetCompanyStatisticsDataCounts(DateTime logOnStatusToleranceTime);

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted">the show deleted.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        ICollection<CompanyDTO> GetCompanies(bool showDeleted);

        /// <summary>
        /// Gets the sso companies.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherSsoId">The publisher sso identifier.</param>
        /// <returns></returns>
        DataSet GetCompanies(int? companyId, long publisherSsoId);

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company data by company id.</returns>
        Entity.Company GetCompanyData(int companyId);

        /// <summary>
        /// Updates the specified company.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>Retruns true if successfully updated data else false.</returns>
        bool Update(Entity.Company company);

        /// <summary>
        /// Determines whether is company exist for add the specified name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Retruns true if company exist, else false</returns>
        bool IsCompanyExistForAdd(string name);
        /// <summary>
        /// Determines whether the publisher exist for company for the specified publisher identifier.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if the publisher exist for company for the specified publisher identifier otherwise,false
        /// </returns>
        bool IsPublisherExistForCompany(int publisherId, int? companyId);

        /// <summary>
        /// Gets the next company identifier.
        /// </summary>
        /// <returns>Returns next company id.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetNextCompanyId();

        /// <summary>
        /// Adds the specified company.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>Retruns companyid for inseted data.</returns>
        int Add(Entity.Company company);

        /// <summary>
        /// Updates the type of the company subscription.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subscriptionType">Type of the subscription.</param>
        void UpdateCompanySubscriptionType(int companyId, string subscriptionType);

        /// <summary>
        /// Determines whether company code exists for the specified company identifier.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// True if company code exists otherwise false.
        /// </returns>
        bool IsCompanyCodeExists(string companyCode, int companyId);

        /// <summary>
        /// Gets the company details for import.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetCompanyDetailsForImport(int companyId);

        /// <summary>
        /// Determines whether company exist or not during alert processing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if company exists; otherwise false.</returns>
        bool IsValidCompanyForAlertProcess(int userId);

        /// <summary>
        /// Gets the company detail for publication access rights report.
        /// </summary>
        /// <returns>
        /// Returns company details for publication access rights report.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyDTO> GetCompanyDetailForPublicationAccessRightsReport();

        /// <summary>
        /// Updates the is user mail sent value for pilot user mail.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void UpdateIsUserMailSentValueForPilotUserMail(ICollection<int> companyIds);

        /// <summary>
        /// Gets the company expiry report data.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <param name="pilotTypes">The pilot types.</param>
        /// <returns>
        /// Returns company expiry report data.
        /// </returns>
        DataSet GetCompanyExpiryReportData(Entity.Company company, ICollection<string> pilotTypes);

        /// <summary>
        /// Determines whether company is valid for synchronize access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        ///  Returns true if company is valid for synchronize access rights otherwise false.
        /// </returns>
        bool IsCompanyValidForSyncAccessRights(int companyId, int ssoId);

        /// <summary>
        /// Gets the company logo by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Company data.
        /// </returns>
        CompanyDataDTO GetCompanyLogoByUserId(int userId, string subSiteCode);

        /// <summary>
        /// Gets the company data by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        ICollection<Entity.CompanyData> GetCompanyDataByCompanyId(int companyId);

        /// <summary>
        /// Deletes the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteCompanyData(int companyId, int subSiteId);

        /// <summary>
        /// Gets the logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Company data DTO
        /// </returns>
        CompanyDataDTO GetLogo(int companyId, int subSiteId);

        /// <summary>
        /// Gets the company data site ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns site ids.
        /// </returns>
        ICollection<int> GetCompanyDataSiteIds(int companyId);

        /// <summary>
        /// Updates the modified on.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void UpdateModifiedOn(int companyId);

        /// <summary>
        /// Gets the active companies.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns list of active  companies
        /// </returns>
        ICollection<CompanyDTO> GetActiveCompaniesForFeatureAccess(long featureId);

        /// <summary>
        /// Gets the active companies for feature role access.
        /// </summary>
        /// <returns>Returns the list of companies</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyDTO> GetActiveCompaniesForFeatureRoleAccess();

        /// <summary>
        /// Gets the customers by publisher identifier.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns customers.
        /// </returns>
        DataSet GetCustomersByPublisherId(int publisherId);

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>Returns the total number of companies</returns>
        int CheckHealth();

        /// <summary>
        /// Skips the user limit check.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Determines whether user limit is checked. 
        /// </returns>
        bool SkipUserLimitCheck(int companyId);

        /// <summary>
        /// Determines whether [is pilot company] [the specified user identifier].
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if,it is pilot company otherwise returns false.
        /// </returns>
        bool IsPilotCompany(int userId);

        /// <summary>
        /// Determines whether show separate widget for company internal news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if, is show separate widget for company internal news otherwise; returns false.
        /// </returns>
        bool IsShowSeparateWidgetForCompanyInternalNews(int userId);

        /// <summary>
        /// Deletes the by company statistics identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanyStatisticsByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the app users.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteAppUserByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the app users.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanyByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteRecentlyViewCompany(ICollection<int> companyIds);

        /// <summary>
        /// Gets the company ids for send source access rights change report.
        /// </summary>
        /// <returns>
        /// Returns company ids.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<int> GetCompanyIdsForSendSourceAccessRightsChangeReport();

        /// <summary>
        /// Gets the companies for source access rights change report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for source access rights change  report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyDTO> GetCompaniesForSourceAccessRightsChangeReport();

        /// <summary>
        /// Deletes the company data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanyDataByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteRecentlyViewUsers(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the SelfServiceEmailSuffix.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteSelfServiceEmailSuffix(ICollection<int> companyIds);

        /// <summary>
        /// Gets the primary contact information.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Company primary contact information
        /// </returns>
        CompanyDTO GetPrimaryContactInformation(int id);

        /// <summary>
        /// Gets the company unique identifier by company identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns uniqueId
        /// </returns>
        string GetCompanyUniqueIdById(int id);

        /// <summary>
        /// Updates the unique identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        void UpdateUniqueId(int companyId, string uniqueId);

        /// <summary>
        /// Determines whether to allow library books via API by the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if the specified user identifier is allow library books via API; otherwise, false.
        /// </returns>
        bool IsAllowLibraryBooksViaApi(int userId);

        /// <summary>
        /// Gets the companies for NPS dashboard by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns the list of company based on name.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        ICollection<CompanyDTO> GetCompaniesForNpsDashboardByName(string name);

        /// <summary>
        /// Gets the company details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Company
        /// </returns>
        CompanyDTO GetCompanyDetailsByUserId(int userId);

        /// <summary>
        /// Determines whether is allow NPS dashboard to company admin the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// True if is allow NPS dashboard to company admin the specified company identifier otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        bool IsAllowNpsDashboardToCompanyAdmin(int companyId);

        /// <summary>
        /// Gets the company ids by customer segment identifier.
        /// </summary>
        /// <param name="customerSegmentId">The customer segment identifier.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        ICollection<int> GetCompanyIdsByCustomerSegmentId(long customerSegmentId);

        /// <summary>
        /// Determines whether is allow to use document API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        bool IsAllowToUseDocumentApi(int userId);

        /// <summary>
        /// Gets the company's sso details.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Company's sso details.
        /// </returns>
        CompanyDTO GetCompanySsoDetails(string email);

        /// <summary>
        /// Gets the name of the companies.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns> Returns the list of company based on name</returns>
        ICollection<CompanyDTO> GetCompaniesName(string name, int publisherId);

        /// <summary>
        /// Checks the is sdu publisher.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        ICollection<int> CheckIsSduPublisher(ICollection<int> companyIds);

        /// <summary>
        /// Checks the is bju publisher.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        ICollection<int> CheckIsBjuPublisher(ICollection<int> companyIds);

        /// <summary>
        /// Determines whether the specified user identifier is allow access to content API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is allow access to content API; otherwise, <c>false</c>.
        /// </returns>
        bool IsAllowAccessToContentApi(int userId);

        /// <summary>
        /// Determines whether is content API access enable for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// true indicate content API access enable for the specified company.
        /// </returns>
        bool IsContentApiAccessEnable(int companyId);

        /// <summary>
        /// Gets the company detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company detail.
        /// </returns>
        CompanyDTO GetCompanyDetail(int companyId);

        /// <summary>
        /// Gets the company language preference.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company default language
        /// </returns>
        string GetCompanyLanguagePreferenceByUserId(int userId);

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the company type</returns>
        string GetCompanyType(int companyId);

        /// <summary>
        /// Displays the library catalog on PHP.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// if true then display library catalog on php otherwise do not display
        /// </returns>
        bool DisplayLibraryCatalogOnPhp(int companyId);

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <returns>Returns account managers list.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetAccountManagers();

        /// <summary>
        /// Gets the company ids by account managers.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <returns>Returns the company ids.</returns>
        ICollection<int> GetCompanyIdsByAccountManagers(ICollection<string> accountManagers);

        /// <summary>
        /// Gets the company data for general report.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <param name="kluwerSsoDetailsId">The kluwer sso details identifier.</param>
        /// <returns>
        /// Return company data for general report
        /// </returns>
        DataSet GetCompanyDataForGeneralReport(ICollection<string> accountManagers, ICollection<int> companyIds, ICollection<long> customerSegmentIds, ICollection<long> customerSegmentUnitIds, int startOffset, int endOffset, int kluwerSsoDetailsId);

        /// <summary>
        /// Gets the self service setting.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company dto
        /// </returns>
        CompanyDTO GetSelfServiceSetting(int companyId);

        /// <summary>
        /// Gets the company ids for general report.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <returns>Returns the company ids.</returns>
        DataSet GetCompanyIdsForGeneralReport(ICollection<string> accountManagers, ICollection<int> companyIds, ICollection<long> customerSegmentIds, ICollection<long> customerSegmentUnitIds);

        /// <summary>
        /// Gets the helpdesk details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the helpdesk details.
        /// </returns>
        CompanyDTO GetHelpdeskDetails(int companyId);

        /// <summary>
        /// Determines whether alumni type exist.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///  Returns true if alumni type exist, otherwise false.
        /// </returns>
        bool IsAlumniTypeExist(int? id);

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsAlumniCompanyExist();

        /// <summary>
        /// Gets the alumni company.
        /// </summary>
        /// <returns>
        /// Returns Company dto
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        CompanyDTO GetAlumniCompany();

        /// <summary>
        /// Allows all users access to library shop.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if allow all users access to library shop; otherwise false.
        /// </returns>
        bool AllowAllUsersAccessToLibraryShop(int companyId);

        /// <summary>
        /// Gets the company ids by customer segment ids.
        /// </summary>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        ICollection<int> GetCompanyIdsByCustomerSegmentIds(ICollection<long> customerSegmentIds);

        /// <summary>
        /// Gets the company ids by customer segment unit ids.
        /// </summary>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        ICollection<int> GetCompanyIdsByCustomerSegmentUnitIds(ICollection<long> customerSegmentUnitIds);

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns billing information
        /// </returns>
        CompanyDTO GetBillingInformation(int companyId);

        /// <summary>
        /// Updates the billing information.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>
        /// Returns true, if billing information updated successfully; Otherwise, false.
        /// </returns>
        bool UpdateBillingInformation(Entity.Company company);

        /// <summary>
        /// Determines whether allow publisher to include book in academic bookshop for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if allow publisher to include book in academic bookshop; otherwise, false.
        /// </returns>
        bool IsAllowPublisherToIncludeBookInAcademicBookshop(int companyId);

        /// <summary>
        /// Gets the companies by identifier.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <returns>
        /// Returns companies
        /// </returns>
        ICollection<string> GetCompaniesById(ICollection<int> ids);

        #endregion
    }
}
