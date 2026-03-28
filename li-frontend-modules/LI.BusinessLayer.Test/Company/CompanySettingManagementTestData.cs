using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Suggestions test data class
    /// </summary>
    public static class CompanySettingManagementTestData
    {

        #region Properties

        /// <summary>
        /// Gets the list of site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        public static List<CompanySettingSiteConfiguration> CompanySettingSiteConfiguration
        {
            get
            {
                return new List<CompanySettingSiteConfiguration>
                {
                    new CompanySettingSiteConfiguration { SubSiteId = 1, SubSiteName = "Legal Intelligence",IsLogoExists = true,Logo = LogoDetail},
                    new CompanySettingSiteConfiguration { SubSiteId = 2, SubSiteName = "Tax Intelligence",IsLogoExists = true,Logo = LogoDetail}
                };
            }
        }

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        public static List<CompanySiteAccessDTO> CompanySiteAccessList
        {
            get
            {
                return new List<CompanySiteAccessDTO>
                {
                    new CompanySiteAccessDTO {ID = 1, ThemeColor = "#0000", SiteID = 1},
                    new CompanySiteAccessDTO {ID = 2, ThemeColor = "#23000", SiteID = 2}
                };
            }
        }

        /// <summary>
        /// Gets the companydata.
        /// </summary>
        /// <value>
        /// The companydata.
        /// </value>
        public static CompanyDTO CompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    CompID = 1,
                    Name = "new company",
                    ConPerName = "sdfs",
                    Address = "sdf",
                    Postcode = "sdf",
                    City = "sdf",
                    PhoneNo = "sdf",
                    IsHelpdesk = null,
                    HelpdeskEmail = "sdf",
                    FeedbackText = "sdf",
                    PriContPerEmailAdd = "sdf",
                    IsShowSeparateWidgetForCompanyInternalNews = true
                };
            }
        }

        /// <summary>
        /// Gets the companydata.
        /// </summary>
        /// <value>
        /// The companydata.
        /// </value>
        public static CompanyDTO InvalidCompanyData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the companydata.
        /// </summary>
        /// <value>
        /// The companydata.
        /// </value>
        public static List<CompanySiteAccessDTO> InvalidCompanySiteAccessList
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the companydata.
        /// </summary>
        /// <value>
        /// The companydata.
        /// </value>
        public static CompanySettingData CompanySettingData
        {
            get
            {
                return new CompanySettingData
                {
                    Id = 1,
                    Name = "new company",
                    ContactPersonName = "sdfs",
                    Address = "sdf",
                    Postcode = "sdf",
                    City = "sdf",
                    PhoneNumber = "sdf",
                    IsHelpdesk = null,
                    HelpdeskEmail = "sdf",
                    FeedbackText = "sdf",
                    ContactPersonEmailAddress = "sdf",
                    UserId = 1,
                    CompanySettingSiteConfiguration = CompanySettingSiteConfiguration,
                    ModifiedOn = DateTime.Now,
                    IsShowSeparateWidgetForCompanyInternalNews = true
                };
            }
        }

        /// <summary>
        /// Gets the companydata.
        /// </summary>
        /// <value>
        /// The companydata.
        /// </value>
        public static AppUserDTO UserDetail
        {
            get
            {
                return new AppUserDTO
                {
                    FullName = "Test Name"
                };
            }
        }

        /// <summary>
        /// Get the Company data.
        /// </summary>
        /// <value>
        /// The Company data.
        /// </value>
        public static CompanyDataDTO CompanyDetail
        {
            get
            {
                return new CompanyDataDTO
                {
                    CompID = 1,
                    LogoImage = new byte[] { 100, 32, 31, 24 },
                    LogoImageContentType = "image/jpeg"
                };
            }
        }

        /// <summary>
        /// Get the Company data.
        /// </summary>
        /// <value>
        /// The Company data.
        /// </value>
        public static Logo LogoDetail
        {
            get
            {
                return new Logo
                {
                    LogoImage = new byte[] { 100, 32, 31, 24 },
                    LogoImageContentType = "image/jpeg"
                };
            }
        }

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        public static ICollection<CompanySiteAccess> CompanySiteAccessData
        {
            get
            {
                return new Collection<CompanySiteAccess>
                {
                    new CompanySiteAccess {ID = 1, ThemeColor = "#0000", SiteID = 1},
                    new CompanySiteAccess {ID = 2, ThemeColor = "#23000", SiteID = 2}
                };
            }
        }

        #endregion
    }
}
