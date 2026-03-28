using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Web.Areas.Administrator.Controllers.Knowhow;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;


namespace LI.Web.Test.Areas.Administrator.Controllers.Knowhow
{
    /// <summary>
    /// Knowhow controller test class
    /// </summary>
    [TestClass]
    public class KnowhowControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private KnowhowController _target;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new KnowhowController
            {
                KnowhowManagementService = MockKnowhowManagementServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy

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
        /// Scenario: Test method for delete knowhow details.
        /// Expectation: Delete knowhow details.
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowTest()
        {
            // Arrange
            const int companyId = 1;
            MockKnowhowManagementServiceProxy.Expect(x => x.DeleteKnowhowByCompanyId(companyId)).Return(ResponseStatus.Success);

            //Act
            var actual = _target.DeleteKnowhow(companyId) as JsonResult;

            //Assert
            if (actual != null)
            {
                Assert.IsNotNull(actual.Data, "Result data should not be null");
                Assert.IsTrue(actual.GetObject<bool>("success"), "Valid result status");
            }
        }

        /// <summary>
        /// Scenario: Test method for delete knowhow details.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowBadRequestTest()
        {
            // Arrange
            const int companyId = 123456;
            MockKnowhowManagementServiceProxy.Expect(x => x.DeleteKnowhowByCompanyId(companyId)).Return(ResponseStatus.Invalid);
            //Act
            var actual = _target.DeleteKnowhow(companyId) as HttpStatusCodeResult;

            //Assert
            if (actual != null)
            {
                Assert.IsNotNull(actual, "Result should not be null");
                Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
            }
        }

        /// <summary>
        /// Scenario: Test method for get knowhow details.
        /// Expectation: Test method should give knowhow customers details.
        /// </summary>
        [TestMethod]
        public void KnowhowDetailsTest()
        {
            // Arrange
            const int companyId = 123456;
            MockKnowhowManagementServiceProxy.Expect(x => x.GetKnowhowDetailsByCompanyId(companyId)).Return(TestData.KnowhowResponse);

            //Act
            var actual = _target.Index(companyId, null) as ViewResult;


            //Assert
            if (actual != null)
            {
                var knowhowViewModel = actual.Model as KnowhowViewModel;
                Assert.IsNotNull(actual, "Result data should not be null");
                if (knowhowViewModel != null)
                {
                    Assert.AreEqual(3, knowhowViewModel.LibraryItems.Count, "Result count should be same");
                    Assert.AreEqual("bh@gwn.com", knowhowViewModel.Email, "Result  should be same");
                }
            }
        }

        /// <summary>
        /// Scenario: Test method for get knowhow details.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void KnowhowDetailsBadRequestTest()
        {
            // Arrange
            const int companyId = 123456;
            var knowhowResponse = TestData.KnowhowResponse;
            knowhowResponse.Status = ResponseStatus.Invalid;
            MockKnowhowManagementServiceProxy.Expect(x => x.GetKnowhowDetailsByCompanyId(companyId)).Return(knowhowResponse);

            //Act
            var actual = _target.Index(companyId, null) as HttpStatusCodeResult;

            //Assert
            if (actual != null)
            {
                Assert.IsNotNull(actual, "Result should not be null");
                Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
            }
        }

        /// <summary>
        /// Scenario: Test method for save knowhow details.
        /// Expectation: Test method should return sucess status.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowDetailsTest()
        {
            // Arrange
            const int companyId = 1;
            var knowhowViewModel = new KnowhowViewModel { CompanyId = 1, Name = "user-1", Email = "p@g.com", Telephone = "123456", TechnicalPersonEmail = "p@g.com1", TechnicalPersonTelephone = "123456", TechnicalPersonName = "User-2", SyncProgramDownloadPath = "synsProgramdownloadpath", IntegrationItems = CustomerIntegrationDetails, RegistrationCodeId = 1 };
            var knowhowRequest = new KnowhowRequest();
            MockKnowhowManagementServiceProxy.Expect(x => x.Save(knowhowRequest)).Return(ResponseStatus.Success).IgnoreArguments();
            MockKnowhowManagementServiceProxy.Expect(x => x.GetKnowhowDetailsByCompanyId(companyId)).Return(TestData.KnowhowResponse);

            //Act
            var actual = _target.SaveKnowhow(knowhowViewModel) as JsonResult;

            //Assert
            if (actual != null)
            {
                Assert.IsNotNull(actual, "Result data should not be null");
                Assert.IsTrue(actual.GetObject<bool>("success"), "Valid result status");
            }
        }

        /// <summary>
        /// Scenario: Test method for save knowhow details.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowDetailsBadRequestTest()
        {
            // Arrange
            const int companyId = 123456;
            var knowhowViewModel = new KnowhowViewModel { CompanyId = 1, Name = "user-1", Email = "p@g.com", Telephone = "123456", TechnicalPersonEmail = "p@g.com1", TechnicalPersonTelephone = "123456", TechnicalPersonName = "User-2", SyncProgramDownloadPath = "synsProgramdownloadpath", IntegrationItems = CustomerIntegrationDetails, RegistrationCodeId = 1 };
            var knowhowRequest = new KnowhowRequest();
            MockKnowhowManagementServiceProxy.Expect(x => x.Save(knowhowRequest)).Return(ResponseStatus.Invalid).IgnoreArguments();
            MockKnowhowManagementServiceProxy.Expect(x => x.GetKnowhowDetailsByCompanyId(companyId)).Return(TestData.KnowhowResponse);

            //Act
            var actual = _target.SaveKnowhow(knowhowViewModel) as HttpStatusCodeResult;

            //Assert
            if (actual != null)
            {
                Assert.IsNotNull(actual, "Result data should not be null");
                Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
            }
        }

        /// <summary>
        /// Scenario: Test "Index" method for display company name 
        /// Expectation:Should Display company name
        /// </summary>
        [TestMethod]
        public void IndexForCompanyNameTest()
        {
            //Arrange
            const int companyId = 123456;
            const string companyName = "test";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return(companyName).IgnoreArguments();
            MockKnowhowManagementServiceProxy.Expect(x => x.GetKnowhowDetailsByCompanyId(companyId)).Return(TestData.KnowhowResponse);

            //Act
            var actual = _target.Index(companyId, null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.IsNotNull(actual.Model);
            var model = actual.Model as KnowhowViewModel;
            Assert.AreEqual(companyName, model.CompanyName);

        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the customer integration details.
        /// </summary>
        /// <value>
        /// The customer integration details.
        /// </value>
        private static List<KnowhowCustomerIntegrationDataViewModel> CustomerIntegrationDetails
        {
            get
            {
                var lists = new List<KnowhowCustomerIntegrationDataViewModel>
                    {
                        new KnowhowCustomerIntegrationDataViewModel {Id =1 ,KnowhowCustomerId =1,AccountName = "Bibis Account" ,AccountPassword = "xyz",RemotePath ="BibisRemotePathUrl",CustomerBaseUrl ="BibisCustomerBaseUrlPath" ,AccessCode ="123xyz",Priority = 1,Threshold = 1,IsActive = true},
                        new KnowhowCustomerIntegrationDataViewModel {Id =1 ,KnowhowCustomerId =1,AccountName = "FileScanner Account" ,AccountPassword = "mkix",RemotePath ="FileScannerRemotePathUrl",CustomerBaseUrl ="FileScannerCustomerBaseUrlPath" ,AccessCode ="123xyz",Priority = 1,Threshold = 1,IsActive = true},
                    };
                return lists;
            }
        }

        #endregion        
    }
}
