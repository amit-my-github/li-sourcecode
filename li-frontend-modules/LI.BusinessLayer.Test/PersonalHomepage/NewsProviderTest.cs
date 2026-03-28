using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// News provider class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class NewsProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock news repository
        /// </summary>
        private Mock<INewsRepository> _mockNewsRepository;

        /// <summary>
        /// The target
        /// </summary>
        private INewsProvider _target;

        /// <summary>
        /// The sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The application user repository
        /// </summary>
        private Mock<IAppUserRepository> _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNewsRepository = new Mock<INewsRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _appUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new NewsProvider(subSiteCode, _mockNewsRepository.Object, _appUserRepository.Object, _mockSubSiteInformation.Object, _mockCompanyRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };

        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation: Result return news list.
        /// </summary>
        [TestMethod]
        public void GetHomepageNewsTest()
        {
            //Arrange
            const int userId = 114788;
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(UserCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetHomepageNews(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetNewsList);

            //Act
            var actual = _target.GetHomepageNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation:It will return regular news.
        /// </summary>
        [TestMethod]
        public void GetHomepageNewsWhenIsShowSeparateWidgetForCompanyInternalNewsIsDisableTest()
        {
            //Arrange
            const int userId = 114788;
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(UserCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(false);
            _mockNewsRepository.Setup(x => x.GetHomepageNews(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetNewsList);

            //Act
            var actual = _target.GetHomepageNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation:It will return null.
        /// </summary>
        [TestMethod]
        public void GetHomepageNewsWithNullUserIdTest()
        {
            //Act
            var actual = _target.GetHomepageNews(0);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation: Result will return null news list while returned dataset has no row.
        /// </summary>
        [TestMethod]
        public void GetHomepageNewsForNullReturnedDataTest()
        {
            //Arrange
            const int userId = 114788;
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(UserCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetHomepageNews(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetEmptyNewsList);

            //Act
            var actual = _target.GetHomepageNews(userId);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation: Result  news list while company type is university.
        /// </summary>
        [TestMethod]
        public void GetHomepageNewsForUniversityType()
        {
            //Arrange
            const int userId = 114788;
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(CompanyTypeDataUniversity);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetHomepageNews(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetNewsList);

            //Act
            var actual = _target.GetHomepageNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation: Result will news list while company type is government.
        /// </summary>
        [TestMethod]
        public void GetHomepageNewsForGovernmentType()
        {
            //Arrange
            const int userId = 114788;
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(CompanyTypeDataGovernment);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetHomepageNews(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetNewsList);

            //Act
            var actual = _target.GetHomepageNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get homepage company news method.
        /// Expectation: Result return company news list.
        /// </summary>
        [TestMethod]
        public void GetHomepageCompanyNewsTest()
        {
            //Arrange
            const int userId = 111198;
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(UserCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);
            _mockNewsRepository.Setup(x => x.GetCompanyNewsHomepage(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(GetCompanyNewsList);

            //Act
            var actual = _target.GetHomepageCompanyNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get homepage news method.
        /// Expectation:It will return null.
        /// </summary>
        [TestMethod]
        public void GetHomepageCompanyNewsWithNullUserIdTest()
        {
            //Act
            var actual = _target.GetHomepageCompanyNews(0);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get homepage company news method.
        /// Expectation: Result null company news list while returned dataset has no row.
        /// </summary>
        [TestMethod]
        public void GetHomepageCompanyNewsForNullReturnedDataTest()
        {
            //Arrange
            const int userId = 114988;
            _mockNewsRepository.Setup(x => x.GetCompanyNewsHomepage(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(GetEmptyNewsList);
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(UserCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);

            //Act
            var actual = _target.GetHomepageCompanyNews(userId);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get homepage company news method.
        /// Expectation: Result company news list while company type is university.
        /// </summary>
        [TestMethod]
        public void GetHomepageCompanyNewsForUniversityType()
        {
            //Arrange
            const int userId = 199999;
            _mockNewsRepository.Setup(x => x.GetCompanyNewsHomepage(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(GetCompanyNewsList);
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(CompanyTypeDataUniversity);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);

            //Act
            var actual = _target.GetHomepageCompanyNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get homepage company news method.
        /// Expectation: Result company news list while company type is government.
        /// </summary>
        [TestMethod]
        public void GetHomepageCompanyNewsForGovernmentType()
        {
            //Arrange
            const int userId = 114788;
            _mockNewsRepository.Setup(x => x.GetCompanyNewsHomepage(It.IsAny<int>(), It.IsAny<AppUserDTO>(), It.IsAny<SiteInformationDTO>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(GetCompanyNewsList);
            _appUserRepository.Setup(x => x.GetUserCompanyDetailByUserId(It.IsAny<int>())).Returns(CompanyTypeDataGovernment);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode("LI")).Returns(SiteInformations[0]);

            //Act
            var actual = _target.GetHomepageCompanyNews(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the site informations.
        /// </summary>
        /// <value>
        /// The site informations.
        /// </value>
        private static List<SiteInformationDTO> SiteInformations
        {
            get
            {
                return new List<SiteInformationDTO>
                {
                   new SiteInformationDTO{ID = 1,Name = "test1"},
                   new SiteInformationDTO{ID = 2,Name = "test2"},
                   new SiteInformationDTO{ID = 3,Name = "test3"}
                };
            }
        }

        /// <summary>
        /// Gets the news list.
        /// </summary>
        /// <returns>
        /// Returns news list
        /// </returns>
        private static DataSet GetNewsList
        {
            get
            {
                var data = new DataSet("News")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var table = new DataTable { Locale = CultureInfo.InvariantCulture };
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("Header", typeof(string));
                table.Columns.Add("News", typeof(string));
                table.Columns.Add("DateAdded", typeof(DateTime));
                table.Columns.Add("CompId", typeof(int));
                table.Columns.Add("Category", typeof(string));
                var row = table.NewRow();
                row["Id"] = 1457;
                row["Header"] = "Heavy Rain New";
                row["News"] = "Hello";
                row["DateAdded"] = DateTime.Now;
                row["Category"] = NewsCategory.Website;
                table.Rows.Add(row);
                row = table.NewRow();
                row["Id"] = 1457;
                row["Header"] = "Heavy Rain !flood on city";
                row["News"] = "Hello City";
                row["DateAdded"] = DateTime.Now;
                row["Category"] = NewsCategory.Website;
                table.Rows.Add(row);

                data.Tables.Add(table);
                return data;
            }
        }

        /// <summary>
        /// Gets the company news list.
        /// </summary>
        /// <returns>
        /// Returns company news list
        /// </returns>
        private static DataSet GetCompanyNewsList
        {
            get
            {
                var data = new DataSet("News")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var table = new DataTable { Locale = CultureInfo.InvariantCulture };
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("Header", typeof(string));
                table.Columns.Add("News", typeof(string));
                table.Columns.Add("DateAdded", typeof(DateTime));
                table.Columns.Add("CompId", typeof(int));
                table.Columns.Add("Category", typeof(string));
                var row = table.NewRow();
                row["Id"] = 1457;
                row["Header"] = "Heavy cold in city";
                row["News"] = "Hello !city ";
                row["DateAdded"] = DateTime.Now;
                row["CompId"] = 1;
                row["Category"] = NewsCategory.Website;
                table.Rows.Add(row);
                row = table.NewRow();
                row["Id"] = 1458;
                row["Header"] = "flood on city";
                row["News"] = "Hello City !weather forecase";
                row["DateAdded"] = DateTime.Now;
                row["CompId"] = 1;
                row["Category"] = NewsCategory.Website;
                table.Rows.Add(row);
                data.Tables.Add(table);
                return data;
            }
        }

        /// <summary>
        /// Gets the get empty news list.
        /// </summary>
        /// <value>
        /// The get empty news list.
        /// </value>
        private static DataSet GetEmptyNewsList
        {
            get
            {
                var data = new DataSet("News")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var table = new DataTable { Locale = CultureInfo.InvariantCulture };
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("Header", typeof(string));
                table.Columns.Add("News", typeof(string));
                table.Columns.Add("DateAdded", typeof(DateTime));
                table.Columns.Add("CompId", typeof(int));
                data.Tables.Add(table);
                return data;
            }
        }

        /// <summary>
        /// Gets the user company data.
        /// </summary>
        /// <value>
        /// The user company data.
        /// </value>
        private static AppUserDTO UserCompanyData
        {
            get
            {
                var userCompanyData = new AppUserDTO
                {
                    CompID = 711,
                    CreateDate = DateTime.Now,
                    CompanyType = CompanyType.Regular
                };
                return userCompanyData;
            }
        }

        /// <summary>
        /// Gets the company type data university.
        /// </summary>
        /// <value>
        /// The company type data university.
        /// </value>
        private static AppUserDTO CompanyTypeDataUniversity
        {
            get
            {
                var userCompanyData = new AppUserDTO
                {
                    CompID = 711,
                    CreateDate = DateTime.Now,
                    CompanyType = CompanyType.University
                };
                return userCompanyData;
            }
        }

        /// <summary>
        /// Gets the company type data government.
        /// </summary>
        /// <value>
        /// The company type data government.
        /// </value>
        private static AppUserDTO CompanyTypeDataGovernment
        {
            get
            {
                var userCompanyData = new AppUserDTO
                {
                    CompID = 711,
                    CreateDate = DateTime.Now,
                    CompanyType = CompanyType.Government
                };
                return userCompanyData;
            }
        }

        #endregion
    }
}