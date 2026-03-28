using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using PublicationTitle = LI.Model.BusinessModel.Publisher.PublicationTitle;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Customer subscription test class
    /// </summary>
    [TestClass]
    public class CustomerSubscriptionTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomerSubscription _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock publication title code repository
        /// </summary>
        private Mock<IPublicationTitleCodeRepository> _mockPublicationTitleCodeRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockPublicationTitleCodeRepository = new Mock<IPublicationTitleCodeRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _target = new CustomerSubscription(SubSiteCode.LegalIntelligence, _mockCompanyRepository.Object, _mockAppUserRepository.Object, _mockPublicationTitlesRepository.Object, _mockPublicationTitleCodeRepository.Object, _mockSubSiteInformation.Object, _mockLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test to authorize data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithInvalidUserIdTest()
        {
            //Act
            var actual = _target.IsAuthorized(0, "10.0.1.126");

            //Assert
            _mockAppUserRepository.Verify(x => x.GetCompanyId(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyData(It.IsAny<int>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccessOnPublicationSubscriptionInformation, actual);
        }

        /// <summary>
        /// Scenario: Test to authorize data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedNoAccessOnPublicationSubscriptionStatusTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyDataNotAllowPublicationSubscription);

            //Act
            var actual = _target.IsAuthorized(1, "10.0.1.126");

            //Assert

            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccessOnPublicationSubscriptionInformation, actual);
        }


        /// <summary>
        /// Scenario: Test to authorize data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithNoPublisherTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyDataNoPublisher);

            //Act
            var actual = _target.IsAuthorized(1, "10.0.1.126");

            //Assert

            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccessOnPublicationSubscriptionInformation, actual);
        }

        /// <summary>
        /// Scenario: Test to authorize data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedUnauthorizedIpAddressStatusTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyDataUnauthorizedIpAddress);

            //Act
            var actual = _target.IsAuthorized(1, "10.0.1.126");

            //Assert

            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UnauthorizedIpAddress, actual);
        }

        /// <summary>
        /// Scenario: Test to authorize data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithInvalidCompanyIdTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns((int?)null);

            //Act
            var actual = _target.IsAuthorized(1, "10.0.1.126");

            //Assert
            _mockCompanyRepository.Verify(x => x.GetCompanyData(It.IsAny<int>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccessOnPublicationSubscriptionInformation, actual);
        }

        /// <summary>
        /// Scenario: Test to authorize data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyData);

            //Act
            var actual = _target.IsAuthorized(1, "10.0.1.126");

            //Assert

            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }


        /// <summary>
        /// Scenario: Test to get customers data.
        /// Expectation: Returns response with customer data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCustomersTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            var expectedCustomerSubscriptionResponse = new CustomerSubscriptionResponse
            {
                Count = 2
            };
            expectedCustomerSubscriptionResponse.Customers.AddRange(new List<Customer>
                {
                    new Customer
                    {
                        Id = 1,
                        Name = "Demo"
                    },
                    new Customer()
                    {
                        Id=2,
                        Name = "GTL"
                    }
                });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(5);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyData);
            _mockCompanyRepository.Setup(x => x.GetCustomersByPublisherId(It.IsAny<int>())).Returns(CustomerData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.GetCustomers(5);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Count, actual.Count);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.Count, actual.Customers.Count);
            Assert.IsNotNull(actual.Customers);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(0).Id, actual.Customers.ElementAt(0).Id);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(0).Name, actual.Customers.ElementAt(0).Name);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(1).Id, actual.Customers.ElementAt(1).Id);
            Assert.AreEqual("Pilot", actual.Customers.ElementAt(1).Name);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PublisherSubscriptionApiInvoked, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<data><resultCount>2</resultCount></data>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
        }

        /// <summary>
        /// Scenario: Test to get publication subscription details.
        /// Expectation: Returns response with customer name and publication titles data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPublicationTitlesByCompanyIdTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            var expectedPublicationSubscriptionResponse = new PublicationSubscriptionResponse
            {
                Count = 2,
                CompanyName = "GTL"
            };
            expectedPublicationSubscriptionResponse.PublicationTitles.AddRange(new List<PublicationTitle>
            {
                new PublicationTitle
                {
                    Name = "HelloBackoffice",
                    Code = "HelloBackoffice"
                },
                new PublicationTitle
                {
                    Name = "ARBAC",
                    Code = "ARBAC"
                }
            });
            expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.AddRange(new List<string>
            {
                "CSH-TOC-92",
                "PRD-96058371"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyData);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesByCompanyId(It.IsAny<int>(), It.IsAny<int>())).Returns(PublicationTitlesData);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleCodesByCompanyId(It.IsAny<int>(), It.IsAny<int>())).Returns(PublicationTitleCodesData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.GetPublicationTitlesByCompanyId(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.Count, actual.Count);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.CompanyName, actual.CompanyName);
            Assert.IsNotNull(actual.PublicationTitles);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.Count, actual.PublicationTitles.Count);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).Name, actual.PublicationTitles.ElementAt(0).Name);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).Code, actual.PublicationTitles.ElementAt(0).Code);
            Assert.IsNotNull(actual.PublicationTitles.ElementAt(0).PublisherCodes);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(0), actual.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(0));
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(1), actual.PublicationTitles.ElementAt(1).PublisherCodes.ElementAt(0));
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(1).Name, actual.PublicationTitles.ElementAt(1).Name);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(1).Code, actual.PublicationTitles.ElementAt(1).Code);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PublisherSubscriptionApiInvoked, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<data><companyId>1</companyId><resultCount>2</resultCount></data>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company data not allow publication subscription.
        /// </summary>
        /// <value>
        /// The company data not allow publication subscription.
        /// </value>
        private static Data.Entity.Company CompanyDataNotAllowPublicationSubscription => new Data.Entity.Company { IsAllowAccessToPublisherSubscriptionApi = false, PublisherID = 2, IsPublisher = true };

        /// <summary>
        /// Gets the company data no publisher.
        /// </summary>
        /// <value>
        /// The company data no publisher.
        /// </value>
        private static Data.Entity.Company CompanyDataNoPublisher => new Data.Entity.Company { IsAllowAccessToPublisherSubscriptionApi = false };

        /// <summary>
        /// Gets the company data unauthorized ip address.
        /// </summary>
        /// <value>
        /// The company data unauthorized ip address.
        /// </value>
        private static Data.Entity.Company CompanyDataUnauthorizedIpAddress => new Data.Entity.Company { IsAllowAccessToPublisherSubscriptionApi = true, WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.1.128", PublisherID = 2, IsPublisher = true };

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static Data.Entity.Company CompanyData => new Data.Entity.Company { IsAllowAccessToPublisherSubscriptionApi = true, WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.1.126", PublisherID = 2, IsPublisher = true, Name = "GTL" };

        /// <summary>
        /// Gets the customer data.
        /// </summary>
        /// <value>
        /// The customer data.
        /// </value>
        private static DataSet CustomerData
        {
            get
            {
                var customers = new DataSet("Customers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var customer = new DataTable("Customer")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                customer.Clear();
                customer.Columns.Add("CompId", typeof(int));
                customer.Columns.Add("Name", typeof(string));
                customer.Columns.Add("PilotType", typeof(string));
                var row = customer.NewRow();
                row["CompId"] = 1;
                row["Name"] = "Demo";
                row["PilotType"] = null;
                customer.Rows.Add(row);
                row = customer.NewRow();
                row["CompId"] = 2;
                row["Name"] = "GTL";
                row["PilotType"] = PilotType.Customer;
                customer.Rows.Add(row);
                customers.Tables.Add(customer);
                return customers;
            }
        }

        /// <summary>
        /// Gets the publication titles data.
        /// </summary>
        /// <value>
        /// The publication titles data.
        /// </value>
        private static DataSet PublicationTitlesData
        {
            get
            {
                var publicationTitles = new DataSet("PublicationTitles")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitle = new DataTable("PublicationTitle")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                publicationTitle.Clear();
                publicationTitle.Columns.Add("Id", typeof(int));
                publicationTitle.Columns.Add("Name", typeof(string));
                publicationTitle.Columns.Add("DisplayCode", typeof(string));
                var row = publicationTitle.NewRow();
                row["Id"] = 1;
                row["Name"] = "HelloBackoffice";
                row["DisplayCode"] = "HelloBackoffice";
                publicationTitle.Rows.Add(row);
                row = publicationTitle.NewRow();
                row["Id"] = 3;
                row["Name"] = "ARBAC";
                row["DisplayCode"] = "ARBAC";
                publicationTitle.Rows.Add(row);
                publicationTitles.Tables.Add(publicationTitle);
                return publicationTitles;
            }
        }

        /// <summary>
        /// Gets the publication title codes data.
        /// </summary>
        /// <value>
        /// The publication title codes data.
        /// </value>
        private static DataSet PublicationTitleCodesData
        {
            get
            {
                var publicationTitleCodes = new DataSet("PublicationTitleCodes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitleCode = new DataTable("PublicationTitleCodes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                publicationTitleCode.Clear();
                publicationTitleCode.Columns.Add("PublicationTitleId", typeof(long));
                publicationTitleCode.Columns.Add("ExternalCode", typeof(string));
                var row = publicationTitleCode.NewRow();
                row["PublicationTitleId"] = 1;
                row["ExternalCode"] = "CSH-TOC-92";
                publicationTitleCode.Rows.Add(row);
                row = publicationTitleCode.NewRow();
                row["PublicationTitleId"] = 3;
                row["ExternalCode"] = "PRD-96058371";
                publicationTitleCode.Rows.Add(row);
                publicationTitleCodes.Tables.Add(publicationTitleCode);
                return publicationTitleCodes;
            }
        }

        /// <summary>
        /// Gets the publication codes.
        /// </summary>
        /// <value>
        /// The publication codes.
        /// </value>
        public static ICollection<string> PublicationCodes => new List<string>
        {
            "CSH-TOC-92",
            "PRD-96058371"
        };

        #endregion
    }
}