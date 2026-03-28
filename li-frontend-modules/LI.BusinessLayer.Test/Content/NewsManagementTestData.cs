using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// News management test data class.
    /// </summary>
    public static class NewsManagementTestData
    {
        #region Properties

        /// <summary>
        /// Gets the company news.
        /// </summary>
        /// <value>
        /// The company news.
        /// </value>
        public static Data.Entity.News CompanyNews
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 1,
                    Header = "Test",
                    News1 = "Test News",
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28
                };
            }
        }

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <value>
        /// The news.
        /// </value>
        public static Data.Entity.News News
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 2,
                    Header = "Test",
                    News1 = "Test News",
                    IsArchive = true,
                    IsSendEmail = true,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    SiteID = null,
                    CompanyType = 1
                };
            }
        }

        /// <summary>
        /// Gets the news data.
        /// </summary>
        /// <value>
        /// The news data.
        /// </value>
        public static Data.Entity.News NewsData
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 2,
                    Header = "Test",
                    News1 = "Test News",
                    IsArchive = true,
                    IsSendEmail = true,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    SiteID = null,
                    CompanyType = 1
                };
            }
        }

        /// <summary>
        /// Gets or sets the news file data.
        /// </summary>
        /// <value>
        /// The news file data.
        /// </value>
        public static Data.Entity.News NewsFileData
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 2,
                    Header = "Test",
                    News1 = "Test News",
                    IsArchive = true,
                    IsSendEmail = true,
                    IsEnable = true,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    IsUploadMethod = true,
                    SiteID = null,
                    CompanyType = 1
                };
            }
        }

        /// <summary>
        /// Gets the news data for create.
        /// </summary>
        /// <value>
        /// The news data for create.
        /// </value>
        public static Data.Entity.News NewsDataForCreate
        {
            get
            {
                return new Data.Entity.News
                {
                    
                    Header = "Test",
                    News1 = "Test News",
                    IsArchive = true,
                    IsSendEmail = true,
                    IsEnable = true,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    SiteID = null,
                    CompanyType = 1
                };
            }
        }

        /// <summary>
        /// Gets the news is enable data.
        /// </summary>
        /// <value>
        /// The news is enable data.
        /// </value>
        public static Data.Entity.News NewsIsEnableData
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 2,
                    Header = "Test",
                    News1 = "Test News",
                    IsArchive = true,
                    IsSendEmail = false,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    SiteID = null,
                    CompanyType = 1,
                    IsEnable = true
                };
            }
        }

        /// <summary>
        /// Gets the empty save news.
        /// </summary>
        /// <value>
        /// The empty save news.
        /// </value>
        public static News EmptySaveNews
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the empty news.
        /// </summary>
        /// <value>
        /// The empty news.
        /// </value>
        public static Data.Entity.News EmptyNews
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the application user list dto.
        /// </summary>
        /// <value>
        /// The application user list dto.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dto")]
        public static List<AppUserDTO> AppUserListDto
        {
            get
            {
                var userList = new List<AppUserDTO>();
                {
                    var appUser = new AppUserDTO { UserID = 1, FullName = "test1", Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new AppUserDTO { UserID = 2, FullName = "test2", Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
                return userList;
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public static List<UserDetail> UserDetails
        {
            get
            {
                var userList = new List<UserDetail>();
                {
                    var appUser = new UserDetail { UserId = 1, Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new UserDetail { UserId = 2, Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
                return userList;
            }
        }

        /// <summary>
        /// Gets the invalid user details.
        /// </summary>
        /// <value>
        /// The invalid user details.
        /// </value>
        public static List<UserDetail> InvalidUserDetails
        {
            get
            {
                var userList = new List<UserDetail>();
                {
                    var appUser = new UserDetail { UserId = 1, Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new UserDetail { UserId = 21, Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
                return userList;
            }
        }

        /// <summary>
        /// Gets the add company news.
        /// </summary>
        /// <value>
        /// The add company news.
        /// </value>
        public static News AddCompanyNews
        {
            get
            {
                return new News
                {
                    Id = 1,
                    Header = "test",
                    SubSiteId = 1,
                    ExpiryDays = -1,
                    IsEnable = true,
                    IsSendEmail = true,
                    Content = "test content",
                    CompanyId = 1,
                    LoggedInUserId = 1,
                };
            }
        }

        /// <summary>
        /// Gets the add news.
        /// </summary>
        /// <value>
        /// The add news.
        /// </value>
        public static News AddNews
        {
            get
            {
                return new News
                {
                    Id = null,
                    Header = "test",
                    SubSiteId = 1,
                    ExpiryDays = -1,
                    IsEnable = true,
                    IsSendEmail = true,
                    Content = "test content",
                    CompanyId = 1,
                    LoggedInUserId = 1,
                };
            }
        }

        /// <summary>
        /// Gets the news detail for upload file.
        /// </summary>
        /// <value>
        /// The news detail for upload file.
        /// </value>
        public static News NewsDetailForUploadFile
        {
            get
            {
                var newsDetails = new News
                {
                    Id = 1,
                    Header = "test",
                    SubSiteId = 1,
                    ExpiryDays = -1,
                    IsEnable = true,
                    IsSendEmail = true,
                    Content = "test content",
                    CompanyId = 1,
                    IsUploadMethod = true,
                    LoggedInUserId = 1
                };
                newsDetails.UserDetails.AddRange(UserDetails);
                return newsDetails;
            }
        }

        /// <summary>
        /// Gets the news detail for upload invalid user.
        /// </summary>
        /// <value>
        /// The news detail for upload invalid user.
        /// </value>
        public static News NewsDetailForUploadInvalidUser
        {
            get
            {
                var newsDetails = new News
                {
                    Id = 1,
                    Header = "test",
                    SubSiteId = 1,
                    ExpiryDays = -1,
                    IsEnable = true,
                    IsSendEmail = true,
                    Content = "test content",
                    CompanyId = 1,
                    IsUploadMethod = true,
                    LoggedInUserId = 1
                };
                newsDetails.UserDetails.AddRange(InvalidUserDetails);
                return newsDetails;
            }
        }

        /// <summary>
        /// Gets the news detail for re upload file.
        /// </summary>
        /// <value>
        /// The news detail for re upload file.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Re")]
        public static News NewsDetailForReUploadFile
        {
            get
            {
                var newsDetails = new News
                {
                    Id = 1,
                    Header = "test",
                    SubSiteId = 1,
                    ExpiryDays = -1,
                    IsEnable = true,
                    IsSendEmail = true,
                    Content = "test content",
                    IsUploadMethod = true,
                    CompanyId = 1,
                    LoggedInUserId = 1,
                    IsReUploadUsers = true

                };
                newsDetails.UserDetails.AddRange(UserDetails);
                return newsDetails;
            }
        }

        /// <summary>
        /// Gets the add company news null logged in.
        /// </summary>
        /// <value>
        /// The add company news null logged in.
        /// </value>
        public static News AddCompanyNewsNullLoggedIn
        {
            get
            {
                return new News
                {
                    Id = 1,
                    Header = "test",
                    SubSiteId = 1,
                    ExpiryDays = -1,
                    IsEnable = true,
                    Content = "test content",
                    CompanyId = 1
                };
            }
        }

        /// <summary>
        /// Gets the update admin news.
        /// </summary>
        /// <value>
        /// The update admin news.
        /// </value>
        public static News UpdateAdminNews
        {
            get
            {
                var news = new News
                {
                    Id = 2,
                    Header = "test",
                    IsArchive = false,
                    SubSiteId = 1,
                    CompanyType = 1,
                    IsEnable = true,
                    ExpiryDays = 28,
                    Content = "test content",
                    LoggedInUserId = 1
                };
                news.SelectedRoles.AddRange(SecurityRoles);
                news.SelectedAccessCodes.AddRange(AccessCodeIds);
                news.SelectedCustomerSegments.AddRange(CustomerSegmentIds);
                news.SelectedLanguageCodes.AddRange(LanguageIds);
                return news;
            }
        }

        /// <summary>
        /// Gets the add admin email news.
        /// </summary>
        /// <value>
        /// The add admin email news.
        /// </value>
        public static News AddAdminEmailNews
        {
            get
            {
                var news = new News
                {
                    Header = "test",
                    IsArchive = false,
                    SubSiteId = 1,
                    CompanyType = 1,
                    IsSendEmail = true,
                    IsEnable = true,
                    ExpiryDays = 28,
                    Content = "test content",
                    LoggedInUserId = 1,
                };
                news.SelectedRoles.AddRange(SecurityRoles);
                news.SelectedAccessCodes.AddRange(AccessCodeIds);
                news.SelectedCustomerSegments.AddRange(CustomerSegmentIds);
                news.SelectedLanguageCodes.AddRange(LanguageIds);
                return news;
            }
        }

        /// <summary>
        /// Gets the add admin news.
        /// </summary>
        /// <value>
        /// The add admin news.
        /// </value>
        public static News AddAdminNews
        {
            get
            {
                var news = new News
                {
                    Header = "test",
                    IsArchive = false,
                    SubSiteId = 1,
                    CompanyType = 1,
                    IsEnable = true,
                    ExpiryDays = 28,
                    Content = "test content",
                    LoggedInUserId = 1,
                };
                news.SelectedRoles.AddRange(SecurityRoles);
                news.SelectedAccessCodes.AddRange(AccessCodeIds);
                news.SelectedCustomerSegments.AddRange(CustomerSegmentIds);
                news.SelectedLanguageCodes.AddRange(LanguageIds);
                return news;
            }
        }

        /// <summary>
        /// Gets the add admin null news letter.
        /// </summary>
        /// <value>
        /// The add admin null news letter.
        /// </value>
        public static News AddAdminNullNewsletter
        {
            get
            {
                return new News
                {
                    Header = "test",
                    IsArchive = false,
                    IsSendEmail = true,
                    SubSiteId = 1,
                    CompanyType = 1,
                    IsEnable = true,
                    ExpiryDays = 28,
                    Content = "test content",
                    LoggedInUserId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public static List<string> UserRoles
        {
            get
            {
                var userRoles = new List<string>
                    {
                        UserRole.LegalIntelligenceAdministrator
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the company admin user roles.
        /// </summary>
        /// <value>
        /// The company admin user roles.
        /// </value>
        public static List<string> CompanyAdminUserRoles
        {
            get
            {
                var userRoles = new List<string>
                    {
                        UserRole.CompanyAdministrator
                    };
                return userRoles;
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
                    new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
                    new CompanySiteAccessDTO { ID = 2, SiteID =1, SiteName = "PI"}
                };
            }
        }

        /// <summary>
        /// Gets the expected company site access list.
        /// </summary>
        /// <value>
        /// The expected company site access list.
        /// </value>
        public static List<Model.BusinessModel.SubSite.SubSiteInformation> ExpectedCompanySiteAccessList
        {
            get
            {
                return new List<Model.BusinessModel.SubSite.SubSiteInformation>
                {
                    new Model.BusinessModel.SubSite.SubSiteInformation {Id = 1, Name = "LI"}
                };
            }
        }

        /// <summary>
        /// Gets the security roles.
        /// </summary>
        /// <value>
        /// The security roles.
        /// </value>
        public static ICollection<string> SecurityRoles
        {
            get
            {
                return new List<string>
                {
                    UserRole.LegalIntelligenceAdministrator
                };
            }
        }

        /// <summary>
        /// Gets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public static ICollection<int> AccessCodeIds
        {
            get
            {
                return new List<int>
                {
                    166,
                    2739
                };
            }
        }

        /// <summary>
        /// Gets the customer segment ids.
        /// </summary>
        /// <value>
        /// The customer segment ids.
        /// </value>
        public static ICollection<long> CustomerSegmentIds
        {
            get
            {
                return new List<long>
                {
                    21,
                    24
                };
            }
        }

        /// <summary>
        /// Gets the language ids.
        /// </summary>
        /// <value>
        /// The language ids.
        /// </value>
        public static ICollection<long> LanguageIds
        {
            get
            {
                return new List<long>
                {
                    1,
                    2
                };
            }
        }

        #endregion
    }
}