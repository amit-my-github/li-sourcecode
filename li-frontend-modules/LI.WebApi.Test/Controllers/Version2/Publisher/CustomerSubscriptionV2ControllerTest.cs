using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.WebApi.Controllers.Version2.Publisher;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.Publisher;
using LI.WebApi.Models.Version2.Publisher;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version2.Publisher
{
    /// <summary>
    /// Customer subscription v2 controller test class
    /// </summary>
    [TestClass]
    public class CustomerSubscriptionV2ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CustomerSubscriptionV2Controller _target;

        /// <summary>
        /// The mock customer subscription service
        /// </summary>
        private Mock<ICustomerSubscriptionService> _mockCustomerSubscriptionService;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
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
            _mockCustomerSubscriptionService = new Mock<ICustomerSubscriptionService>();
            _target = new CustomerSubscriptionV2Controller
            {
                CustomerSubscriptionService = _mockCustomerSubscriptionService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<CustomerSubscriptionV2Controller>(_target, "publisher", new Uri("https://localhost/LIWebApi/publisher/subscription/customers"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.TaxIntelligence);
            apiControllerMockup.Set();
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
        /// Scenario: Test method to get customer subscriptio detail.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetTest()
        {
            //Arrange
            var expectedCustomerSubscriptionResponse = new Model.BusinessModel.Publisher.CustomerSubscriptionResponse
            {
                Count = 2
            };
            expectedCustomerSubscriptionResponse.Customers.AddRange(new List<Model.BusinessModel.Publisher.Customer>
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
            _mockCustomerSubscriptionService.Setup(x => x.IsAuthorized()).Returns(string.Empty);
            _mockCustomerSubscriptionService.Setup(x => x.GetCustomers()).Returns(CustomerSubscriptionResponseData);

            //Act
            var actual = _target.Get();
            var contentResult = actual as OkNegotiatedContentResult<CustomerSubscriptionResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Count, contentResult.Content.Count);
            Assert.IsNotNull(contentResult.Content.Customers);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(0).Id, contentResult.Content.Customers.ElementAt(0).Id);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(0).Name, contentResult.Content.Customers.ElementAt(0).Name);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(1).Id, contentResult.Content.Customers.ElementAt(1).Id);
            Assert.AreEqual(expectedCustomerSubscriptionResponse.Customers.ElementAt(1).Name, contentResult.Content.Customers.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test method to get customers data.
        /// Expectation: Result should not be null and match with expected value.
        /// </summary>
        [TestMethod]
        public void GetWithUnauthorizedIpAddressTest()
        {
            //Arrange
            _mockCustomerSubscriptionService.Setup(x => x.IsAuthorized()).Returns("Requested operation can not be performed due to unauthorized IP address");

            //Act
            var actual = _target.Get();
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
            _mockCustomerSubscriptionService.Verify(x => x.GetCustomers(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get customers data.
        /// Expectation: Result should not be null and match with expected value.
        /// </summary>
        [TestMethod]
        public void GetWithNoAccessOnPublicationSubscriptionInformationTest()
        {
            //Arrange
            _mockCustomerSubscriptionService.Setup(x => x.IsAuthorized()).Returns("Access Denied for publisher subscription");

            //Act
            var actual = _target.Get();
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
            _mockCustomerSubscriptionService.Verify(x => x.GetCustomers(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get publication titles data.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetByCompanyIdTest()
        {
            //Arrange
            var expectedPublicationSubscriptionResponse = new Model.BusinessModel.Publisher.PublicationSubscriptionResponse
            {
                Count = 2,
                CompanyName = "Nintec"
            };
            expectedPublicationSubscriptionResponse.PublicationTitles.AddRange(new List<Model.BusinessModel.Publisher.PublicationTitle>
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
            expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.AddRange(new List<string>
                {
                    "CSH-TOC-92",
                    "PRD-96058371"
                });
            _mockCustomerSubscriptionService.Setup(x => x.IsAuthorized()).Returns(string.Empty);
            _mockCustomerSubscriptionService.Setup(x => x.GetPublicationTitlesByCompanyId(It.IsAny<int>())).Returns(PublicationSubscriptionResponseData);

            //Act
            var actual = _target.Get(2);
            var contentResult = actual as OkNegotiatedContentResult<PublicationSubscriptionResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.Count, contentResult.Content.Count);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.CompanyName, contentResult.Content.CompanyName);
            Assert.IsNotNull(contentResult.Content.PublicationTitles);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).Name, contentResult.Content.PublicationTitles.ElementAt(0).Name);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).Code, contentResult.Content.PublicationTitles.ElementAt(0).Code);
            Assert.IsNotNull(contentResult.Content.PublicationTitles.ElementAt(0).PublisherCodes);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(0), contentResult.Content.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(0));
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(1), contentResult.Content.PublicationTitles.ElementAt(0).PublisherCodes.ElementAt(1));
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(1).Name, contentResult.Content.PublicationTitles.ElementAt(1).Name);
            Assert.AreEqual(expectedPublicationSubscriptionResponse.PublicationTitles.ElementAt(1).Code, contentResult.Content.PublicationTitles.ElementAt(1).Code);
        }

        /// <summary>
        /// Scenario: Test method to get publication titles data.
        /// Expectation: Result should not be null and match with expected value.
        /// </summary>
        [TestMethod]
        public void GetByCompanyIdWithUnauthorizedIpAddressTest()
        {
            //Arrange
            _mockCustomerSubscriptionService.Setup(x => x.IsAuthorized()).Returns("Requested operation can not be performed due to unauthorized IP address");

            //Act
            var actual = _target.Get(2);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
            _mockCustomerSubscriptionService.Verify(x => x.GetPublicationTitlesByCompanyId(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get publication titles data.
        /// Expectation: Result should not be null and match with expected value.
        /// </summary>
        [TestMethod]
        public void GetByCompanyIdWithNoAccessOnPublicationSubscriptionInformationTest()
        {
            //Arrange
            _mockCustomerSubscriptionService.Setup(x => x.IsAuthorized()).Returns("Access Denied for publisher subscription");

            //Act
            var actual = _target.Get(2);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
            _mockCustomerSubscriptionService.Verify(x => x.GetPublicationTitlesByCompanyId(It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the customer subscription response data.
        /// </summary>
        /// <value>
        /// The customer subscription response data.
        /// </value>
        private static CustomerSubscriptionResponse CustomerSubscriptionResponseData
        {
            get
            {
                var customerSubscriptionResponse = new CustomerSubscriptionResponse
                {
                    Count = 2
                };
                customerSubscriptionResponse.Customers.AddRange(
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
                return customerSubscriptionResponse;
            }
        }

        /// <summary>
        /// Gets the publication subscription response data.
        /// </summary>
        /// <value>
        /// The publication subscription response data.
        /// </value>
        public static PublicationSubscriptionResponse PublicationSubscriptionResponseData
        {
            get
            {
                var publicationSubscriptionResponse = new PublicationSubscriptionResponse
                {
                    Count = 2,
                    CompanyName = "Nintec"
                };
                publicationSubscriptionResponse.PublicationTitles.AddRange(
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
