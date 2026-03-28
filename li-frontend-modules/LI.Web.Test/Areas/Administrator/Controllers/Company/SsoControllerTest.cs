using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Sso controller test class
    /// </summary>
    [TestClass]
    public class SsoControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SsoController _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run..
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _target = new SsoController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                CompanySsoService = MockCustomerSsoServiceProxy,
            };
            InitializeController(_target);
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
        /// Scenario: test get customer sso details.
        /// Expectation: returns customer sso details as expected response.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var customerSsoViewModel = CustomerSsoDetailViewModel;
            const string comapnyName = "Kluwer";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(1)).Return(comapnyName);
            MockCustomerSsoServiceProxy.Expect(x => x.GetCompanySso(1)).Return(CustomerSso);

            //Act
            var actual = _target.Index(1);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.IsNotNull(customerSsoViewModel, "Result data should not be null");
            Assert.IsNotNull(customerSsoViewModel.CompanyName);
        }

        /// <summary>
        /// Scenario: test save action method when valid customer sso detail has been entered.
        /// Expectation: return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveWithValidDataTest()
        {
            //Arrange
            const string response = ResponseStatus.Success;
            MockCustomerSsoServiceProxy.Expect(x => x.Save(CustomerSso)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(SaveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
           var ssoResponse = actual.GetObject<string>("response");
           Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoSuccessfullySavedMessage);
        }

        /// <summary>
        /// Scenario: test save action method when customer sso detail has no data entered.
        /// Expectation: return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {
            //Arrange
            MockCustomerSsoServiceProxy.Expect(x => x.Save(null));

            //Act
            var actual = _target.Save(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: test save action method when email suffix alredy exists.
        /// Expectation: return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveWhenEmailSuffixAlreadyExistsTest()
        {
            //Arrange
            const string response = ResponseStatus.EmailSuffixAlreadyExists;
            MockCustomerSsoServiceProxy.Expect(x => x.Save(CustomerSso)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(SaveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<string>("response");
            Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoEmailSuffixAlreadyUsedMessage);
        }

        /// <summary>
        /// Scenario: test save action method when ip address alredy exists.
        /// Expectation: return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveWhenIpAddressAlreadyExistsTest()
        {
            //Arrange
            const string response = ResponseStatus.IpAlreadyExists;
            MockCustomerSsoServiceProxy.Expect(x => x.Save(CustomerSso)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(SaveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<string>("response");
            Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoIpAddressAlreadyUsedMessage);
        }

        /// <summary>
        /// Scenario: test save action method when company code alredy exists.
        /// Expectation: return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveWhenCompanyCodeAlreadyExistsTest()
        {
            //Arrange
            const string response = ResponseStatus.CompanyCodeAlreadyExists;
            MockCustomerSsoServiceProxy.Expect(x => x.Save(CustomerSso)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(SaveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<string>("response");
            Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoCompanyCodeAlreadyUsedMessage);
        }

        /// <summary>
        /// Scenario: test save action method when URL code already exists.
        /// Expectation: return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveWhenUrlCodeAlreadyExistsTest()
        {
            //Arrange
            const string response = ResponseStatus.UrlCodeAlreadyExists;
            MockCustomerSsoServiceProxy.Expect(x => x.Save(CustomerSso)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(SaveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<string>("response");
            Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoUrlCodeAlreadyUsedMessage);
        }

        /// <summary>
        /// Scenario: test save action method when email suffix alredy exists.
        /// Expectation: return true as response.
        /// </summary>
        [TestMethod]
        public void IsEmailSuffixExistsTest()
        {
            //Arrange
            MockCustomerSsoServiceProxy.Expect(x => x.IsEmailSuffixExists(CustomerEmailSuffix)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsEmailSuffixExists(CustomerEmailSuffix) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<bool>("response");
            Assert.IsTrue(ssoResponse);
        }

        /// <summary>
        /// Scenario: test save action method when email suffix alredy exists with null values.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void IsEmailSuffixExistsWithNullTest()
        {
            //Arrange
            MockCustomerSsoServiceProxy.Expect(x => x.IsEmailSuffixExists(null)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsEmailSuffixExists(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: test save action method when ip address alredy exists.
        /// Expectation: return true as response.
        /// </summary>
        [TestMethod]
        public void IsIpAddressExistsTest()
        {
            //Arrange
            MockCustomerSsoServiceProxy.Expect(x => x.IsIpAddressExists(CustomerIp)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsIpAddressExists(CustomerIp) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<bool>("response");
            Assert.IsTrue(ssoResponse);
        }

        /// <summary>
        /// Scenario: test save action method when ip address alredy exists with null value.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void IsIpAddressExistsWithNullValueTest()
        {
            //Arrange
            MockCustomerSsoServiceProxy.Expect(x => x.IsIpAddressExists(null)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsIpAddressExists(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }
        /// <summary>
        /// Scenario: test save action method when invalid ip address entered.
        /// Expectation: return invalid ip address message in response.
        /// </summary>
        [TestMethod]
        public void SaveInvalidIpAddressTest()
        {
            //Arrange
            var saveCustomerSsoViewModel = SaveCustomerSsoViewModel;
            saveCustomerSsoViewModel.CompanyIps[0].IpAddress = "1111.14.5.66";
            saveCustomerSsoViewModel.CompanyIps[1].IpAddress = "111.14.5.66";

            //Act
            var actual = _target.Save(saveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<string>("response");
            Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoInvalidIpAddressMessage);
        }

        /// <summary>
        /// Scenario: test save action method when invalid email suffix entered.
        /// Expectation: return invalid email suffix message in response.
        /// </summary>
        [TestMethod]
        public void SaveInvalidEmailSuffixTest()
        {
            //Arrange
            var saveCustomerSsoViewModel = SaveCustomerSsoViewModel;
            saveCustomerSsoViewModel.CompanyEmailSuffixes[0].EmailSuffix = "123demo";

            //Act
            var actual = _target.Save(saveCustomerSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<string>("response");
            Assert.AreEqual(ssoResponse, TextResources.AdminCompanySsoInvalidEmailSuffixMessage);
        }

        /// <summary>
        /// Scenario: Test method to test generate sso company code method.
        /// Expectation: Expected result should have unique generated code.
        /// </summary>
        [TestMethod]
        public void GenerateSsoCompanyCodeWhenSameCodeExistsTest()
        {

            //Assert 
            MockCustomerSsoServiceProxy.Stub(x => x.IsCompanyCodeExists(null)).Repeat.Times(2).Return(true).Return(false).IgnoreArguments();

            //Act
            var actual = _target.GenerateSsoCompanyCode();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test generate sso company code method.
        /// Expectation: Expected result should have unique generated code.
        /// </summary>
        [TestMethod]
        public void GenerateSsoCompanyCodeFalseTest()
        {
            //Assert 
            MockCustomerSsoServiceProxy.Expect(x => x.IsCompanyCodeExists(null)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.GenerateSsoCompanyCode();

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the save customer sso view model.
        /// </summary>
        /// <value>
        /// The save customer sso view model.
        /// </value>
        public static SaveCompanySsoViewModel SaveCustomerSsoViewModel
        {
            get
            {
                return new SaveCompanySsoViewModel
                {
                    Code = "LI",
                    CompanyId = 1,
                    CompanyEmailSuffixes = CustomerEmailSuffixes,
                    AllowAutoAccountCreation = true,
                    CheckUserLimit = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = false,
                    SsoStatus = false,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = null,
                    CompanyIps = CustomerIpAddress,
                    FullSsoUrl = null,
                };
            }
        }

        /// <summary>
        /// Gets the customer sso detail view model.
        /// </summary>
        /// <value>
        /// The customer sso detail view model.
        /// </value>
        public static CompanySsoDetailViewModel CustomerSsoDetailViewModel
        {
            get
            {
                return new CompanySsoDetailViewModel
                {
                    Code = "LI",
                    CompanyName = "Kluwer",
                    CompanyId = 1,
                    CompanyEmailSuffixes = CustomerEmailSuffixes,
                    AllowAutoAccountCreation = true,
                    CheckUserLimit = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = false,
                    SsoStatus = false,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = null,
                    CompanyIps = CustomerIpAddress,
                    FullSsoUrl = null,
                };
            }
        }

        /// <summary>
        /// Gets or sets the customer sso.
        /// </summary>
        /// <value>
        /// The customer sso.
        /// </value>
        public static CompanySso CustomerSso
        {
            get
            {
                return new CompanySso
                {
                    Code = "LI",
                    CompanyId = 1,
                    CompanyEmailSuffixes = CustomerEmailSuffixes,
                    AllowAutoAccountCreation = true,
                    CheckUserLimit = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = false,
                    SsoStatus = false,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = null,
                    CompanyIps = CustomerIpAddress,
                    FullSsoUrl = null,
                    CustomerSsoConfiguration =  new CustomerSsoConfiguration()
                    {
                        Id = 0,
                        CompanyId = 1,
                        FunctionalPersonName = "Test contact",
                        FunctionalPersonEmail = "test@test.comx",
                        FunctionalPersonTelephone = "123456789",
                        TechnicalPersonName = "Test tech",
                        TechnicalPersonEmail = "test@tech.comx",
                        TechnicalPersonTelephone = "1234568",
                        SetupId = 1,
                        Remarks = "test remarks",
                        CustomerSsoSetups = CustomerSsoSetups
                    }
                };
            }
        }


        /// <summary>
        /// Gets or sets the customer sso Setup data.
        /// </summary>
        /// <value>
        /// The customer sso setup data.
        /// </value>
        public static IDictionary<long, string> CustomerSsoSetups {
            get
            {
                return  new Dictionary<long, string>()
                {
                     { (long)1.0, "test"}, 
                     { (long)2.0, "test2"}, 
                };
            }
        }

        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static List<CompanyIp> CustomerIpAddress
        {
            get
            {
                return new List<CompanyIp>
                {
                    new CompanyIp {Id = 1 ,IpAddress = "1.8.4.4",CompanyId = 1},
                    new CompanyIp {Id = 2 ,IpAddress = "7.99.4.5",CompanyId = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer email suffixes.
        /// </summary>
        /// <value>
        /// The customer email suffixes.
        /// </value>
        public static List<CompanyEmailSuffix> CustomerEmailSuffixes
        {
            get
            {
                return new List<CompanyEmailSuffix>
                {
                    new CompanyEmailSuffix {Id = 1 ,EmailSuffix = "www.li.com",CompanyId = 1},
                    new CompanyEmailSuffix {Id = 2 ,EmailSuffix = "www.test.com",CompanyId = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static CompanyIp CustomerIp
        {
            get { return new CompanyIp { Id = 1, IpAddress = "1.8.4.4", CompanyId = 1 }; }
        }

        /// <summary>
        /// Gets the customer email suffix.
        /// </summary>
        /// <value>
        /// The customer email suffix.
        /// </value>
        public static CompanyEmailSuffix CustomerEmailSuffix
        {
            get { return new CompanyEmailSuffix { Id = 1, EmailSuffix = "www.li.com", CompanyId = 1 }; }
        }
        #endregion
    }
}
