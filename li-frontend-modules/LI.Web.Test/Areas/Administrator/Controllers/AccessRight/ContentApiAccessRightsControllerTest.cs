using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using LI.Web.Areas.Administrator.Controllers.AccessRight;
using LI.Web.Areas.Administrator.ViewModel.ContentApiAccess;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.AccessRight
{

    /// <summary>
    /// Content Api Access Rights Controller Test Class.
    /// </summary>
    [TestClass]
    public class ContentApiAccessRightsControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ContentApiAccessRightsController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ContentApiAccessRightsController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                ContentApiAccessRightsService = MockContentApiAccessRightsServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test Index action for specific company.
        /// Expectation: Retrieving content api publisher and ip-address access details.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const int companyId = 615;
            CommonFunction.CompanyManagementService = MockCompanyManagementServiceProxy;
            MockContentApiAccessRightsServiceProxy.Expect(x => x.GetIpAddress(companyId)).IgnoreArguments().Return(new List<string>
            {
                "192.168.10.1","192.168.10.2"
            });
            MockContentApiAccessRightsServiceProxy.Expect(x => x.GetPublishers(companyId)).IgnoreArguments().Return(new List<ContentApiPublisherAccess>
            {
                new ContentApiPublisherAccess {HasAccess = true, Publisher = "Publisher-1"},
                new ContentApiPublisherAccess {HasAccess = true, Publisher = "Publisher-2"},
                new ContentApiPublisherAccess {HasAccess = false, Publisher = "Publisher-3"}
            });
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).IgnoreArguments().Return("Test-Company");
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockCompanyManagementServiceProxy.Expect(x => x.IsContentApiAccessEnable(companyId)).IgnoreArguments().Return(true);

            //Act
            var actual = _target.Index(companyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as ContentApiAccessRightsViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.Publishers.Count, "Publisher count is not same");
            Assert.AreEqual(2, model.WhitelistIpAddress.Count, "Publisher count is not same");
            var publishers = (List<ContentApiPublisherAccess>)model.Publishers;
            Assert.AreEqual("Publisher-1", publishers[0].Publisher, "Publisher name is not equal");
            Assert.AreEqual("Publisher-2", publishers[1].Publisher, "Publisher name is not equal");
            Assert.AreEqual("Publisher-3", publishers[2].Publisher, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[0].HasAccess, "Publisher Access is not same");
            Assert.AreEqual(true, publishers[1].HasAccess, "Publisher Access is not same");
            Assert.AreEqual(false, publishers[2].HasAccess, "Publisher Access is not same");
            var ipAddressAccesses = (List<string>)model.WhitelistIpAddress;
            Assert.AreEqual("192.168.10.1", ipAddressAccesses[0], "Ip-address is not equal");
            Assert.AreEqual("192.168.10.2", ipAddressAccesses[1], "Ip-address is not equal");

        }

        /// <summary>
        /// Scenario: The test method is verifying access of ip address.
        /// Expectation: Retrieving content api ip-address access details.
        /// </summary>
        [TestMethod]
        public void GetIpAddressAccessTest()
        {
            //Arrange
            const int companyId = 615;
            
            MockContentApiAccessRightsServiceProxy.Expect(x => x.GetIpAddress(companyId)).IgnoreArguments().Return(new List<string>
            {
                "192.168.10.1","192.168.10.2"
            });
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetIpAddress(companyId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ContentApiAccessRightsViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.WhitelistIpAddress.Count, "Publisher count is not same");
            var ipAddressAccesses = (List<string>)model.WhitelistIpAddress;
            Assert.AreEqual("192.168.10.1", ipAddressAccesses[0], "Ip-address is not equal");
            Assert.AreEqual("192.168.10.2", ipAddressAccesses[1], "Ip-address is not equal");
        }

        /// <summary>
        /// Scenario: The test method is verifying access of publishers.
        /// Expectation: Retrieving content api publishers access details.
        /// </summary>
        [TestMethod]
        public void GetPublisherAccessTest()
        {
            //Arrange
            const int companyId = 615;
            MockContentApiAccessRightsServiceProxy.Expect(x => x.GetPublishers(companyId)).IgnoreArguments().Return(new List<ContentApiPublisherAccess>
            {
                new ContentApiPublisherAccess {HasAccess = true, Publisher = "Publisher-1"},
                new ContentApiPublisherAccess {HasAccess = true, Publisher = "Publisher-2"},
                new ContentApiPublisherAccess {HasAccess = false, Publisher = "Publisher-3"}
            });
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetPublishers(companyId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ContentApiAccessRightsViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.Publishers.Count, "Publisher count is not same");
            var publishers = (List<ContentApiPublisherAccess>)model.Publishers;
            Assert.AreEqual("Publisher-1", publishers[0].Publisher, "Publisher name is not equal");
            Assert.AreEqual("Publisher-2", publishers[1].Publisher, "Publisher name is not equal");
            Assert.AreEqual("Publisher-3", publishers[2].Publisher, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[0].HasAccess, "Publisher Access is not same");
            Assert.AreEqual(true, publishers[1].HasAccess, "Publisher Access is not same");
            Assert.AreEqual(false, publishers[2].HasAccess, "Publisher Access is not same");
        }

        /// <summary>
        /// Scenario: Test method is verifying duplicate ip address.
        /// Expectation: Retrieving content api publisher and ip-address access details.
        /// </summary>
        [TestMethod]
        public void DuplicateApiIpAccessCheckTest()
        {
            //Arrange
            const int companyId = 615;
            const string ipAddress = "192.168.10.59";
            MockContentApiAccessRightsServiceProxy.Expect(x => x.DuplicateApiIpAccessCheck(new ContentApiIpAddress { CompanyId = companyId, IpAddress = ipAddress })).IgnoreArguments().Return(true);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.DuplicateApiIpAccessCheck(companyId, ipAddress) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.GetObject<bool>("response");
            Assert.AreEqual(true, response);

        }

        /// <summary>
        /// Scenario: Test method is verifying duplicate ip address method call.
        /// Expectation: Expected response should be bad request.
        ///</summary>
        [TestMethod]
        public void DuplicateApiIpAccessBadRequestCheckTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            const int companyId = 615;

            //Act
            var actual = _target.DuplicateApiIpAccessCheck(companyId, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying, saving functionality of ip-address access.
        /// Expectation: Expected response should be bad request.
        /// </summary>
        [TestMethod]
        public void SaveIpAddressAccessBadRequestTest()
        {
            //Arrange
            const int companyId = 615;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.SaveIpAddressAccess(companyId, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying, saving functionality of publisher access.
        /// Expectation: Expected response should be bad request.
        /// </summary>
        [TestMethod]
        public void SavePublisherAccessBadRequestTest()
        {
            //Arrange
            const int companyId = 615;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.SavePublisherAccess(companyId, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }
        
        /// <summary>
        /// Scenario: Test method is verifying, saving functionality of ip-address access.
        /// Expectation: Expected response should be successful in response.
        /// </summary>
        [TestMethod]
        public void SaveIpAddressAccessTest()
        {
            //Arrange
            const int companyId = 615;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new SaveContentApiIpAddressAccessRequestViewModel
            {
                IpAddress = new List<string> { "192.168.10.1", "192.168.10.0" }

            };
            MockContentApiAccessRightsServiceProxy.Expect(x => x.SaveIpAddressAccess(new SaveContentApiIpAddressAccessRequest())).IgnoreArguments().Return(AccessRightResponseStatus.Success);

            //Act
            var actual = _target.SaveIpAddressAccess(companyId, request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveContentApiAccessRightsResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.IsNotNull(model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying, saving functionality of publisher access.
        /// Expectation: Expected response should be successful in response.
        /// </summary>
        [TestMethod]
        public void SavePublisherAccessTest()
        {
            //Arrange
            const int companyId = 615;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new SaveContentApiPublisherAccessRequestViewModel
            {
                Publishers = new List<string> { "Publisher-1", "Publisher-2" }
            };
            MockContentApiAccessRightsServiceProxy.Expect(x => x.SavePublisherAccess(new SaveContentApiPublisherAccessRequest())).IgnoreArguments().Return(AccessRightResponseStatus.Success);

            //Act
            var actual = _target.SavePublisherAccess(companyId, request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveContentApiAccessRightsResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.IsNotNull(model.FrontEndActionMessageViewModel.Message);
        }

        #endregion
    }
}
