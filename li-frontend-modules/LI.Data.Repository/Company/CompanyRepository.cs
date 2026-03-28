using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company repository class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class CompanyRepository : RepositoryBase, ICompanyRepository
    {
        #region Methods

        /// <summary>
        /// Gets the color of the company theme.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Theme color code</returns>
        public string GetCompanyThemeColor(int companyId, string subSiteCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from compSiteAccess in ctx.CompanySiteAccesses
                        join siteInfo in ctx.SiteInformations on compSiteAccess.SiteID equals siteInfo.ID
                        where compSiteAccess.CompID == companyId && siteInfo.Code == subSiteCode
                        select compSiteAccess.ThemeColor).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the recently viewed companies.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dataset of recently viewed company list by user
        /// </returns>
        public DataSet GetRecentlyViewedCompanies(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT c.CompID, c.Name, c.Contract_Start, c.Contract_End, c.MaxUsers");
            sqlQuery.Append(" ,(SELECT COUNT(*) FROM AppUser WHERE CompID = c.CompID AND MarkDeleted = 'N' AND IsFree = 0) as ActualUsers");
            sqlQuery.Append(" ,(SELECT COUNT(*) FROM AppUser WHERE CompID = c.CompID AND MarkDeleted = 'N' AND IsFree = 1) as FreeUsers");
            sqlQuery.Append(" ,c.IsPublisher, c.PilotType, c.CompanyType");
            sqlQuery.Append(" FROM Company as c INNER JOIN RecentlyViewedCompany as r ON r.CompID = c.CompID");
            sqlQuery.Append(" WHERE  c.MarkDeleted = 'N' AND r.UserID = @UserId ORDER BY r.ViewedOn DESC");
            DataSet companyData;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                companyData = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return companyData;
        }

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
        public DataSet GetCompanyList(string filterType, string searchText, string sortOrder, int startOffset, int endOffset)
        {
            var companyId = 0;
            var searchUsingId = false;
            var searchTextFilter = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchUsingId = int.TryParse(searchText, out companyId);
                searchTextFilter = searchUsingId ? " AND (CompID= @CompanyId OR Name LIKE @SearchText)" : " AND Name LIKE @SearchText";
            }
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompID, Name, Contract_Start, Contract_End, MaxUsers, ActualUsers, FreeUsers, IsPublisher, PilotType, CompanyType FROM");
            sqlQuery.Append(" (SELECT CompID, Name, Contract_Start, Contract_End, MaxUsers, ActualUsers, FreeUsers, IsPublisher, PilotType, CompanyType, ROW_NUMBER() OVER(ORDER BY " + sortOrder + ") as RowNum FROM");
            sqlQuery.Append(" (SELECT CompID, Name, Contract_Start, Contract_End, MaxUsers, c.IsPublisher, c.PilotType, c.CompanyType, isnull(Contract_End,'12/31/9999') AS ContractEndDateSort");
            sqlQuery.Append(" ,(SELECT COUNT(*) FROM AppUser WHERE CompID = c.CompID AND MarkDeleted = 'N' AND IsFree = 0) as ActualUsers");
            sqlQuery.Append(" ,(SELECT COUNT(*) FROM AppUser WHERE CompID = c.CompID AND MarkDeleted = 'N' AND IsFree = 1) as FreeUsers");
            sqlQuery.Append(" FROM Company as c");
            sqlQuery.Append(" WHERE  c.MarkDeleted = 'N' " + searchTextFilter + ParseAllCompanyListFilterOptions(filterType) + ") AS company ) AS comp");
            sqlQuery.Append(" WHERE comp.RowNum BETWEEN @StartOffset AND @EndOffset");
            sqlQuery.Append(" SELECT COUNT(*) AS TotalResult FROM Company WHERE MarkDeleted = 'N' " + searchTextFilter + ParseAllCompanyListFilterOptions(filterType));
            DataSet companyData;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@StartOffset", startOffset);
                objDb.AddParameter("@EndOffset", endOffset);
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                    if (searchUsingId)
                    {
                        objDb.AddParameter("@CompanyId", companyId);
                    }
                }
                companyData = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return companyData;
        }

        /// <summary>
        /// Parses all company list filter options.
        /// </summary>
        /// <param name="filterType">Type of the filter.</param>
        /// <returns>
        /// return the filter option with query  
        /// </returns>
        private static string ParseAllCompanyListFilterOptions(string filterType)
        {
            string filterOption;
            switch (filterType)
            {
                case UserListOptions.PilotCustomers:
                    filterOption = " AND ISNULL(PilotType,'') <> '' AND (Contract_Start <= GETDATE()) AND (Contract_End is null or Contract_End >= GETDATE())";
                    break;
                case UserListOptions.RegularCustomers:
                    filterOption = " And (ISNULL(PilotType,'') = '') AND (ispublisher = 0 OR ispublisher IS NULL) AND CompanyType = '" + CompanyType.Regular + "' AND (Contract_Start <= GETDATE()) AND (Contract_End IS NULL OR Contract_End >= GETDATE()) ";
                    break;
                case UserListOptions.UniversitiesCustomers:
                    filterOption = " And ISNULL(PilotType, '') = ''AND CompanyType = '" + CompanyType.University + "' AND Contract_Start <= GETDATE() AND (Contract_End is null or Contract_End >= GETDATE()) ";
                    break;
                case UserListOptions.GovernmentCustomers:
                    filterOption = " And CompanyType = '" + CompanyType.Government + "' AND Contract_Start <= GETDATE() AND (Contract_End IS NULL OR Contract_End >= GETDATE()) ";
                    break;
                case UserListOptions.PublishersCustomers:
                    filterOption = " And ispublisher = 1  AND (Contract_Start <= GETDATE()) AND (Contract_End IS NULL OR Contract_End >= GETDATE()) AND ISNULL(PilotType,'' ) = '' ";
                    break;
                case UserListOptions.NotYetActiveCustomers:
                    filterOption = " And Contract_Start > GETDATE() ";
                    break;
                case UserListOptions.ExpiredCustomers:
                    filterOption = " And Contract_End < GETDATE() ";
                    break;
                default:
                    filterOption = string.Empty;
                    break;
            }
            return filterOption;
        }

        /// <summary>
        /// Gets the kluwer status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if use Kluwer ERP else false
        /// </returns>
        public bool? GetKluwerStatus(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(c => c.CompID == companyId).Select(c => c.IsUseKluwerEIP).FirstOrDefault();
            }
        }

        /// <summary>
        /// Displays the knowhow on PHP.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// if true then display knowhow content on php otherwise do not display
        /// </returns>
        public bool DisplayKnowhowOnPhp(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(c => c.CompID == companyId).Select(c => c.IsDisplayKnowhowOnPhp).FirstOrDefault();

            }
        }

        /// <summary>
        /// Determines whether company exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true if company exist, else false</returns>
        public bool IsCompanyExist(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Count(c => c.CompID == companyId && c.MarkDeleted == DeleteStatus.No) > 0;
            }
        }

        /// <summary>
        /// Determines whether is company exist the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns true if company exist, else false
        /// </returns>
        public bool IsCompanyExist(int id, string name)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Count(c => c.CompID != id && c.Name == name && c.MarkDeleted == DeleteStatus.No) > 0;
            }
        }

        /// <summary>
        /// Gets the company contact information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company contact information
        /// </returns>
        public KnowhowCustomerDTO GetCompanyContactInformation(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.CompID == companyId && item.MarkDeleted == DeleteStatus.No).Select(item => new KnowhowCustomerDTO { ContactPersonName = item.ConPerName, ContactPersonEmail = item.PriContPerEmailAdd, ContactPersonTelephone = item.PhoneNo }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company details by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return company details based on company id.
        /// </returns>
        public CompanyDTO CompanyDetailsByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var compInfo = from comp in ctx.Companies
                               join companyLanguageAccess in ctx.CompanyLanguageAccesses on comp.CompID equals companyLanguageAccess.CompanyId
                               join language in ctx.Languages on companyLanguageAccess.LanguageId equals language.Id
                               join sso in ctx.CustomerSSODetails on comp.CompID equals sso.CompID into customerSso
                               from custSso in customerSso.DefaultIfEmpty()
                               where comp.CompID == companyId && comp.MarkDeleted.Equals(DeleteStatus.No) && companyLanguageAccess.IsDefault
                               select new CompanyDTO
                               {
                                   Name = comp.Name,
                                   CompanyType = comp.CompanyType,
                                   Contract_Start = comp.Contract_Start,
                                   Contract_End = comp.Contract_End,
                                   SubscriptionType = comp.SubscriptionType,
                                   AllowSelfService = comp.AllowSelfService,
                                   IsMailtoAdmins = comp.IsMailtoAdmins,
                                   MaxUsers = comp.MaxUsers,
                                   SsoPasswordGeneration = custSso.SSOPasswordGeneration,
                                   DefaultLanguage = language.CultureCode,
                                   AllowToLoginViaAutoLoginToken = comp.AllowToLoginViaAutoLoginToken
                               };
                return compInfo.FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company code
        /// </returns>
        public string GetCompanyCode(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from company in ctx.Companies
                        join cs in ctx.CustomerSSODetails on company.CompID equals cs.CompID
                        where company.CompID == companyId
                        select cs.Code).FirstOrDefault();
            }
        }

        /// <summary>
        /// Get the company settings data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns company settings data.</returns>
        public CompanyDTO GetCompanySettings(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.CompID == id).Select(item => new CompanyDTO
                {
                    CompID = item.CompID,
                    Name = item.Name,
                    ConPerName = item.ConPerName,
                    Address = item.Address,
                    Postcode = item.Postcode,
                    City = item.City,
                    PhoneNo = item.PhoneNo,
                    IsHelpdesk = item.IsHelpdesk,
                    PriContPerEmailAdd = item.PriContPerEmailAdd,
                    HelpdeskEmail = item.HelpdeskEmail,
                    FeedbackText = item.FeedbackText,
                    SendNonHtmlHelpdeskEmail = item.SendNonHtmlHelpdeskEmail,
                    LogVisitedDocumentAndSource = item.LogVisitedDocumentAndSource,
                    IsShowSeparateWidgetForCompanyInternalNews = item.IsShowSeparateWidgetForCompanyInternalNews,
                    IsAllowNpsFeedbackCampaign = item.IsAllowNpsFeedbackCampaign,
                    EnableNpsFeedbackCampaign = item.EnableNpsFeedbackCampaign,
                    EnableNpsDashboard = item.EnableNpsDashboard,
                    EnableHelpDeskChatAtCompanyLevel = item.EnableHelpDeskChatAtCompanyLevel,
                    EnableHelpDeskChat = item.EnableHelpDeskChat
                }).FirstOrDefault();
            }

        }

        /// <summary>
        /// Determines whether company logo exist.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool IsCompanyLogoExist(int id, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyDatas.Count(c => c.CompID == id && c.SiteID == subSiteId && c.LogoImageContentType != null) > 0;
            }
        }

        /// <summary>
        /// Update company setting data.
        /// </summary>
        /// <param name="company">The company entity data.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool UpdateCompanySettings(Entity.Company company)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companySetting = ctx.Companies.FirstOrDefault(item => item.CompID == company.CompID);
                if (companySetting != null)
                {
                    companySetting.Name = company.Name;
                    companySetting.ConPerName = company.ConPerName;
                    companySetting.Address = company.Address;
                    companySetting.Postcode = company.Postcode;
                    companySetting.City = company.City;
                    companySetting.PhoneNo = company.PhoneNo;
                    companySetting.IsHelpdesk = company.IsHelpdesk;
                    companySetting.HelpdeskEmail = company.HelpdeskEmail;
                    companySetting.FeedbackText = company.FeedbackText;
                    companySetting.PriContPerEmailAdd = company.PriContPerEmailAdd;
                    companySetting.ModifiedOn = company.ModifiedOn;
                    companySetting.LogVisitedDocumentAndSource = company.LogVisitedDocumentAndSource;
                    companySetting.IsShowSeparateWidgetForCompanyInternalNews = company.IsShowSeparateWidgetForCompanyInternalNews;
                    companySetting.IsAllowNpsFeedbackCampaign = company.IsAllowNpsFeedbackCampaign;
                    companySetting.EnableHelpDeskChatAtCompanyLevel = company.EnableHelpDeskChatAtCompanyLevel;
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Update company Logo.
        /// </summary>
        /// <param name="company">The company entity data.</param>
        public void UpdateCompanyLogo(CompanyData company)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var updateRecord = ctx.CompanyDatas.FirstOrDefault(item => item.CompID == company.CompID && item.SiteID == company.SiteID);
                if (updateRecord != null)
                {
                    updateRecord.LogoImage = company.LogoImage;
                    updateRecord.LogoImageContentType = company.LogoImageContentType;
                    updateRecord.SiteID = company.SiteID;
                    ctx.SaveChanges();
                }
                else
                {
                    ctx.CompanyDatas.Add(company);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Delete company Logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool DeleteCompanyLogo(int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var updateRecord = ctx.CompanyDatas.FirstOrDefault(item => item.CompID == companyId && item.SiteID == subSiteId);
                if (updateRecord != null)
                {
                    ctx.CompanyDatas.Remove(updateRecord);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Update company site access.
        /// </summary>
        /// <param name="companySiteAccess">The company site access entity data list.</param>
        public void UpdateCompanySiteAccess(ICollection<CompanySiteAccess> companySiteAccess)
        {
            if (companySiteAccess != null && companySiteAccess.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var data in companySiteAccess)
                    {
                        var companySiteSetting = ctx.CompanySiteAccesses.FirstOrDefault(item => item.CompID == data.CompID && item.SiteID == data.SiteID);
                        if (companySiteSetting != null)
                        {
                            companySiteSetting.CompID = data.CompID;
                            companySiteSetting.SiteID = data.SiteID;
                            companySiteSetting.ThemeColor = data.ThemeColor;
                            companySiteSetting.SecondaryThemeColor = data.SecondaryThemeColor;
                            companySiteSetting.SecondaryThemeForeColor = data.SecondaryThemeForeColor;
                            companySiteSetting.LastModified = DateTime.Now;
                            ctx.SaveChanges();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether company name exist.
        /// </summary>
        /// <param name="company">The company data.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool IsCompanyNameExist(Entity.Company company)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Count(c => c.Name == company.Name && c.CompID != company.CompID && c.MarkDeleted != "Y") > 0;
            }
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company identifier
        /// </returns>
        public int GetCompanyId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { Company = company, User = user }).Where(x => x.User.UserID == userId && x.Company.MarkDeleted != "Y").Select(x => x.Company.CompID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company name by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company name
        /// </returns>
        public string GetCompanyNameById(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == id).Select(x => x.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether mail to company admins is enabled.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if mail to company admin is enabled; otherwise false.
        /// </returns>
        public bool IsMailToCompanyAdminsEnabled(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId).Select(x => x.IsMailtoAdmins).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company list excluding selected company.
        /// </summary>
        /// <param name="excludedCompanyId">The excludedCompanyId company identifier.</param>
        /// <returns>
        /// Returns list of companies excluding selected company
        /// </returns>
        public ICollection<CompanyDTO> GetCompanyListExcludingSelectedCompany(int excludedCompanyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(company => company.MarkDeleted == DeleteStatus.No && company.CompID != excludedCompanyId).OrderBy(company => company.Name).Select(company => new CompanyDTO { CompID = company.CompID, Name = company.Name }).ToList();
            }
        }

        /// <summary>
        /// Gets the company start date end date by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company contract start date and end date
        /// </returns>
        public CompanyDTO GetCompanyContractDetail(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(company => company.CompID == companyId).Select(companyDetails => new CompanyDTO { CompID = companyDetails.CompID, Contract_Start = companyDetails.Contract_Start, Contract_End = companyDetails.Contract_End }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the type of the company subscription.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns subscription type of selected company
        /// </returns>
        public string GetCompanySubscriptionType(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId).Select(x => x.SubscriptionType).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the companies for dossier report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for dossier report
        /// </returns>
        public ICollection<CompanyDTO> GetCompaniesForDossierReport()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.MarkDeleted != "Y").Select(x => new CompanyDTO { Name = x.Name, CompID = x.CompID }).OrderBy(x => x.Name).ToList();

            }
        }

        /// <summary>
        /// Gets the access code related settings.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns access code related settings
        /// </returns>
        public CompanyDTO GetAccessCodeRelatedSettings(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(c => c.CompID == id).Select(c => new CompanyDTO { EnableEnhancedInternalKnowHowAccess = c.EnableEnhancedInternalKnowHowAccess, IsAllowInternalContent = c.IsAllowInternalContent, IsAllowAccessToLibraryCatalog = c.IsAllowAccessToLibraryCatalog }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the enhanced internal knowhow access enabled company ids.
        /// </summary>
        /// <returns>
        /// Returns company ids
        /// </returns>
        public ICollection<int> GetEnhancedInternalKnowhowAccessEnabledCompanyIds()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(c => c.MarkDeleted != "Y" && c.EnableEnhancedInternalKnowHowAccess).Select(c => c.CompID).ToList();
            }
        }

        /// <summary>
        /// Gets the Company settings data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Company settings data.
        /// </returns>
        public CompanyDataDTO GetCompanySettingsData(int companyId, string subSiteCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyDatas.Join(ctx.SiteInformations, c => c.SiteID, s => s.ID, (c, s) => new { C = c, S = s }).Where(x => x.C.CompID == companyId && x.S.Code == subSiteCode).Select(temp => new CompanyDataDTO() { CompID = temp.C.CompID, LogoImage = temp.C.LogoImage, LogoImageContentType = temp.C.LogoImageContentType }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the name of the companies.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns> Returns the list of company based on name</returns>
        public ICollection<CompanyDTO> GetCompaniesName(string name, int publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companyData = ctx.Companies
                    .Join(ctx.CompanyAccesses, company => company.CompID, companyAccess => companyAccess.CompID, (company, companyAccess) => new { Company = company, CompanyAccess = companyAccess })
                    .Join(ctx.PublicationTitles, publicationTitle => publicationTitle.CompanyAccess.AccessCodeID, publication => publication.AccessCodeID, (publicationTitle, publication) => new { PublicationTitle = publicationTitle, Publication = publication })
                    .Where(item => !item.PublicationTitle.CompanyAccess.IsExcluded && item.Publication.PublisherID == publisherId && item.PublicationTitle.Company.MarkDeleted == DeleteStatus.No)
                    .Select(item => new CompanyDTO { CompID = item.PublicationTitle.Company.CompID, Name = item.PublicationTitle.Company.Name, CompanyType = item.PublicationTitle.Company.CompanyType, IsInternalCompany = item.PublicationTitle.Company.IsInternalCompany, PilotType = item.PublicationTitle.Company.PilotType, IsReportingtoPublisher = item.PublicationTitle.Company.IsReportingtoPublisher, IsAllowReportingToPublisherSdu = item.PublicationTitle.Company.IsAllowReportingToPublisherSdu, IsAllowReportingToPublisherBju = item.PublicationTitle.Company.IsAllowReportingToPublisherBju }).OrderBy(item => item.Name)
                    .Distinct()
                    .ToList();

                if (companyData.Any() && !string.IsNullOrWhiteSpace(name))
                {
                    companyData = companyData.Where(item => item.Name.ToLower(CultureInfo.CurrentCulture).Contains(name.ToLower(CultureInfo.CurrentCulture))).ToList();
                }
                return companyData;
            }
        }

        /// <summary>
        /// Gets the companies by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="isShowInternalCompany">Parameter to identify whether to show internal company or not.</param>
        /// <returns>
        /// Returns the list of company based on name
        /// </returns>
        public ICollection<CompanyDTO> GetCompaniesByName(string name, int publisherId, bool isShowInternalCompany)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (publisherId > 0)
                {
                    var companyData = ctx.Companies
                        .Join(ctx.CompanyAccesses, company => company.CompID, companyAccess => companyAccess.CompID, (company, companyAccess) => new { Company = company, CompanyAccess = companyAccess })
                        .Join(ctx.PublicationTitles, publicationTitle => publicationTitle.CompanyAccess.AccessCodeID, publication => publication.AccessCodeID, (publicationTitle, publication) => new { PublicationTitle = publicationTitle, Publication = publication })
                        .Where(item => item.PublicationTitle.Company.IsReportingtoPublisher == true && !item.PublicationTitle.CompanyAccess.IsExcluded && item.Publication.PublisherID == publisherId && item.PublicationTitle.Company.MarkDeleted == DeleteStatus.No)
                        .Select(item => new CompanyDTO { CompID = item.PublicationTitle.Company.CompID, Name = item.PublicationTitle.Company.Name, CompanyType = item.PublicationTitle.Company.CompanyType, IsInternalCompany = item.PublicationTitle.Company.IsInternalCompany, PilotType = item.PublicationTitle.Company.PilotType }).OrderBy(item => item.Name)
                        .Distinct().ToList();

                    if (companyData.Any())
                    {
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            companyData = companyData.Where(item => item.Name.ToLower(CultureInfo.CurrentCulture).Contains(name.ToLower(CultureInfo.CurrentCulture))).ToList();
                        }
                        if (!isShowInternalCompany)
                        {
                            companyData = companyData.Where(item => item.IsInternalCompany == null || item.IsInternalCompany == false).ToList();
                        }
                    }
                    return companyData;
                }
                else
                {
                    var companyData = ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No).Select(item => new CompanyDTO { CompID = item.CompID, Name = item.Name, CompanyType = item.CompanyType, IsInternalCompany = item.IsInternalCompany, PilotType = item.PilotType }).OrderBy(item => item.Name).ToList();
                    if (companyData.Any())
                    {
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            companyData = companyData.Where(item => item.Name.ToLower(CultureInfo.CurrentCulture).Contains(name.ToLower(CultureInfo.CurrentCulture))).ToList();
                        }
                        if (!isShowInternalCompany)
                        {
                            companyData = companyData.Where(item => item.IsInternalCompany == null || item.IsInternalCompany == false).ToList();
                        }
                    }
                    return companyData;
                }
            }
        }

        /// <summary>
        /// Gets the government companies.
        /// </summary>
        /// <returns>Returns the list of government company</returns>
        public ICollection<CompanyDTO> GetGovernmentCompanies()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No && item.CompanyType == CompanyType.Government).Select(item => new CompanyDTO { CompID = item.CompID, Name = item.Name, CompanyType = item.CompanyType, PilotType = item.PilotType }).ToList();
            }
        }

        /// <summary>
        /// Checks the is sdu publisher.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        public ICollection<int> CheckIsSduPublisher(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    return ctx.Companies.Where(x => companyIds.Contains(x.CompID) && x.IsAllowReportingToPublisherSdu && x.MarkDeleted == DeleteStatus.No).Select(x => x.CompID).ToList();
                }
            }
            return new List<int>();
        }

        /// <summary>
        /// Checks the is bju publisher.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        public ICollection<int> CheckIsBjuPublisher(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    return ctx.Companies.Where(x => companyIds.Contains(x.CompID) && x.IsAllowReportingToPublisherBju && x.MarkDeleted == DeleteStatus.No).Select(x => x.CompID).ToList();
                }
            }
            return new List<int>();
        }

        /// <summary>
        /// Deletes the DeleteCompany SiteAccesses.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanySiteAccesses(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companies = ctx.CompanySiteAccesses.Where(x => companyIds.Contains(x.CompID)).Select(x => x).ToList();
                if (companies.Count > 0)
                {
                    ctx.CompanySiteAccesses.RemoveRange(companies);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanies(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companies = ctx.Companies.Where(x => companyIds.Contains(x.CompID));
                foreach (var company in companies)
                {
                    company.MarkDeleted = "Y";
                    company.DeletedOn = DateTime.Now;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void HardDeleteCompanies(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companies = ctx.Companies.Where(x => companyIds.Contains(x.CompID)).Select(x => x).ToList();
                if (companies.Count > 0)
                {
                    ctx.Companies.RemoveRange(companies);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the company statistics data counts.
        /// </summary>
        /// <param name="logOnStatusToleranceTime">The log on status tolerance time.</param>
        /// <returns>
        /// Return company statistics data set.
        /// </returns>
        public DataSet GetCompanyStatisticsDataCounts(DateTime logOnStatusToleranceTime)
        {
            DataSet companyStatisticsData;
            var userActiveStatusCodes = new List<string>
                {
                    UserActiveStatusCode.Active, UserActiveStatusCode.ActiveRegular, UserActiveStatusCode.ActiveSsoOffice, UserActiveStatusCode.ActiveSsoOutside
                };
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT COUNT(compid) AS PilotCustomerCount FROM company WHERE ISNULL(PilotType,'') <> '' AND Company.MarkDeleted = @MarkDeleted ");
                query.Append("AND (Contract_Start <= @Date) AND (Contract_End IS NULL OR Contract_End >= @Date) ");
                query.Append("SELECT COUNT(compid) AS RegularCustomerCount FROM company WHERE (ISNULL(PilotType,'') = '') AND (ispublisher = 0 OR ispublisher IS NULL) AND CompanyType = @RCompanyType ");
                query.Append("AND MarkDeleted = @MarkDeleted AND (Contract_Start <= @Date) AND (Contract_End IS NULL OR Contract_End >= @Date) ");
                query.Append("SELECT COUNT(compid) AS PublicationCustomerCount FROM company WHERE ispublisher = @IsPublisher AND MarkDeleted = @MarkDeleted AND (Contract_Start <= @Date) ");
                query.Append("AND (Contract_End IS NULL OR Contract_End >= @Date) AND ISNULL(PilotType,'' ) = '' ");
                query.Append("SELECT COUNT(compid) as NotActiveCustomerCount From Company as c where c.MarkDeleted = @MarkDeleted AND Contract_Start > @Date ");
                query.Append("SELECT COUNT(compid) as ExpiredCustomerCount From Company as c where c.MarkDeleted = @MarkDeleted AND Contract_End < @Date ");
                query.Append("SELECT COUNT(compid) AS UniversityCustomerCount FROM company WHERE (ISNULL(PilotType,'') = '') AND CompanyType = @UCompanyType AND MarkDeleted = @MarkDeleted ");
                query.Append("AND (Contract_Start <= @Date) AND (Contract_End IS NULL OR Contract_End >= @Date) ");
                query.Append("SELECT COUNT(compid) AS GovernmentCustomerCount FROM company WHERE CompanyType = @GCompanyType AND MarkDeleted = @MarkDeleted ");
                query.Append("AND (Contract_Start <= @Date) AND (Contract_End IS NULL OR Contract_End >= @Date) ");
                query.Append("Select count(userid) as PilotUsersCount from appuser where compid in(select compid from company where ISNULL(PilotType,'') <> '' and Company.MarkDeleted = @MarkDeleted and (Contract_Start <= @Date) and ");
                query.Append("(Contract_End is null or Contract_End >= @Date)) and MarkDeleted = @MarkDeleted ");
                query.Append("select count(userid) as RegularUserCount from appuser where compid in(select compid from company where (ISNULL(PilotType,'') = '') and (ispublisher = 0 OR ispublisher is null) and CompanyType = @RCompanyType and ");
                query.Append("MarkDeleted = @MarkDeleted and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) and MarkDeleted = @MarkDeleted ");
                query.Append("select count(userid) as PublisherUserCount from appuser where compid in(select compid from company where ispublisher = @IsPublisher and isnull(PilotType, '')= '' and MarkDeleted = @MarkDeleted ");
                query.Append("and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) and MarkDeleted = @MarkDeleted ");
                query.Append("select count(userid) as BlockUserCount from appuser where compid in(select compid from company where MarkDeleted = @MarkDeleted ");
                query.Append("and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) and status=@BlockStatus AND (StartDate Is null Or StartDate <= @Date) and (EndDate is null or EndDate >= @Date) and MarkDeleted = @MarkDeleted ");
                query.Append("select count(userid) as LoggedInUserCount from appuser where compid in(select compid from company where MarkDeleted = @MarkDeleted ");
                query.Append("and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) AND (StartDate Is null Or StartDate <= @Date) and (EndDate is null or EndDate >= @Date) and MarkDeleted = @MarkDeleted ");
                query.Append("AND activestatus in({0}) AND LastActivityOn > @LoginStatusToleranceTime ");
                query.Append("select count(userid) as DeactiveUserCount from appuser where compid in(select compid from company where MarkDeleted = @MarkDeleted ");
                query.Append("and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) and status =@DeactivateStatus AND (StartDate Is null Or StartDate <= @Date)  and (EndDate is null or EndDate >= @Date) and MarkDeleted = @MarkDeleted ");
                query.Append("select count(userid) as UniversityUsersCount from appuser where compid in(select compid as custcompcnt from company where (ISNULL(PilotType,'') = '') and ");
                query.Append("CompanyType = @UCompanyType and MarkDeleted = @MarkDeleted and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) and MarkDeleted = @MarkDeleted ");
                query.Append("select count(UserID) as NotYetLoginUserCount from appuser where status = @ReleasedStatus and lastlogin is null and Markdeleted = @Markdeleted and ");
                query.Append("CompID NOT IN (select compID from Company Where MarkDeleted <> @MarkDeleted) ");
                query.Append("select count(UserID)as LastUsedUserCount from appuser where DATEDIFF(d,CurrentLogin,getdate())>=30 and lastLogin is not null and MarkDeleted = @MarkDeleted ");
                query.Append("and CompID NOT IN (select compID from Company Where MarkDeleted <> @MarkDeleted) ");
                query.Append("select count(UserID)as UnconfirmedUserCount from appuser where status = @UnconfirmedStatus and lastlogin is null and Markdeleted = @Markdeleted and ");
                query.Append("CompID NOT IN (select compID from Company Where MarkDeleted <> @MarkDeleted) ");
                query.Append("select count(userid) as GovernmentUserCount from appuser where compid in(select compid as custcompcnt from company where CompanyType = @GCompanyType ");
                query.Append("and MarkDeleted = @MarkDeleted and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date)) and MarkDeleted = @MarkDeleted ");
                objDb.AddParameter("@RCompanyType", CompanyType.Regular);
                objDb.AddParameter("@UCompanyType", CompanyType.University);
                objDb.AddParameter("@GCompanyType", CompanyType.Government);
                objDb.AddParameter("@MarkDeleted", DeleteStatus.No, DbType.AnsiString);
                objDb.AddParameter("@Date", DateTime.Now.Date);
                objDb.AddParameter("@IsPublisher", 1);
                objDb.AddParameter("@BlockStatus", UserStatusCode.Blocked, DbType.AnsiString);
                objDb.AddParameter("@LoginStatusToleranceTime", logOnStatusToleranceTime);
                objDb.AddParameter("@DeactivateStatus", UserStatusCode.Deactivated, DbType.AnsiString);
                objDb.AddParameter("@ReleasedStatus", UserStatusCode.Released, DbType.AnsiString);
                objDb.AddParameter("@UnconfirmedStatus", UserStatusCode.Unconfirmed, DbType.AnsiString);
                var param = objDb.AddParameters("u", userActiveStatusCodes, DbType.AnsiString);
                companyStatisticsData = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
            }
            return companyStatisticsData;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted">the show deleted.</param>
        /// <returns>
        /// Returns Companies
        /// </returns>
        public ICollection<CompanyDTO> GetCompanies(bool showDeleted)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companyData = !showDeleted
                    ? ctx.Companies.Where(company => company.MarkDeleted == DeleteStatus.No).Select(companyDetails => new CompanyDTO
                    {
                        CompID = companyDetails.CompID,
                        Name = companyDetails.Name
                    }).OrderBy(c => c.Name).ToList()
                    : ctx.Companies.Select(companyDetails => new CompanyDTO
                    {
                        CompID = companyDetails.CompID,
                        Name = companyDetails.Name,
                        MarkDeleted = companyDetails.MarkDeleted,
                        DeletedOn = companyDetails.DeletedOn
                    }).OrderBy(c => c.Name).ToList();
                return companyData;
            }
        }

        /// <summary>
        /// Gets the company sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherSsoId">The publisher sso identifier.</param>
        /// <returns>
        /// Returns company sso details
        /// </returns>
        public DataSet GetCompanies(int? companyId, long publisherSsoId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT  Company.CompID, Company.Name, Company.Contract_Start AS ContractStart, Company.PilotType, Company.Contract_End AS ContractEnd, ISNULL(Company.IsUseKluwerEIP, 0) AS IsKluwerEIP, ISNULL(Company.isExcludeKluwerAccessrightsCheck, 1) AS IsExcludeKluwerAccessrightsCheck, ISNULL(Company.IsPublisher, 0) AS IsPublisher, ISNULL(Company.IsNoAutoCorrectKluwerAccessRights, 1) AS IsNoAutoCorrectKluwerAccessRights, CS.SessionRequestVariable AS SessionRequestVariable, CS.SSOID as CompanySsoId FROM Company");
            sqlQuery.Append(" LEFT OUTER JOIN CompanySSO AS CS ON Company.CompId = CS.CompanyId AND CS.SSOID = @PublisherSsoId");
            sqlQuery.Append(" WHERE Company.MarkDeleted = 'N'");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@PublisherSsoId", publisherSsoId);
                if (companyId.HasValue && companyId.Value > 0)
                {
                    sqlQuery.Append(" AND Company.CompID = @CompanyId ");
                    objDb.AddParameter("@CompanyId", companyId.Value);
                }

                sqlQuery.Append(" ORDER BY Company.Name");
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company data by company id.
        /// </returns>
        public Entity.Company GetCompanyData(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.FirstOrDefault(c => c.CompID == companyId);
            }
        }

        /// <summary>
        /// Updates the specified company.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>Returns true if successfully updated data else false.</returns>
        public bool Update(Entity.Company company)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (company.CompID > 0)
                {
                    var companyData = ctx.Companies.FirstOrDefault(m => m.CompID == company.CompID);
                    if (companyData != null)
                    {
                        companyData.Postcode = company.Postcode;
                        companyData.Contract_End = company.Contract_End;
                        companyData.City = company.City;
                        companyData.ConPerName = company.ConPerName;
                        companyData.Address = company.Address;
                        companyData.Name = company.Name;
                        companyData.PhoneNo = company.PhoneNo;
                        companyData.Contract_Start = company.Contract_Start;
                        companyData.MaxUsers = company.MaxUsers;
                        companyData.IsHelpdesk = company.IsHelpdesk;
                        companyData.HelpdeskEmail = company.HelpdeskEmail;
                        companyData.FeedbackText = company.FeedbackText;
                        companyData.SendNonHtmlHelpdeskEmail = company.SendNonHtmlHelpdeskEmail;
                        companyData.SendBlockNotification = company.SendBlockNotification;
                        companyData.PublisherID = company.PublisherID;
                        companyData.IsPublisher = company.IsPublisher;
                        companyData.IsReportingtoPublisher = company.IsReportingtoPublisher;
                        companyData.ContractAgreements = company.ContractAgreements;
                        companyData.PriContPerEmailAdd = company.PriContPerEmailAdd;
                        companyData.PriContPerFunction = company.PriContPerFunction;
                        companyData.NotifyInternalNews = company.NotifyInternalNews;
                        companyData.IsUseKluwerEIP = company.IsUseKluwerEIP;
                        companyData.IsAllowInternalContent = company.IsAllowInternalContent;
                        companyData.IsMailtoAdmins = company.IsMailtoAdmins;
                        companyData.IsAllowAccountDeactivation = company.IsAllowAccountDeactivation;
                        companyData.IsExcludeKluwerAccessRightsCheck = company.IsExcludeKluwerAccessRightsCheck;
                        companyData.IsNoAutocorrectKluwerAccessRights = company.IsNoAutocorrectKluwerAccessRights;
                        companyData.WhitelistedIpAddressForPublisherSubscriptionApi = company.WhitelistedIpAddressForPublisherSubscriptionApi;
                        companyData.EnableEnhancedInternalKnowHowAccess = company.EnableEnhancedInternalKnowHowAccess;
                        companyData.IsAllowAccessToPublisherSubscriptionApi = company.IsAllowAccessToPublisherSubscriptionApi;
                        companyData.AllowSelfService = company.AllowSelfService;
                        companyData.CompanyType = company.CompanyType;
                        companyData.IsDisplayKnowhowOnPhp = company.IsDisplayKnowhowOnPhp;
                        companyData.AllowInterCompanyDossierSharing = company.AllowInterCompanyDossierSharing;
                        companyData.IsSendUserMailsForPilot = company.IsSendUserMailsForPilot;
                        companyData.SendUserMailsAfterDays = company.SendUserMailsAfterDays;
                        companyData.EnableHelpDeskChat = company.EnableHelpDeskChat;
                        companyData.IsInternalCompany = company.IsInternalCompany;
                        companyData.ModifiedOn = company.ModifiedOn;
                        companyData.LogVisitedDocumentAndSource = company.LogVisitedDocumentAndSource;
                        companyData.PilotType = company.PilotType;
                        companyData.EnableNpsFeedbackCampaign = company.EnableNpsFeedbackCampaign;
                        companyData.EnableNpsDashboard = company.EnableNpsDashboard;
                        companyData.IsAllowNpsFeedbackCampaign = company.IsAllowNpsFeedbackCampaign;
                        companyData.CustomerSegmentId = company.CustomerSegmentId;
                        companyData.IsAllowLibraryBooksViaAPI = company.IsAllowLibraryBooksViaAPI;
                        companyData.IsAllowAccessToLibraryCatalog = company.IsAllowAccessToLibraryCatalog;
                        companyData.BillingEmailAddress = company.BillingEmailAddress;
                        companyData.BillingMethod = company.BillingMethod;
                        companyData.MetadataDeliveryFormat = company.MetadataDeliveryFormat;
                        companyData.AccountManager = company.AccountManager;
                        companyData.IsAllowToBorrowLibraryCatalog = company.IsAllowToBorrowLibraryCatalog;
                        companyData.AllowAccessOfSourceUsageReportToPublisherAdmin = company.AllowAccessOfSourceUsageReportToPublisherAdmin;
                        companyData.SAPId = company.SAPId;
                        companyData.IsAllowToUseDocumentApi = company.IsAllowToUseDocumentApi;
                        companyData.IsAllowReportingToPublisherSdu = company.IsAllowReportingToPublisherSdu;
                        companyData.IsAllowReportingToPublisherBju = company.IsAllowReportingToPublisherBju;
                        companyData.IsAllowAccessToContentApi = company.IsAllowAccessToContentApi;
                        companyData.AllowToLoginViaAutoLoginToken = company.AllowToLoginViaAutoLoginToken;
                        companyData.IsAllowCheckInForUser = company.IsAllowCheckInForUser;
                        companyData.IsAllowToGenerateAutomaticBookCode = company.IsAllowToGenerateAutomaticBookCode;
                        companyData.BookCodeStartValue = company.BookCodeStartValue;
                        companyData.SAPIdSoldTo = company.SAPIdSoldTo;
                        companyData.SAPIdBilling = company.SAPIdBilling;
                        companyData.SAPIdContactPerson = company.SAPIdContactPerson;
                        companyData.RestrictMultipleLoginSessions = company.RestrictMultipleLoginSessions;
                        companyData.AllowPublisherToIncludeBookInAcademicBookshop = company.AllowPublisherToIncludeBookInAcademicBookshop;
                        companyData.AllowAllUsersAccessToLibraryShop = company.AllowAllUsersAccessToLibraryShop;
                        companyData.InvoiceAddress = company.InvoiceAddress;
                        companyData.InvoicePostCode = company.InvoicePostCode;
                        companyData.InvoiceCity = company.InvoiceCity;
                        companyData.InvoiceEmailAddress = company.InvoiceEmailAddress;
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether alumni type exist.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///  Returns true if alumni type exist, otherwise false.
        /// </returns>
        public bool IsAlumniTypeExist(int? id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.Companies.Where(c => c.CompanyType == CompanyType.Alumni && c.MarkDeleted == DeleteStatus.No);
                if (id.HasValue && id.Value > 0)
                {
                    query = query.Where(item => item.CompID != id.Value);
                }
                return query.Count() > 0;
            }
        }

        /// <summary>
        /// Determines whether is company exist for add the specified name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Retruns true if company exist, else false
        /// </returns>
        public bool IsCompanyExistForAdd(string name)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Count(c => c.Name == name && c.MarkDeleted == DeleteStatus.No) > 0;
            }
        }

        /// <summary>
        /// Gets the next company identifier.
        /// </summary>
        /// <returns>Returns next company id.</returns>
        public int GetNextCompanyId()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (ctx.Companies.Max(item => (int?)item.CompID) ?? 0) + 1;
            }
        }

        /// <summary>
        /// Updates the type of the company subscription.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subscriptionType">Type of the subscription.</param>
        public void UpdateCompanySubscriptionType(int companyId, string subscriptionType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (companyId <= 0) return;
                var company = ctx.Companies.FirstOrDefault(s => s.CompID == companyId);
                if (company == null) return;
                company.SubscriptionType = subscriptionType;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the specified company.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>Return company id.</returns>
        public int Add(Entity.Company company)
        {
            if (company != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.Companies.Add(company);
                    ctx.SaveChanges();
                }
                return company.CompID;
            }
            return 0;
        }

        /// <summary>
        /// Determines whether is company code exists for the specified company identifier.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true id company code exists else false</returns>
        public bool IsCompanyCodeExists(string companyCode, int companyId)
        {
            bool isExist;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var count = ctx.CustomerSSODetails.Join(ctx.Companies, sso => sso.CompID, c => c.CompID, (sso, c) => new { Sso = sso, Company = c }).
                    Where(data => data.Company.CompID != companyId && data.Sso.Code.Equals(companyCode) && data.Company.MarkDeleted.Equals(DeleteStatus.No)).Select(d => d.Sso.CompID).Count();
                isExist = count > 0;
            }
            return isExist;
        }
        /// <summary>
        /// Gets the company details for import.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetCompanyDetailsForImport(int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Contract_Start,Contract_End,MaxUsers,(Select count(*) from AppUser where AppUser.CompID = c.CompID and AppUser.MarkDeleted = 'N' and AppUser.IsFree = 0) as ActualUsers ");
            sqlQuery.Append("From Company as c where c.MarkDeleted = 'N' and CompID=@companyId ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@companyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());

            }
        }

        /// <summary>
        /// Determines whether company exist or not during alert processing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if company exists; otherwise false.
        /// </returns>
        public bool IsValidCompanyForAlertProcess(int userId)
        {
            int count;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                count = ctx.AppUsers.Join(ctx.Companies, user => user.CompID, c => c.CompID, (user, c) => new { AppUser = user, Company = c }).
                    Where(x => x.Company.MarkDeleted.Equals(DeleteStatus.No) && x.AppUser.MarkDeleted.Equals(DeleteStatus.No) && x.AppUser.UserID == userId).Select(d => d.Company.CompID).Count();
            }
            return count > 0;
        }

        /// <summary>
        /// Gets the company detail for publication access rights report.
        /// </summary>
        /// <returns>
        /// Returns company details for publication access rights report.
        /// </returns>
        public ICollection<CompanyDTO> GetCompanyDetailForPublicationAccessRightsReport()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var today = DateTime.Now.Date;
                return ctx.Companies.Where(item => item.MarkDeleted.Equals(DeleteStatus.No) && (item.Contract_End.Equals(null) || item.Contract_End >= today)).Select(item => new CompanyDTO { CompID = item.CompID, Contract_Start = item.Contract_Start, Contract_End = item.Contract_End, IsPublisher = item.IsPublisher, PilotType = item.PilotType, IsInternalCompany = item.IsInternalCompany }).ToList();
            }
        }

        /// <summary>
        /// Updates the is user mail sent value for pilot user mail.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void UpdateIsUserMailSentValueForPilotUserMail(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (companyIds != null && companyIds.Count > 0)
                {
                    foreach (var companyId in companyIds)
                    {
                        var companyData = ctx.Companies.FirstOrDefault(c => c.CompID == companyId);
                        if (companyData != null)
                        {
                            companyData.IsUserMailsSent = true;
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the company expiry report data.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <param name="pilotTypes">The pilot types.</param>
        /// <returns>
        /// Returns company expiry report data.
        /// </returns>
        public DataSet GetCompanyExpiryReportData(Entity.Company company, ICollection<string> pilotTypes)
        {
            if (company != null)
            {
                var sqlQuery = new StringBuilder();
                var pilotTypeQuery = pilotTypes != null && pilotTypes.Count > 0 ? " AND PilotType IN (" + string.Join(",", pilotTypes.Select(x => "'" + x.ToSafeSqlString() + "'")) + ")" : " AND ISNULL(PilotType,'') = '' ";
                sqlQuery.Append("SELECT Name CompanyName, Contract_End AS EndDate, IsNULL(IsPublisher, 0) AS IsPublisher, Company.PilotType, DATEDIFF(day, @StartDate, Contract_End) AS ExpiryDays, ");
                sqlQuery.Append("'' as FullName, '' as Email, '' as Publisher, '' as PublicationName, '' as DisplayCode FROM Company ");
                sqlQuery.Append("WHERE MarkDeleted <> 'Y' AND Contract_End IS NOT NULL AND Contract_End > @StartDate AND Contract_End <= @EndDate ");
                sqlQuery.Append(pilotTypeQuery);
                sqlQuery.Append("SELECT Company.Name AS CompanyName,AppUser.EndDate,IsNull(Company.IsPublisher, 0) AS IsPublisher, Company.PilotType,");
                sqlQuery.Append("DATEDIFF(day, @StartDate, AppUser.EndDate) AS ExpiryDays, AppUser.FullName,Email, '' as Publisher, '' as PublicationName, '' as DisplayCode ");
                sqlQuery.Append("FROM AppUser ");
                sqlQuery.Append("INNER JOIN Company ON AppUser.CompId = Company.CompId ");
                sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND AppUser.EndDate IS NOT NULL ");
                sqlQuery.Append("AND AppUser.EndDate > @StartDate AND AppUser.EndDate <= @EndDate ");
                sqlQuery.Append(pilotTypeQuery);
                sqlQuery.Append("SELECT Company.Name AS CompanyName,Final.EndDate, IsNull(Company.IsPublisher, 0) AS IsPublisher, Company.PilotType, DATEDIFF(day, @StartDate, Final.EndDate) AS ExpiryDays, ");
                sqlQuery.Append("'' as FullName, '' as Email, Final.Publisher, '' as PublicationName, '' as DisplayCode  FROM( ");
                sqlQuery.Append("SELECT P.Name AS Publisher, PC.CompId, PC.StartDate, PC.EndDate ");
                sqlQuery.Append("FROM PublisherContract AS PC INNER JOIN Publishers AS P ON P.ID = PC.Publisherid WHERE PC.EndDate IS NOT NULL ) AS Final ");
                sqlQuery.Append("INNER JOIN Company ON Company.CompId = Final.CompId ");
                sqlQuery.Append("WHERE Company.MarkDeleted <> 'Y' AND Final.EndDate IS NOT NULL AND Final.EndDate > @StartDate AND Final.EndDate <= @EndDate ");
                sqlQuery.Append(pilotTypeQuery);
                sqlQuery.Append("ORDER BY Company.Name,Final.Publisher; ");
                sqlQuery.Append("SELECT Company.Name AS CompanyName,Final.EndDate, IsNull(Company.IsPublisher, 0) AS IsPublisher, Company.PilotType, DATEDIFF(day, @StartDate, Final.EndDate) AS ExpiryDays,");
                sqlQuery.Append("'' as FullName, '' as Email, Final.Publisher, Final.PublicationName, Final.DisplayCode FROM ( ");
                sqlQuery.Append("SELECT PT.NAME AS PublicationName, P.Name AS Publisher, PT.DisplayCode, A.AccessCode, A.AccessCodeId,PTC.CompId, PTC.StartDate, PTC.EndDate ");
                sqlQuery.Append("FROM PublicationTitles AS PT ");
                sqlQuery.Append("INNER JOIN Publishers AS P ON P.Id = PT.PublisherId ");
                sqlQuery.Append("RIGHT OUTER JOIN AccessCodes A ON PT.AccessCodeId = A.AccessCodeId ");
                sqlQuery.Append("LEFT OUTER JOIN PubTitleContract AS PTC ON A.AccessCodeId = PTC.AccessCodeId ");
                sqlQuery.Append("WHERE PTC.EndDate IS NOT NULL ) AS Final ");
                sqlQuery.Append("INNER JOIN Company ON Company.CompId = Final.CompId ");
                sqlQuery.Append("WHERE Company.MarkDeleted <> 'Y' AND Final.EndDate IS NOT NULL AND Final.EndDate > @StartDate AND Final.EndDate <= @EndDate ");
                sqlQuery.Append(pilotTypeQuery);
                sqlQuery.Append("ORDER BY Company.Name, Final.PublicationName ");
                DataSet companyData;
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@StartDate", company.Contract_Start);
                    objDb.AddParameter("@EndDate", company.Contract_End);
                    companyData = objDb.ExecuteDataSet(sqlQuery.ToString());
                }
                return companyData;
            }
            return null;
        }

        /// <summary>
        /// Determines whether company is valid for synchronize access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        ///  Returns true if company is valid for synchronize access rights otherwise false.
        /// </returns>
        public bool IsCompanyValidForSyncAccessRights(int companyId, int ssoId)
        {
            bool isExist;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var count = ctx.CompanySSOes.Join(ctx.Companies, sso => sso.CompanyID, c => c.CompID, (sso, c) => new { Sso = sso, Company = c }).
                    Where(data => data.Company.CompID == companyId && data.Company.MarkDeleted.Equals(DeleteStatus.No) && data.Company.IsExcludeKluwerAccessRightsCheck.Equals(false) && !data.Company.Contract_End.Equals(null) && data.Company.Contract_End >= DateTime.Now && data.Sso.SSOID == ssoId).Select(d => d.Company.CompID).Count();
                isExist = count > 0;
            }
            return isExist;
        }

        /// <summary>
        /// Gets the company logo by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Company data DTO
        /// </returns>
        public CompanyDataDTO GetCompanyLogoByUserId(int userId, string subSiteCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyDatas.Join(ctx.AppUsers, cd => cd.CompID, u => u.CompID, (cd, u) => new { cd, u }).Where(q => q.u.UserID.Equals(userId))
                     .Join(ctx.SiteInformations, x => x.cd.SiteID, s => s.ID, (x, s) => new { x, s }).Where(x => x.s.Code.Equals(subSiteCode))
                     .Select(cdDto => new CompanyDataDTO() { CompID = cdDto.x.cd.CompID, LogoImage = cdDto.x.cd.LogoImage, LogoImageContentType = cdDto.x.cd.LogoImageContentType }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company data by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public ICollection<CompanyData> GetCompanyDataByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyDatas.Where(x => x.CompID == companyId).ToList();
            }
        }

        /// <summary>
        /// Deletes the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteCompanyData(int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companyData = ctx.CompanyDatas.FirstOrDefault(x => x.CompID == companyId && x.SiteID == subSiteId);
                if (companyData != null)
                {
                    ctx.CompanyDatas.Remove(companyData);
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Gets the logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Company data DTO
        /// </returns>
        public CompanyDataDTO GetLogo(int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyDatas.Where(x => x.CompID == companyId && x.SiteID == subSiteId).Select(cdDto => new CompanyDataDTO() { LogoImage = cdDto.LogoImage, LogoImageContentType = cdDto.LogoImageContentType }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company data site ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns site ids as per company id.
        /// </returns>
        public ICollection<int> GetCompanyDataSiteIds(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyDatas.Where(x => x.CompID == companyId).Select(x => x.SiteID).ToList();
            }
        }

        /// <summary>
        /// Gets the hard delete company list.
        /// </summary>
        /// <returns>
        /// Returns hard delete company ids.
        /// </returns>
        public DataSet GetHardDeleteCompanyIds()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompID as Id,'" + CleanupMessageConstants.HardDeleteMessage + "' as DeleteReason,Name from company  where  (DeletedOn < DATEADD(YEAR,-1,CONVERT(date,getdate())) or (Contract_End < DATEADD(YEAR,-1,CONVERT(date,getdate())) and DeletedOn is null ))  and  MarkDeleted ='Y'  ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the soft delete company list.
        /// </summary>
        /// <returns>
        /// Returns soft delete company ids.
        /// </returns>
        public DataSet GetCompaniesForSoftDeletion()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompID as Id,Name from company  where (Contract_End< DATEADD(MONTH,-6,CONVERT(date,getdate())) ) and MarkDeleted <>'Y' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets soft delete company users
        /// </summary>
        /// <param name="companyIds">The company id identifier.</param>
        /// <returns>Returns the list of soft delete user list</returns>
        public ICollection<AppUserDTO> GetSoftDeleteCompanyUsers(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var users = ctx.AppUsers.Where(x => companyIds.Contains(x.CompID)).Select(x => new AppUserDTO { MarkDeleted = x.MarkDeleted, DeletedOn = x.DeletedOn, UserID = x.UserID }).ToList();
                return users;
            }
        }

        /// <summary>
        /// Updates the modified on.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void UpdateModifiedOn(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var company = ctx.Companies.FirstOrDefault(item => item.CompID == companyId);
                if (company != null)
                {
                    company.ModifiedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the active companies.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns list of active  companies
        /// </returns>
        public ICollection<CompanyDTO> GetActiveCompaniesForFeatureAccess(long featureId)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.MarkDeleted != "Y" && x.Contract_Start <= today && (x.Contract_End.Equals(null) || x.Contract_End >= today) &&
                !ctx.FeatureUserAccesses.Where(p => p.FeatureId == featureId && p.UserId == null).Select(p => p.CompanyId).Contains(x.CompID)).
                Select(x => new CompanyDTO { Name = x.Name, CompID = x.CompID }).OrderBy(x => x.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the active companies for feature role access.
        /// </summary>
        /// <returns>Returns the list of companies</returns>
        public ICollection<CompanyDTO> GetActiveCompaniesForFeatureRoleAccess()
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.MarkDeleted != "Y" && x.Contract_Start <= today && (x.Contract_End.Equals(null) || x.Contract_End >= today))
                .Select(x => new CompanyDTO { Name = x.Name, CompID = x.CompID }).OrderBy(x => x.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the customers by publisher identifier.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns customers.
        /// </returns>
        public DataSet GetCustomersByPublisherId(int publisherId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompId, Name, PilotType FROM Company ");
            sqlQuery.Append("WHERE MarkDeleted = 'N' AND CompId IN ");
            sqlQuery.Append("(SELECT DISTINCT CompId FROM VW_AccessRightsWithContract WHERE UserID IS NULL ");
            sqlQuery.Append("AND AccessCodeId IN (SELECT AccessCodeId FROM PublicationTitles WHERE [Status] = 'Y' AND PublisherId = @PublisherId)) ");
            sqlQuery.Append("AND ((Contract_Start <= CONVERT(DATETIME,CONVERT(VARCHAR,getdate(),110),110)) AND (Contract_End IS NULL OR Contract_End >= CONVERT(DATETIME,CONVERT(VARCHAR,getdate(),110),110)))");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@PublisherId", publisherId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>Returns the total number of companies</returns>
        public int CheckHealth()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Count();
            }
        }

        /// <summary>
        /// Skips the user limit check.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Determines whether user limit is checked.
        /// </returns>
        public bool SkipUserLimitCheck(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.CustomerSSODetails, c => c.CompID, csd => csd.CompID, (c, csd) => new { Company = c, CustomerSSODetail = csd }).Count(x => x.Company.CompID == companyId && x.Company.MarkDeleted != "Y" && x.Company.SubscriptionType == "S" && !x.CustomerSSODetail.CheckUserLimit) > 0;
            }
        }

        /// <summary>
        /// Determines whether  user is from pilot company or not.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if is pilot company. otherwise returns false.
        /// </returns>
        public bool IsPilotCompany(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var company = (from appuser in ctx.AppUsers
                               join cmp in ctx.Companies on appuser.CompID equals cmp.CompID
                               where appuser.UserID == userId && appuser.MarkDeleted != "Y" && cmp.MarkDeleted != "Y"
                               select new CompanyDTO { PilotType = cmp.PilotType }).FirstOrDefault();

                return company != null && !string.IsNullOrWhiteSpace(company.PilotType);
            }
        }

        /// <summary>
        /// Determines whether show separate widget for company internal news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if, is show separate widget for company internal news otherwise; returns false.
        /// </returns>
        public bool IsShowSeparateWidgetForCompanyInternalNews(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { company, user }).Where(x => x.user.UserID == userId && x.company.MarkDeleted == DeleteStatus.No && x.user.MarkDeleted == DeleteStatus.No).Select(x => x.company.IsShowSeparateWidgetForCompanyInternalNews).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the by company statistics identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanyStatisticsByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CompanyStatistics WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the company ids for send source access rights change report.
        /// </summary>
        /// <returns>
        /// Returns company ids.
        /// </returns>
        public ICollection<int> GetCompanyIdsForSendSourceAccessRightsChangeReport()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var today = DateTime.Now.Date;
                return ctx.Companies.Where(c => c.MarkDeleted != "Y" && c.Contract_Start <= today && (c.Contract_End.Equals(null) || c.Contract_End >= today)).Select(c => c.CompID).ToList();

            }
        }

        /// <summary>
        /// Deletes the app users.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteAppUserByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryUser = "DELETE FROM AppUser where CompID in (select CompID from RecentlyViewedCompany where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryUser, param));
            }
        }

        /// <summary>
        /// Deletes the app users.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanyByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryCompany = "DELETE FROM Company where CompID in (select CompID from RecentlyViewedCompany where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryCompany, param));
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteRecentlyViewCompany(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM RecentlyViewedCompany WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the SelfServiceEmailSuffix.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteSelfServiceEmailSuffix(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM SelfServiceEmailSuffix where CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteRecentlyViewUsers(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM RecentlyViewedCompany WHERE  UserID in(select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the company data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanyDataByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CompanyData WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the companies for source access rights change report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for source access rights change  report
        /// </returns>
        public ICollection<CompanyDTO> GetCompaniesForSourceAccessRightsChangeReport()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var today = DateTime.Now.Date;
                return ctx.Companies.Where(x => x.MarkDeleted != "Y" && x.Contract_Start <= today && (x.Contract_End.Equals(null) || x.Contract_End >= today)).Select(x => new CompanyDTO { Name = x.Name, CompID = x.CompID }).OrderBy(x => x.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the primary contact information.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Company primary contact information
        /// </returns>
        public CompanyDTO GetPrimaryContactInformation(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.CompID == id).Select(item => new CompanyDTO
                {
                    Name = item.Name,
                    ConPerName = item.ConPerName,
                    Postcode = item.Postcode,
                    PhoneNo = item.PhoneNo,
                    City = item.City
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company unique identifier by company identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns uniqueId
        /// </returns>
        public string GetCompanyUniqueIdById(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == id).Select(x => x.UniqueId).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the unique identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        public void UpdateUniqueId(int companyId, string uniqueId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var company = ctx.Companies.FirstOrDefault(item => item.CompID == companyId);
                if (company != null)
                {
                    company.UniqueId = uniqueId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether to allow library books via API by the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if the specified user identifier is allow library books via API; otherwise, false.
        /// </returns>
        public bool IsAllowLibraryBooksViaApi(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { company, user }).Where(x => x.user.UserID == userId && x.company.MarkDeleted == DeleteStatus.No && x.user.MarkDeleted == DeleteStatus.No).Select(x => x.company.IsAllowLibraryBooksViaAPI).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the companies for NPS dashboard by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns the list of company based on name.
        /// </returns>
        public ICollection<CompanyDTO> GetCompaniesForNpsDashboardByName(string name)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No && item.EnableNpsFeedbackCampaign);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    query = query.Where(item => item.Name.Contains(name));
                }
                return query.Select(item => new CompanyDTO { CompID = item.CompID, Name = item.Name, CompanyType = item.CompanyType }).OrderBy(item => item.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the company details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Company
        /// </returns>
        public CompanyDTO GetCompanyDetailsByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { company, user })
                    .Where(x => x.user.UserID == userId).Select(x => new CompanyDTO
                    {
                        CompID = x.company.CompID,
                        Name = x.company.Name,
                        IsAllowToBorrowLibraryCatalog = x.company.IsAllowToBorrowLibraryCatalog,
                        IsAllowCheckInForUser = x.company.IsAllowCheckInForUser,
                        IsPublisher = x.company.IsPublisher,
                        IsUseKluwerEIP = x.company.IsUseKluwerEIP,
                        IsAllowInternalContent = x.company.IsAllowInternalContent,
                        CompanyType = x.company.CompanyType,
                        EnableHelpDeskChat = x.company.EnableHelpDeskChat,
                        EnableHelpDeskChatAtCompanyLevel = x.company.EnableHelpDeskChatAtCompanyLevel,
                        ModifiedOn = x.company.ModifiedOn,
                        LogVisitedDocumentAndSource = x.company.LogVisitedDocumentAndSource,
                        CustomerSegmentId = x.company.CustomerSegmentId,
                        IsAllowAccessToLibraryCatalog = x.company.IsAllowAccessToLibraryCatalog,
                        EnableNpsDashboard = x.company.EnableNpsDashboard,
                        AllowAccessOfSourceUsageReportToPublisherAdmin = x.company.AllowAccessOfSourceUsageReportToPublisherAdmin,
                        IsAllowToUseDocumentApi = x.company.IsAllowToUseDocumentApi,
                        IsInternalCompany = x.company.IsInternalCompany,
                        IsSsoPasswordGenerated = x.user.IsSsoPasswordGenerated,
                        IsIgnoreSso = x.user.IsIgnoreSSO,
                        AlternativeUserId = x.user.AlternativeUserID,
                        IsAllowUserLevelPasswordGeneration = x.user.IsAllowUserLevelPasswordGeneration,
                        RestrictMultipleLoginSessions = x.company.RestrictMultipleLoginSessions,
                        AllowAllUsersAccessToLibraryShop = x.company.AllowAllUsersAccessToLibraryShop
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether is allow NPS dashboard to company admin the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// True if is allow NPS dashboard to company admin the specified company identifier otherwise false.
        /// </returns>
        public bool IsAllowNpsDashboardToCompanyAdmin(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId).Select(x => x.EnableNpsDashboard).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether the publisher exist for company for specified publisher identifier.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="companyId"></param>
        /// <returns>
        /// True if publisher exist for company for specified publisher identifier; otherwise false.
        /// </returns>
        public bool IsPublisherExistForCompany(int publisherId, int? companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return companyId.HasValue
                    ? ctx.Companies.Count(item => item.CompID != companyId && item.MarkDeleted.Equals(DeleteStatus.No) && item.PublisherID == publisherId) > 0
                    : ctx.Companies.Count(item => item.MarkDeleted.Equals(DeleteStatus.No) && item.PublisherID == publisherId) > 0;
            }
        }

        /// <summary>
        /// Gets the company ids by customer segment identifier.
        /// </summary>
        /// <param name="customerSegmentId">The customer segment identifier.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        public ICollection<int> GetCompanyIdsByCustomerSegmentId(long customerSegmentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No && item.UniqueId != null && item.CustomerSegmentId == customerSegmentId).Select(x => x.CompID).ToList();
            }
        }

        /// <summary>
        /// Determines whether is allow to use document API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        public bool IsAllowToUseDocumentApi(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { Company = company, User = user }).Where(x => x.Company.MarkDeleted == DeleteStatus.No && x.User.UserID == userId && x.User.MarkDeleted == DeleteStatus.No).Select(x => x.Company.IsAllowToUseDocumentApi).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company's sso details.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Company's sso details.
        /// </returns>
        public CompanyDTO GetCompanySsoDetails(string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { Company = company, User = user }).Where(x => x.Company.SubscriptionType == SubscriptionTypeCode.Sso && x.Company.MarkDeleted == DeleteStatus.No && x.User.MarkDeleted == DeleteStatus.No && x.User.Email == email).Select(x => new CompanyDTO { SubscriptionType = x.Company.SubscriptionType, IsIgnoreSso = x.User.IsIgnoreSSO, CompID = x.Company.CompID, CompanyType = x.Company.CompanyType, IsSsoPasswordGenerated = x.User.IsSsoPasswordGenerated }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether the specified user identifier is allow access to content API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is allow access to content API; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAllowAccessToContentApi(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.AppUsers, company => company.CompID, user => user.CompID, (company, user) => new { Company = company, User = user }).Where(x => x.Company.MarkDeleted == DeleteStatus.No && x.User.UserID == userId && x.User.MarkDeleted == DeleteStatus.No).Select(x => x.Company.IsAllowAccessToContentApi).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether is content API access enable for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// true indicate content API access enable for the specified company.
        /// </returns>
        public bool IsContentApiAccessEnable(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId && x.MarkDeleted == DeleteStatus.No).Select(x => x.IsAllowAccessToContentApi).FirstOrDefault();
            }
        }


        /// <summary>
        /// Gets the company detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company detail.
        /// </returns>
        public CompanyDTO GetCompanyDetail(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId).Select(x => new CompanyDTO { CompanyType = x.CompanyType, AllowInterCompanyDossierSharing = x.AllowInterCompanyDossierSharing }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company language preference.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company default language
        /// </returns>
        public string GetCompanyLanguagePreferenceByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyLanguageAccesses
                    .Join(ctx.AppUsers, companyLanguageAccesses => companyLanguageAccesses.CompanyId, user => user.CompID, (companyLanguageAccesses, user) => new { CompanyLanguageAccesses = companyLanguageAccesses, User = user })
                    .Join(ctx.Languages, languages => languages.CompanyLanguageAccesses.LanguageId, language => language.Id, (languages, language) => new { Languages = languages, Language = language })
                    .Where(item => item.Languages.User.UserID == userId && item.Languages.CompanyLanguageAccesses.IsDefault)
                    .Select(item => item.Language.CultureCode).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the company type</returns>
        public string GetCompanyType(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId).Select(x => x.CompanyType).FirstOrDefault();
            }
        }

        /// <summary>
        /// Displays the knowhow on PHP.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// if true then display knowhow content on php otherwise do not display
        /// </returns>
        public bool DisplayLibraryCatalogOnPhp(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(c => c.CompID == companyId).Select(c => c.IsAllowAccessToLibraryCatalog).FirstOrDefault();

            }
        }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <returns>
        /// Returns account managers list.
        /// </returns>
        public ICollection<string> GetAccountManagers()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No && item.AccountManager != null).Select(x => x.AccountManager).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the company ids by account managers.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <returns>Returns the company ids.</returns>
        public ICollection<int> GetCompanyIdsByAccountManagers(ICollection<string> accountManagers)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No && accountManagers.Contains(item.AccountManager)).Select(x => x.CompID).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the company data for general report.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <param name="kluwerSsoDetailsId"></param>
        /// <returns>
        /// Return company data for general report
        /// </returns>
        public DataSet GetCompanyDataForGeneralReport(ICollection<string> accountManagers, ICollection<int> companyIds, ICollection<long> customerSegmentIds, ICollection<long> customerSegmentUnitIds, int startOffset, int endOffset, int kluwerSsoDetailsId)
        {
            var sqlQuery = new StringBuilder();
            var countQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompID, Name, Contract_Start, Contract_End, MaxUsers, ActiveUsers, PilotType, CompanyType, SAPId, CustomerSegment, CustomerSubSegment, AccountManager, ContactPersonName, ContactPersonEmail, ContactPersonPhoneNo, SubscriptionType, ISNULL(SSOStatus,0) AS SSOStatus, AllowAllUsersAccessToLibraryShop, CT FROM ");
            sqlQuery.Append("(SELECT CompID, Name, Contract_Start, Contract_End, MaxUsers, ActiveUsers, PilotType, CompanyType, SAPId, CustomerSegment, CustomerSubSegment, AccountManager, ContactPersonName, ContactPersonEmail, ContactPersonPhoneNo, SubscriptionType, SSOStatus, AllowAllUsersAccessToLibraryShop, CT, ROW_NUMBER() OVER(ORDER BY c.name) as RowNum FROM ");
            sqlQuery.Append("(SELECT company.CompID, company.Name, Contract_Start, Contract_End, MaxUsers, company.PilotType, company.CompanyType, company.SAPId, company.AllowAllUsersAccessToLibraryShop, company.SubscriptionType, company.AccountManager, company.ConPerName AS ContactPersonName, company.PriContPerEmailAdd as ContactPersonEmail, company.PhoneNo as ContactPersonPhoneNo, CustomerSegment.Name AS CustomerSubSegment, CustomerSegmentUnit.Name AS CustomerSegment, ISNULL(SSOStatus,0) AS SSOStatus, ");
            sqlQuery.Append("(SELECT COUNT(*) FROM AppUser WHERE CompID = company.CompID AND MarkDeleted = 'N' AND (AppUser.Status <>'D' AND AppUser.Status <>'B' AND AppUser.Status <>'F')) as ActiveUsers, ");
            sqlQuery.Append("(SELECT SessionRequestVariable FROM CompanySSO WHERE CompanySSO.CompanyID = company.CompID AND CompanySSO.SSOID = " + kluwerSsoDetailsId.ToString(CultureInfo.InvariantCulture) + ") AS CT ");
            sqlQuery.Append("FROM Company as company ");
            sqlQuery.Append("LEFT JOIN CustomerSegment ON Company.CustomerSegmentId = CustomerSegment.Id ");
            sqlQuery.Append("LEFT JOIN CustomerSegmentUnit ON CustomerSegment.CustomerSegmentUnitId = CustomerSegmentUnit.Id ");
            sqlQuery.Append("LEFT JOIN CustomerSSODetail ON CustomerSSODetail.CompID  = Company.CompID ");
            ApplyFilters(accountManagers, companyIds, customerSegmentIds, customerSegmentUnitIds, sqlQuery);
            sqlQuery.Append(") AS c ) AS comp WHERE comp.RowNum BETWEEN " + startOffset.ToString(CultureInfo.InvariantCulture) + " AND " + endOffset.ToString(CultureInfo.InvariantCulture));
            countQuery.Append(" SELECT COUNT(*) AS TotalRows FROM Company");
            ApplyFilters(accountManagers, companyIds, customerSegmentIds, customerSegmentUnitIds, countQuery);
            var companiesData = GetCompaniesData(accountManagers, companyIds, customerSegmentIds, customerSegmentUnitIds, sqlQuery);
            var totalCount = GetCompaniesData(accountManagers, companyIds, customerSegmentIds, customerSegmentUnitIds, countQuery);
            var dsFinal = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (companiesData != null && companiesData.Tables.Count > 0)
            {
                companiesData.Tables[0].TableName = "Company";
                dsFinal.Tables.Add(companiesData.Tables[0].Copy());
            }
            if (totalCount != null && totalCount.Tables.Count > 0)
            {
                totalCount.Tables[0].TableName = "TotalCount";
                dsFinal.Tables.Add(totalCount.Tables[0].Copy());
            }
            return dsFinal;
        }

        /// <summary>
        /// Gets the self service setting.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company dto
        /// </returns>
        public CompanyDTO GetSelfServiceSetting(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId).Select(x => new CompanyDTO { CompanyType = x.CompanyType, AllowSelfService = x.AllowSelfService }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company ids for general report.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <returns>Returns the company ids.</returns>
        public DataSet GetCompanyIdsForGeneralReport(ICollection<string> accountManagers, ICollection<int> companyIds, ICollection<long> customerSegmentIds, ICollection<long> customerSegmentUnitIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompID FROM Company as company ");
            ApplyFilters(accountManagers, companyIds, customerSegmentIds, customerSegmentUnitIds, sqlQuery);
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("am", accountManagers, DbType.AnsiString);
                var param1 = objDb.AddParameters("cid", companyIds);
                var param2 = objDb.AddParameters("csid", customerSegmentIds);
                var param3 = objDb.AddParameters("csuid", customerSegmentUnitIds);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param, param1, param2, param3));
            }
        }

        /// <summary>
        /// Gets the helpdesk details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the helpdesk details.
        /// </returns>
        public CompanyDTO GetHelpdeskDetails(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompID == companyId && x.MarkDeleted == DeleteStatus.No).Select(x => new CompanyDTO { IsHelpdesk = x.IsHelpdesk, HelpdeskEmail = x.HelpdeskEmail }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Applies the filters.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        private static void ApplyFilters(ICollection<string> accountManagers, ICollection<int> companyIds, ICollection<long> customerSegmentIds, ICollection<long> customerSegmentUnitIds, StringBuilder sqlQuery)
        {
            if (accountManagers.HasItem())
            {
                sqlQuery.Append(" WHERE company.AccountManager IN ({0}) AND company.MarkDeleted = 'N'");
            }
            else if (companyIds.HasItem())
            {
                sqlQuery.Append(" WHERE company.CompID IN ({1}) AND company.MarkDeleted = 'N'");
            }
            else if (customerSegmentIds.HasItem())
            {
                sqlQuery.Append(" WHERE company.CustomerSegmentId IN ({2}) AND company.MarkDeleted = 'N'");
            }
            else if (customerSegmentUnitIds.HasItem())
            {
                sqlQuery.Append(" WHERE company.CustomerSegmentId IN (SELECT Id FROM CustomerSegment where CustomerSegmentUnitId IN ({3})) AND company.MarkDeleted = 'N'");
            }
            else
            {
                sqlQuery.Append(" WHERE  company.MarkDeleted = 'N' ");
            }
        }

        /// <summary>
        /// Gets the companies data.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <returns></returns>
        private DataSet GetCompaniesData(ICollection<string> accountManagers, ICollection<int> companyIds, ICollection<long> customerSegmentIds, ICollection<long> customerSegmentUnitIds, StringBuilder sqlQuery)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("am", accountManagers, DbType.AnsiString);
                var param1 = objDb.AddParameters("cid", companyIds);
                var param2 = objDb.AddParameters("csid", customerSegmentIds);
                var param3 = objDb.AddParameters("csuid", customerSegmentUnitIds);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param, param1, param2, param3));
            }
        }

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAlumniCompanyExist()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Count(x => x.CompanyType == CompanyType.Alumni && x.MarkDeleted == DeleteStatus.No) > 0;
            }
        }

        /// <summary>
        /// Gets the alumni company.
        /// </summary>
        /// <returns>
        /// Returns Company dto
        /// </returns>
        public CompanyDTO GetAlumniCompany()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(x => x.CompanyType == CompanyType.Alumni && x.MarkDeleted == DeleteStatus.No).Select(x => new CompanyDTO { CompID = x.CompID, Contract_Start = x.Contract_Start, Contract_End = x.Contract_End }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Allows all users access to library shop.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if allow all users access to library shop; otherwise false.
        /// </returns>
        public bool AllowAllUsersAccessToLibraryShop(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(c => c.CompID == companyId && c.MarkDeleted == DeleteStatus.No).Select(c => c.AllowAllUsersAccessToLibraryShop).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company ids by customer segment ids.
        /// </summary>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>

        public ICollection<int> GetCompanyIdsByCustomerSegmentIds(ICollection<long> customerSegmentIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.MarkDeleted == DeleteStatus.No && customerSegmentIds.Contains((long)item.CustomerSegmentId)).Select(x => x.CompID).ToList();
            }
        }

        /// <summary>
        /// Gets the company ids by customer segment unit ids.
        /// </summary>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        public ICollection<int> GetCompanyIdsByCustomerSegmentUnitIds(ICollection<long> customerSegmentUnitIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Join(ctx.CustomerSegments, c => c.CustomerSegmentId, cs => cs.Id, (c, cs) => new { c, cs }).Where(q => customerSegmentUnitIds.Contains(q.cs.CustomerSegmentUnitId)
                     && q.c.MarkDeleted == DeleteStatus.No).Select(cdDto => cdDto.c.CompID).ToList();
            }
        }

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns billing information
        /// </returns>
        public CompanyDTO GetBillingInformation(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => item.CompID == companyId && item.MarkDeleted == DeleteStatus.No).Select(item => new CompanyDTO
                {
                    InvoiceAddress = item.InvoiceAddress,
                    InvoicePostCode = item.InvoicePostCode,
                    InvoiceCity = item.InvoiceCity,
                    InvoiceEmailAddress = item.InvoiceEmailAddress
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the billing information.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>
        /// Returns true, if billing information updated successfully; Otherwise, false.
        /// </returns>
        public bool UpdateBillingInformation(Entity.Company company)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var billingInformation = ctx.Companies.FirstOrDefault(item => item.CompID == company.CompID);
                if (billingInformation != null)
                {
                    billingInformation.InvoiceAddress = company.InvoiceAddress;
                    billingInformation.InvoicePostCode = company.InvoicePostCode;
                    billingInformation.InvoiceCity = company.InvoiceCity;
                    billingInformation.InvoiceEmailAddress = company.InvoiceEmailAddress;
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether allow publisher to include book in academic bookshop for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if allow publisher to include book in academic bookshop; otherwise, false.
        /// </returns>
        public bool IsAllowPublisherToIncludeBookInAcademicBookshop(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var company = ctx.Companies.FirstOrDefault(item => item.CompID == companyId && item.MarkDeleted == DeleteStatus.No && item.IsPublisher.HasValue && item.IsPublisher.Value);
                if (company != null)
                {
                    return company.AllowPublisherToIncludeBookInAcademicBookshop;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the companies by identifier.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <returns>
        /// Returns companies 
        /// </returns>
        public ICollection<string> GetCompaniesById(ICollection<int> ids)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies.Where(item => ids.Contains(item.CompID) && item.MarkDeleted == DeleteStatus.No).Select(item => item.Name).ToList();
            }
        }

        #endregion
    }
}
