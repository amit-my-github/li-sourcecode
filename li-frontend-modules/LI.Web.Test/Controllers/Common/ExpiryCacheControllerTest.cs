using LI.Web.Controllers.Common;
using LI.Web.Core.General.WebEnums;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Expiry Cache controller test class
    /// </summary>
    [TestClass]
    public class ExpiryCacheControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ExpiryCacheController _target;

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
            _target = new ExpiryCacheController
                {
                    ExpiryCacheService = MockExpiryCacheServiceProxy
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

        #region Method

        /// <summary>
        /// Scenario: Index action with no token 
        /// Expectation: Result should not be empty and set page type in enter user token mode (to allow user to enter token)
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.EnterUserToken;

            // Act
            var actual = _target.Index(null, null) as ViewResult;


            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
        }

        /// <summary>
        /// Scenario: Index action with token different then user token
        /// Expectation: Result should not be empty and set page type in enter user token mode (to allow user to enter token again)
        /// </summary>
        [TestMethod]
        public void IndexWithDifferentTokenTest()
        {
            //Arrange
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.EnterUserToken;

            // Act
            var actual = _target.Index("wrong", null) as ViewResult;


            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
        }

        /// <summary>
        /// Scenario: Index action with token 
        /// Expectation: Result should not be empty and and page should give list of all expired cache list  
        /// </summary>
        [TestMethod]
        public void IndexWithTokenParameterTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ClearPublisherSsoCache()).IgnoreArguments();
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.ExpiredCacheList;

            // Act
            var actual = _target.Index("test", null) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
        }

        /// <summary>
        /// Scenario: Index action with token and operation parameter
        /// Expectation: expirable item list should not be empty 
        /// </summary>
        [TestMethod]
        public void IndexWithTokenAndOperationParametersTest()
        {
            //Arrange
            _target.ControllerContext.HttpContext.Response.Cache.Expect(x => x.SetExpires(DateTime.Now)).IgnoreArguments();
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.ExpireDifferentCache;
            
            // Act
            var actual = _target.Index("test", "expireobjects") as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
            Assert.IsNotNull(viewModel.CustomCache, "CustomCache should not be empty");
            Assert.AreEqual(14, viewModel.CustomCache.Count, "Invalid CustomCache count");
        }

        /// <summary>
        /// Scenario: Index post action with no token 
        /// Expectation: Result should not be empty and set page type in enter user token mode (to allow user to enter token)
        /// </summary>
        [TestMethod]
        public void IndexPostTokenTest()
        {
            //Arrange
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.EnterUserToken;

            // Act
            var actual = _target.Index(TestData.GetExpiryCacheViewModelData(false, false, null)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
        }

        /// <summary>
        /// Scenario: Index post action with token 
        /// Expectation: Result should not be empty and and page should give list of all expired cache list  
        /// </summary>
        [TestMethod]
        public void IndexPostWithTokenTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ClearPublisherSsoCache()).IgnoreArguments();
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.ExpiredCacheList;

            // Act
            var actual = _target.Index(TestData.GetExpiryCacheViewModelData(false, false, true)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
        }

        /// <summary>
        /// Scenario: Index post action with token different then user token
        /// Expectation: Result should not be empty and set page type in enter user token mode (to allow user to enter token again)
        /// </summary>
        [TestMethod]
        public void IndexPostWithDifferentTokenTest()
        {
            //Arrange
            const ExpiryCachePageType expectedPageType = ExpiryCachePageType.EnterUserToken;

            // Act
            var actual = _target.Index(TestData.GetExpiryCacheViewModelData(false, false, false)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "View Result should not be empty");
            var viewModel = actual.Model as ExpiryCacheViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be empty");
            Assert.AreEqual(expectedPageType, viewModel.PageType);
        }

        /// <summary>
        /// Scenario: Check clear access code config for all company method 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearAccessCodeConfigForAllCompanyTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ClearInternalKnowhowConfigCacheForAllCompany()).IgnoreArguments();
            const bool isAllCompany = true;
            const bool isCustomCacheSelected = true;

            //Act
            var actual = _target.ClearAccessCodeConfig(TestData.GetExpiryCacheViewModelData(isAllCompany, isCustomCacheSelected, null)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear access code config for specific company method 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearAccessCodeConfigForSpecificCompanyTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ClearInternalKnowhowConfigCache(2)).Return(true).IgnoreArguments();
            const bool isAllCompany = false;
            const bool isCustomCacheSelected = true;

            //Act
            var actual = _target.ClearAccessCodeConfig(TestData.GetExpiryCacheViewModelData(isAllCompany, isCustomCacheSelected, null)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear access code filter for all company method 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearAccessCodeFilterForAllCompanyTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireAllAccessCodeFilterCache()).IgnoreArguments();
            const bool isAllCompany = true;
            const bool isCustomCacheSelected = true;

            //Act
            var actual = _target.ClearAccessCodeFilter(TestData.GetExpiryCacheViewModelData(isAllCompany, isCustomCacheSelected, null)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear access code filter for specific company method 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearAccessCodeFilterForSpecificCompanyTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireAccessCodeFilterCache(34)).IgnoreArguments();
            const bool isAllCompany = false;
            const bool isCustomCacheSelected = true;

            //Act
            var actual = _target.ClearAccessCodeFilter(TestData.GetExpiryCacheViewModelData(isAllCompany, isCustomCacheSelected, null)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear custom cache 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearCustomCacheForSelectedItemsTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireLoggingCache()).IgnoreArguments();
            MockExpiryCacheServiceProxy.Expect(x => x.ExpirePublisherSsoSamlCache()).IgnoreArguments();
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireFallbackCache()).IgnoreArguments();
            MockExpiryCacheServiceProxy.Expect(x => x.ExpirePublisherCodeMappingCache()).IgnoreArguments();

            //Act
            var actual = _target.ClearCustomCache(TestData.GetCustomCache(false)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");

        }

        /// <summary>
        /// Scenario: Check clear custom cache for no items selected
        /// Expectation: Result should not be empty, status should be false
        /// </summary>
        [TestMethod]
        public void ClearCustomCacheForNoItemSelectedTest()
        {
            //Act
            var actual = _target.ClearCustomCache(TestData.GetCustomCache(true)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear excluded public source filter for all company method 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearExcludedPublicSourceCacheForAllCompanyTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireAllExcludedPublicSourceAccessFilterCache()).IgnoreArguments();
            const bool isAllCompany = true;
            const bool isCustomCacheSelected = true;

            //Act
            var actual = _target.ClearExcludedPublicSourceAccessFilter(TestData.GetExpiryCacheViewModelData(isAllCompany, isCustomCacheSelected, null)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear excluded public source filter for specific company method 
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearExcludedPublicSourceCacheForSpecificCompanyTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireExcludedPublicSourceAccessFilterCache(34)).IgnoreArguments();
            const bool isAllCompany = false;
            const bool isCustomCacheSelected = true;

            //Act
            var actual = _target.ClearExcludedPublicSourceAccessFilter(TestData.GetExpiryCacheViewModelData(isAllCompany, isCustomCacheSelected, null)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "View result should not be empty");
            Assert.IsNotNull(actual.Data, "Data should not be empty");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Check clear custom cache for expires the usage log publisher and publication cache.
        /// Expectation: Result should not be empty and status should be true 
        /// </summary>
        [TestMethod]
        public void ClearCustomCacheForExpireUsageLogPublisherAndPublicationCacheTest()
        {
            //Arrange
            MockExpiryCacheServiceProxy.Expect(x => x.ExpireUsageLogPublisherAndPublicationCache()).IgnoreArguments();

            //Act
            var actual = _target.ClearCustomCache(TestData.GetCustomCache(false)) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void ClearCustomCacheModelStateInvalidTest()
        {
            //Arrange
            _target.ModelState.AddModelError("CustomCache", @"Should not be null");

            //Act
            var actual = _target.ClearCustomCache(TestData.GetCustomCache(false)) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void ClearExcludedPublicSourceAccessFilterModelStateInvalidTest()
        {
            //Arrange
            _target.ModelState.AddModelError("CompanyId", @"Should not be null");

            //Act
            var actual = _target.ClearExcludedPublicSourceAccessFilter(TestData.GetExpiryCacheViewModelData(false, false, null)) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void IndexStateInvalidTest()
        {
            //Arrange
            _target.ModelState.AddModelError("Token", @"Should not be null");

            //Act
            var actual = _target.Index(TestData.GetExpiryCacheViewModelData(false, false, null)) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void ClearAccessCodeFilterModelStateInvalidTest()
        {
            //Arrange
            _target.ModelState.AddModelError("CompanyId", @"Should not be null");

            //Act
            var actual = _target.ClearAccessCodeFilter(TestData.GetExpiryCacheViewModelData(false, false, null)) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void ClearAccessCodeConfigModelStateInvalidTest()
        {
            //Arrange
            _target.ModelState.AddModelError("CompanyId", @"Should not be null");

            //Act
            var actual = _target.ClearAccessCodeConfig(TestData.GetExpiryCacheViewModelData(false, false, null)) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion
    }

}

