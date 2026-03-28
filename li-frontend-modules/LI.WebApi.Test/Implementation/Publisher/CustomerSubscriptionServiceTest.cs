using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.ServiceProxy.Publisher;
using LI.WebApi.Controllers.Version2.Publisher;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Publisher;
using LI.WebApi.Models.Version2.Publisher;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.WebApi.Test.Implementation.Publisher
{
    /// <summary>
    /// Customer subscription service test class
    /// </summary>
    [TestClass]
    public class CustomerSubscriptionServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomerSubscriptionService _target;

        /// <summary>
        /// The mock customer subscription service proxy
        /// </summary>
        private Mock<ICustomerSubscriptionServiceProxy> _mockCustomerSubscriptionServiceProxy;

        /// <summary>
        /// The API controller mockup
        /// </summary>
        private ApiControllerMockup<BaseApiController> _apiControllerMockup;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCustomerSubscriptionServiceProxy = new Mock<ICustomerSubscriptionServiceProxy>();
            _mockCustomerSubscriptionServiceProxy.SetupAllProperties();
            var controller = new CustomerSubscriptionV2Controller();
            _apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "publisher", new Uri("https://localhost/LIWebApi/publisher/subscription/customers"));
            _apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            _apiControllerMockup.Set();
            _target = new CustomerSubscriptionService(_mockCustomerSubscriptionServiceProxy.Object) { Controller = controller };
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
        /// Scenario: Test method to authorize data.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithUnauthorizedIpAddressTest()
        {
            //Arrange
            _mockCustomerSubscriptionServiceProxy.Setup(x => x.IsAuthorized(It.IsAny<int>(), It.IsAny<string>())).Returns(ResponseStatus.UnauthorizedIpAddress);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Requested operation can not be performed due to unauthorized IP address", actual);
        }

        /// <summary>
        /// Scenario: Test method to authorize data.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithNoAccessOnPublicationSubscriptionInformationTest()
        {
            //Arrange
            _mockCustomerSubscriptionServiceProxy.Setup(x => x.IsAuthorized(It.IsAny<int>(), It.IsAny<string>())).Returns(ResponseStatus.NoAccessOnPublicationSubscriptionInformation);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Access Denied for publisher subscription", actual);
        }

        /// <summary>
        /// Scenario: Test method to authorize data.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedTest()
        {
            //Arrange
            _mockCustomerSubscriptionServiceProxy.Setup(x => x.IsAuthorized(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method to get customers data.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetCustomersTest()
        {
            //Arrange
            var expectedCustomerSubscriptionResponse = new CustomerSubscriptionResponse
            {
                Count = 2
            };
            expectedCustomerSubscriptionResponse.Customers.AddRange(
                new List<Customer>
                {
                    new Customer
                    {
                        Id = 1,
                        Name = "Demo"
                    },
                    new Customer
                    {
                        Id = 2,
                        Name = "GTL"
                    }
                });
            _mockCustomerSubscriptionServiceProxy.Setup(x => x.GetCustomers(It.IsAny<int>())).Returns(CustomerSubscriptionResponseData);

            //Act
            var actual = _target.GetCustomers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Count, actual.Count);
            Assert.IsNotNull(actual.Customers);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(0).Id, actual.Customers.ElementAt(0).Id);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(0).Name, actual.Customers.ElementAt(0).Name);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(1).Id, actual.Customers.ElementAt(1).Id);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(1).Name, actual.Customers.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test method to get publication titles data.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesByCompanyIdTest()
        {
            //Arrange
            var expectedPublicationSubscriptionResponse = new PublicationSubscriptionResponse
            {
                Count = 2,
                CompanyName = "Nintec"
            };
            expectedPublicationSubscriptionResponse.PublicationTitles.AddRange(
                new List<PublicationTitle>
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
            _mockCustomerSubscriptionServiceProxy.Setup(x => x.GetPublicationTitlesByCompanyId(It.IsAny<int>(), It.IsAny<int>())).Returns(PublicationSubscriptionResponseData);

            //Act
            var actual = _target.GetPublicationTitlesByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.Count, actual.Count);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.CompanyName, actual.CompanyName);
            Assert.IsNotNull(actual.PublicationTitles);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).Name, actual.PublicationTitles.ElementAt(0).Name);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).Code, actual.PublicationTitles.ElementAt(0).Code);
            Assert.IsNotNull(actual.PublicationTitles.ElementAt(0).PublisherCodes);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(0), actual.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(0));
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(1), actual.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(1));
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(1).Name, actual.PublicationTitles.ElementAt(1).Name);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(1).Code, actual.PublicationTitles.ElementAt(1).Code);
        }

        /// <summary>
        /// Scenario: Test method to get publication titles data.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesByCompanyIdWithInvalidCompanyIdTest()
        {
            //Act
            var actual = _target.GetPublicationTitlesByCompanyId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockCustomerSubscriptionServiceProxy.Verify(x => x.GetPublicationTitlesByCompanyId(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the customer subscription response data.
        /// </summary>
        /// <value>
        /// The customer subscription response data.
        /// </value>
        private static Model.BusinessModel.Publisher.CustomerSubscriptionResponse CustomerSubscriptionResponseData
        {
            get
            {
                var customerSubscriptionResponse = new Model.BusinessModel.Publisher.CustomerSubscriptionResponse
                {
                    Count = 2
                };
                customerSubscriptionResponse.Customers.AddRange(new List<Model.BusinessModel.Publisher.Customer>
                {
                    new Model.BusinessModel.Publisher.Customer
                    {
                        Id = 1,
                        Name = "Demo"
                    },
                    new Model.BusinessModel.Publisher.Customer
                    {
                        Id = 2,
                        Name = "GTL"
                    }
                });
                return customerSubscriptionResponse;
            }
        }

        /// <summary>
        /// Gets the publication subscription response data.
        /// </summary>
        /// <value>
        /// The publication subscription response data.
        /// </value>
        private static Model.BusinessModel.Publisher.PublicationSubscriptionResponse PublicationSubscriptionResponseData
        {
            get
            {
                var publicationSubscriptionResponse = new Model.BusinessModel.Publisher.PublicationSubscriptionResponse
                {
                    Count = 2,
                    CompanyName = "Nintec"
                };
                publicationSubscriptionResponse.PublicationTitles.AddRange(new List<Model.BusinessModel.Publisher.PublicationTitle>
                {
                    new Model.BusinessModel.Publisher.PublicationTitle
                    {
                        Name = "HelloBackoffice",
                        Code = "HelloBackoffice"
                    },
                    new Model.BusinessModel.Publisher.PublicationTitle
                    {
                        Name = "ARBAC",
                        Code = "ARBAC"
                    }
                });
                publicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.AddRange(new List<string>
                {
                    "CSH-TOC-92",
                    "PRD-96058371"
                });
                return publicationSubscriptionResponse;
            }
        }

        #endregion

    }
}

