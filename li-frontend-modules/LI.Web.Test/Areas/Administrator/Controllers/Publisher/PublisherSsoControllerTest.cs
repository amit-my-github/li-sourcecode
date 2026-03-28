using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Publisher;
using LI.Web.Areas.Administrator.Controllers.Publisher;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Validators;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Publisher
{
    /// <summary>
    /// Publisher sso controller test class
    /// </summary>
    [TestClass]
    public class PublisherSsoControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoController _target;

        /// <summary>
        /// The mock publisher sso validator
        /// </summary>
        private IPublisherSsoValidator _mockPublisherSsoValidator;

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
            _mockPublisherSsoValidator = MockRepository.GenerateMock<IPublisherSsoValidator>();
            _target = new PublisherSsoController
            {
                PublisherSsoService = MockPublisherSsoServiceProxy,
                PublisherSsoValidator = _mockPublisherSsoValidator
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
        /// Scenario: Test get publisher sso list.
        /// Expectation: Returns publisher sso list as expected response.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoListTest()
        {
            //Arrange
            var response = PublisherSsoResponseData;
            MockPublisherSsoServiceProxy.Expect(x => x.GetPublisherSsoList(0)).Return(response);

            //Act
            var actual = _target.GetPublisherSsoList(0) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var jsonToken = actual.Parse();
            var sso = jsonToken.GetObject<PublisherSsoListResponse>("response");
            Assert.IsNotNull(sso, "publisher sso list should not be null");
            Assert.AreEqual(sso.PublisherSsoList.Count, response.PublisherSsoList.Count);
        }

        /// <summary>
        /// Scenario: Test get publisher sso list when offset is invalid.
        /// Expectation: Returns response status as bad request.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoListForInvalidOffsetIdTest()
        {
            //Arrange
            var response = PublisherSsoResponseData;
            MockPublisherSsoServiceProxy.Expect(x => x.GetPublisherSsoList(0)).Return(response);

            //Act
            var actual = _target.GetPublisherSsoList(-1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test "Create" method to load page.
        /// Expectation: Save entered sso data with selected product.
        /// </summary>
        [TestMethod]
        public void CreateTest()
        {
            //Act
            var actual = _target.Create();

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
        }

        /// <summary>
        /// Scenario: Test "Index" method to load view with publisher sso list page.
        /// Expectation: Returns index page with product.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index();

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
        }

        /// <summary>
        /// Scenario: Test publisher sso id and name fetch from db for delete selected sso.
        /// Expectation: Returns publisher sso id and name.
        /// </summary>
        [TestMethod]
        public void LoadDeletePublisherSsoDetailTest()
        {
            //Arrange
            var publisherSso = GetDataForDelete;

            //Act
            var actual = _target.LoadDeletePublisherSsoDetail(publisherSso);

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
        }

        /// <summary>
        /// Scenario: Test delete publisher sso detail fetch from db by entering invalid sso id.
        /// Expectation: Returns as response status as bad request.
        /// </summary>
        [TestMethod]
        public void DeletePublisherSsoDetailWithSsoIdNotExistsTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.DeletePublisherSso(0)).Return(ResponseStatus.NotFound);

            //Act
            var actual = _target.DeletePublisherSsoDetail(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test delete publisher sso detail fetch from db by entering valid sso id.
        /// Expectation: Returns response status as success.
        /// </summary>
        [TestMethod]
        public void DeletePublisherSsoDetailTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.DeletePublisherSso(1)).Return(ResponseStatus.Success);

            //Act
            var actual = _target.DeletePublisherSsoDetail(1) as JsonResult;

            //Assert
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }


        /// <summary>
        /// Scenario: Test delete publisher sso detail fetch from db by entering invalid sso id.
        /// Expectation: Returns as response status as bad request.
        /// </summary>
        [TestMethod]
        public void DeletePublisherSsoDetailWithInvalidSsoIdTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.DeletePublisherSso(0)).Return(ResponseStatus.NoAccess);

            //Act
            var actual = _target.DeletePublisherSsoDetail(-1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test edit action for valid sso id.
        /// Expectation: Return updated data from database.
        /// </summary>
        [TestMethod]
        public void EditWithValidSsoIdTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.GetPublisherSso(1)).Return(PublisherDetailWithGetProtocol);

            //Act
            var actual = _target.Edit(1);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
        }

        /// <summary>
        /// Scenario: Test edit action for valid sso id.
        /// Expectation: Return error message like publisherSso does not exist.
        /// </summary>
        [TestMethod]
        public void EditWithInvalidSsoIdTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.GetPublisherSso(0)).Return(PublisherDetailWithGetProtocol);

            //Act
            var actual = _target.Edit(0);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(TextResources.AdminPublisherSsoDetailErrorMessage, SavePublisherSsoViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test edit action when data for sso is empty.
        /// Expectation: Return error message like publisherSso does not exist
        /// </summary>
        [TestMethod]
        public void EditDataNotExistsTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.GetPublisherSso(1)).Return(null);

            //Act
            var actual = _target.Edit(1);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(TextResources.AdminPublisherSsoDetailErrorMessage, SavePublisherSsoViewModel.FrontEndActionMessageViewModel.Message);
        }

        ///<summary>
        /// Scenario: Test save action method for save publisher sso detail in db.
        /// Expectation: Returns success status as response.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.Save(PublisherDetailWithGetProtocol)).Return(SavePublisherSsoResponseData).IgnoreArguments();
            _mockPublisherSsoValidator.Expect(x => x.IsValid(SavePublisherSsoViewModel)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.Save(SavePublisherSsoViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<SavePublisherSsoResponse>("response");
            Assert.AreEqual(ssoResponse.Companies.Count, SavePublisherSsoResponseData.Companies.Count);
            Assert.AreEqual(ssoResponse.Status, SavePublisherSsoResponseData.Status);
        }

        /// <summary>
        /// Scenario: Test save action method for save publisher sso detail in db when selected protocol is Soap.
        /// Expectation: Save publisher sso detail in db as per soap protocol data.
        /// </summary>
        [TestMethod]
        public void SaveSsoWithSoapProtocolTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.Save(PublisherDetailWithSoapProtocol)).Return(SavePublisherSsoResponseData).IgnoreArguments();
            _mockPublisherSsoValidator.Expect(x => x.IsValid(SavePublisherSsoViewModel)).Return(true).IgnoreArguments();

            //Act
            var model = SavePublisherSsoViewModel;
            model.Protocol = PublisherSsoRequestProtocol.Soap;
            var actual = _target.Save(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<SavePublisherSsoResponse>("response");
            Assert.AreEqual(ssoResponse.Companies.Count, SavePublisherSsoResponseData.Companies.Count);
            Assert.AreEqual(ssoResponse.Status, SavePublisherSsoResponseData.Status);
        }

        /// <summary>
        /// Scenario: Test save action method for save publisher sso detail in db when selected protocol is Saml.
        /// Expectation: Save publisher sso detail in db as per saml protocol data.
        /// </summary>
        [TestMethod]
        public void SaveSamlProtocolTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.Save(PublisherDetailWithSamlProtocol)).Return(SavePublisherSsoResponseData).IgnoreArguments();
            _mockPublisherSsoValidator.Expect(x => x.IsValid(SavePublisherSsoViewModel)).Return(true).IgnoreArguments();

            //Act
            var model = SavePublisherSsoViewModel;
            model.Protocol = PublisherSsoRequestProtocol.Saml;
            var actual = _target.Save(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<SavePublisherSsoResponse>("response");
            Assert.AreEqual(ssoResponse.Companies.Count, SavePublisherSsoResponseData.Companies.Count);
            Assert.AreEqual(ssoResponse.Status, SavePublisherSsoResponseData.Status);
        }

        /// <summary>
        /// Scenario: Test save action method for save publisher sso detail in db when selected protocol is Saml for witch test saml patameter value is valid.
        /// Expectation: Return bad request as response.
        /// </summary>
        [TestMethod]
        public void SaveSamlProtocolInvalidTest()
        {
            //Arrange
            var ssoSaml = PublisherDetailWithSamlProtocol;
            ssoSaml.SsoSamlDetail[0].ParameterValue = "uname";
            MockPublisherSsoServiceProxy.Expect(x => x.Save(PublisherDetailWithSamlProtocol)).Return(SavePublisherSsoResponseData).IgnoreArguments();

            //Act
            var model = SavePublisherSsoViewModel;
            model.UrlParameters = "";
            model.Protocol = PublisherSsoRequestProtocol.Saml;
            var actual = _target.Save(model) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test save action method for save publisher sso detail in db when selected protocol is JWT BJU.
        /// Expectation: Save publisher sso detail in db as per JWT BJU protocol data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void SaveJwtBjuProtocolTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.Save(PublisherDetailWithJwtBjuProtocol)).Return(SavePublisherSsoResponseDataForJwtBju).IgnoreArguments();
            _mockPublisherSsoValidator.Expect(x => x.IsValid(SavePublisherSsoViewModelForJwtBju)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.Save(SavePublisherSsoViewModelForJwtBju) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var ssoResponse = actual.GetObject<SavePublisherSsoResponse>("response");
            Assert.AreEqual(ssoResponse.Status, SavePublisherSsoResponseDataForJwtBju.Status);
        }

        /// <summary>
        /// Scenario: Test save action method for save publisher sso detail in db when selected protocol is JWT BJU for which test secret value is not valid.
        /// Expectation: Return bad request as response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void SaveJwtBjuProtocolInvalidTest()
        {
            //Arrange
            var model = SavePublisherSsoViewModelForJwtBju;
            model.JwtSecret = string.Empty;
            _mockPublisherSsoValidator.Expect(x => x.IsValid(model)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Save(model) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test save action method when publisher sso detail has no data entered.
        /// Expectation: Return not found status code in response.
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {
            //Arrange
            MockPublisherSsoServiceProxy.Expect(x => x.Save(null)).Return(SavePublisherSsoResponseData);

            //Act
            var actual = _target.Save(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the given saml value is valid for save in db.
        /// Expectation: Returns response as true if saml value is valid.
        /// </summary>
        [TestMethod]
        public void ValidateSamlValueTest()
        {
            //Arrange
            const string samlParameterValue = "{Company}";
            _mockPublisherSsoValidator.Expect(x => x.IsValidSamlParameterValue(samlParameterValue)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.ValidateSamlValue(samlParameterValue) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test the invalid saml parameter value given by user.
        /// Expectation: Returns response as false if saml value is invalid to save in db.
        /// </summary>
        [TestMethod]
        public void ValidateSamlValueWithInvalidValueTest()
        {
            //Arrange
            const string samlParameterValue = "Company}";
            _mockPublisherSsoValidator.Expect(x => x.IsValidSamlParameterValue(samlParameterValue)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.ValidateSamlValue(samlParameterValue) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test the given saml value is valid for save in db or not.
        /// Expectation: Returns response as true when saml value is valid.
        /// </summary>
        [TestMethod]
        public void ValidateSamlValueForPublisherSsoTest()
        {
            //Arrange
            const string samlParameterValue = "{{$dbfield.Company.Name}";
            _mockPublisherSsoValidator.Expect(x => x.IsValidSamlParameterValue(samlParameterValue)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.ValidateSamlValue(samlParameterValue) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.IsNotNull(actual.Data, "isvalid should not be null");
            Assert.AreEqual(true, actual.Data);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the publisher sso response data.
        /// </summary>
        /// <value>
        /// The publisher sso response data.
        /// </value>
        public static PublisherSsoListResponse PublisherSsoResponseData
        {
            get
            {
                var ssoList = new List<PublisherSsoListItem>();
                var urlPrefixlist = new List<string> { "https", "http" };
                var publisherSso = new PublisherSsoListItem
                {
                    Id = 1,
                    Name = "test",
                    Protocol = PublisherSsoRequestProtocol.HttpGet,
                    Status = true,
                    UrlPrefixes = urlPrefixlist,
                };
                ssoList.Add(publisherSso);
                var publisherSso1 = new PublisherSsoListItem
                {
                    Id = 2,
                    Name = "test2",
                    Protocol = PublisherSsoRequestProtocol.HttpPost,
                    Status = true,
                    UrlPrefixes = urlPrefixlist,
                };
                ssoList.Add(publisherSso1);
                var publisherSsolist = new PublisherSsoListResponse
                {
                    TotalResult = 2
                };
                publisherSsolist.PublisherSsoList.AddRange(ssoList);
                return publisherSsolist;
            }
        }

        /// <summary>
        /// Gets or sets the get data for delete.
        /// </summary>
        /// <value>
        /// The get data for delete.
        /// </value>
        public static DeletePublisherSsoDetailViewModel GetDataForDelete
        {
            get
            {
                var ssoData = new DeletePublisherSsoDetailViewModel
                {
                    Id = 1,
                    Name = "test",
                };
                return ssoData;
            }
        }
        
        /// <summary>
        /// Gets the publisher detail with protocol http get.
        /// </summary>
        /// <value>
        /// The publisher detail.
        /// </value>
        private static PublisherSso PublisherDetailWithGetProtocol
        {
            get
            {
                var sso = new PublisherSso
                {
                    Name = "new publisher",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.HttpGet,
                    ExtraUrlParameter = "ex",
                    SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                    SessionRequestId = "PHPSESSID",
                    AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                    UrlPrefixes = PublisherSsoUrlPrefix,
                    UrlParameters = "idp=SP-LI",
                };
                return sso;
            }
        }

        /// <summary>
        /// Gets the publisher detail with saml protocol.
        /// </summary>
        /// <value>
        /// The publisher detail with saml protocol.
        /// </value>
        private static PublisherSso PublisherDetailWithSamlProtocol
        {
            get
            {
                var sso = new PublisherSso
                {
                    Name = "new publisher",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.Saml,
                    ExtraUrlParameter = "ex",
                    SsoSamlDetail = SsoSamlData,
                    SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                    SessionRequestId = "PHPSESSID",
                    AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                    UrlPrefixes = PublisherSsoUrlPrefix,
                    UrlParameters = "idp=SP-LI",
                };
                return sso;
            }
        }

        /// <summary>
        /// Gets the publisher detail with JWT BJU protocol.
        /// </summary>
        /// <value>
        /// The publisher detail with JWT BJU protocol.
        /// </value>
        private static PublisherSso PublisherDetailWithJwtBjuProtocol
        {
            get
            {
                var sso = new PublisherSso
                {
                    Name = "JWT BJU publisher",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.JwtBju,
                    ExtraUrlParameter = "ex=1",
                    SessionRequestId = "jwt",
                    UrlPrefixes = PublisherSsoUrlPrefixForJwtBju,
                    JwtSecret = "Jwt-Secret-Key",
                    JwtIssuer = "GatewayGroup"
                };
                return sso;
            }
        }

        /// <summary>
        /// Gets the publisher detail with SOAP protocol.
        /// </summary>
        /// <value>
        /// The publisher detail with SOAP protocol.
        /// </value>
        private static PublisherSso PublisherDetailWithSoapProtocol
        {
            get
            {
                var sso = new PublisherSso
                {
                    Name = "new publisher",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.Soap,
                    ExtraUrlParameter = "ex",
                    SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                    SessionRequestId = "PHPSESSID",
                    AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                    UrlPrefixes = PublisherSsoUrlPrefix,
                    SoapFunctionName = "LoginUser2",
                    SoapFunctionParameters = "username,password,applicationname",
                    SoapFunctionValue = "418003,,{1},",
                    SoapProxyClassFilePath = "NavigatorProWSIService.txt",
                    SoapProxyClassType = "NavigatorProWSIService",
                    UrlParameters = "idp=SP-LI",
                };
                return sso;
            }
        }

        /// <summary>
        /// Gets the publisher sso url prefix.
        /// </summary>
        /// <value>
        /// The publisher sso url prefix.
        /// </value>
        private static List<PublisherSsoUrlPrefix> PublisherSsoUrlPrefix
        {
            get
            {
                var list = new List<PublisherSsoUrlPrefix>
                {
                    new PublisherSsoUrlPrefix{ Id = 1,UrlPrefix = "aa"},
                    new PublisherSsoUrlPrefix{ Id = 2,UrlPrefix = "bb"},
                };
                return list;
            }
        }

        /// <summary>
        /// Gets the publisher sso URL prefix for JWT BJU.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefix for JWT BJU.
        /// </value>
        private static List<PublisherSsoUrlPrefix> PublisherSsoUrlPrefixForJwtBju
        {
            get
            {
                var list = new List<PublisherSsoUrlPrefix>
                {
                    new PublisherSsoUrlPrefix{ Id = 1,UrlPrefix = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/" }
                };
                return list;
            }
        }

        /// <summary>
        /// Gets the sso saml data.
        /// </summary>
        /// <value>
        /// The sso saml data.
        /// </value>
        private static List<SsoSamlData> SsoSamlData
        {
            get
            {
                var list = new List<SsoSamlData>
                {
                    new SsoSamlData{ Id = 1, ParameterName = "username", ParameterValue = "{LI User}" },
                    new SsoSamlData{ Id = 2, ParameterName = "domain", ParameterValue = "{LegalIntelligence}" }
                };
                return list;
            }
        }

        /// <summary>
        /// Gets the save publisher sso view model.
        /// </summary>
        /// <value>
        /// The save publisher sso view model.
        /// </value>
        private static SavePublisherSsoViewModel SavePublisherSsoViewModel
        {
            get
            {
                var data = new SavePublisherSsoViewModel
                {
                    Id = 1,
                    Name = "Kluwer GA new",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.HttpGet,
                    UseMtom = true,
                    ExtraUrlParameter = "ex",
                    SsoSamlDetail = SsoSamlData,
                    SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                    SessionRequestId = "PHPSESSID",
                    AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                    UrlPrefixes = PublisherSsoUrlPrefix,
                    SoapFunctionName = "LoginUser2",
                    SoapFunctionParameters = "username,password,applicationname",
                    SoapFunctionValue = "418003,,{1},",
                    SoapProxyClassFilePath = "NavigatorProWSIService.txt",
                    SoapProxyClassType = "NavigatorProWSIService",
                    UrlParameters = "idp=SP-LI",
                    FrontEndActionMessageViewModel = FrontEndActionMessageViewModel
                };
                return data;
            }
        }

        /// <summary>
        /// Gets the save publisher sso view model for JWT BJU.
        /// </summary>
        /// <value>
        /// The save publisher sso view model for JWT BJU.
        /// </value>
        private static SavePublisherSsoViewModel SavePublisherSsoViewModelForJwtBju
        {
            get
            {
                var data = new SavePublisherSsoViewModel
                {
                    Id = 1,
                    Name = "JWT BJU publisher",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.JwtBju,
                    ExtraUrlParameter = "ex=1",
                    SessionRequestId = "jwt",
                    UrlPrefixes = PublisherSsoUrlPrefixForJwtBju,
                    JwtSecret = "Jwt-Secret-Key",
                    JwtIssuer = "GatewayGroup"
                };
                return data;
            }
        }

        /// <summary>
        /// Gets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        private static FrontEndActionMessageViewModel FrontEndActionMessageViewModel
        {
            get
            {
                var data = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.AdminPublisherSsoDetailErrorMessage,
                };
                return data;
            }
        }

        /// <summary>
        /// Gets the save publisher sso response.
        /// </summary>
        /// <value>
        /// The save publisher sso response.
        /// </value>
        private static SavePublisherSsoResponse SavePublisherSsoResponseData
        {
            get
            {
                var ssoData = new SavePublisherSsoResponse
                {
                    Companies = new List<string> { "company1", "company2" },
                    Status = ResponseStatus.Success,
                };
                return ssoData;
            }
        }

        /// <summary>
        /// Gets the save publisher sso response data for JWT BJU.
        /// </summary>
        /// <value>
        /// The save publisher sso response data for JWT BJU.
        /// </value>
        private static SavePublisherSsoResponse SavePublisherSsoResponseDataForJwtBju
        {
            get
            {
                var ssoData = new SavePublisherSsoResponse
                {
                    Status = ResponseStatus.Success
                };
                return ssoData;
            }
        }

        #endregion
    }
}
