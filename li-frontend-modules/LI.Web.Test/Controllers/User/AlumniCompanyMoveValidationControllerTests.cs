using LI.Core.Common.Constants;
using LI.Web.Controllers.User;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// Alumni company move validation controller tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlumniCompanyMoveValidationControllerTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private AlumniCompanyMoveValidationController _target;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new AlumniCompanyMoveValidationController
            {
                UserManagementService = MockUserManagementServiceProxy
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
        /// Scenario: Test Index method with null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithNullTest()
        {
            //Act
            var actual = _target.Index(null) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test Index method when response is Success.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenSuccessTest()
        {
            //Arrange
            var request = new AlumniCompanyMoveValidationRequest { Id = "SD2b7ilmSzwhPKeYVEbP3Q==" };
            MockUserManagementServiceProxy.Expect(x => x.ValidateMoveToAlumniCompanyRequest(1)).Return(ResponseStatus.Success).IgnoreArguments();
            CookieManager.AddLIRememberMe(TestUserData.UserId, TestUserData.Email, Guid.NewGuid().ToString());

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.AreEqual(MessageType.Success, ((AlumniCompanyMoveValidationViewModel)actual.Model).PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method when response is LinkExpired.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenLinkExpiredTest()
        {
            //Arrange
            var request = new AlumniCompanyMoveValidationRequest { Id = "SD2b7ilmSzwhPKeYVEbP3Q==" };
            MockUserManagementServiceProxy.Expect(x => x.ValidateMoveToAlumniCompanyRequest(1)).Return(ResponseStatus.LinkExpired).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.AreEqual(MessageType.Error, ((AlumniCompanyMoveValidationViewModel)actual.Model).PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method when response is EmailAlreadyExist.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenEmailAlreadyExistTest()
        {
            //Arrange
            var request = new AlumniCompanyMoveValidationRequest { Id = "SD2b7ilmSzwhPKeYVEbP3Q==" };
            MockUserManagementServiceProxy.Expect(x => x.ValidateMoveToAlumniCompanyRequest(1)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.AreEqual(MessageType.Error, ((AlumniCompanyMoveValidationViewModel)actual.Model).PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method when response is LinkAlreadyUsed.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenLinkAlreadyUsedTest()
        {
            //Arrange
            var request = new AlumniCompanyMoveValidationRequest { Id = "SD2b7ilmSzwhPKeYVEbP3Q==" };
            MockUserManagementServiceProxy.Expect(x => x.ValidateMoveToAlumniCompanyRequest(1)).Return(ResponseStatus.LinkAlreadyUsed).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.AreEqual(MessageType.Error, ((AlumniCompanyMoveValidationViewModel)actual.Model).PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method when response is RequestVerifiedAndScheduled.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenRequestVerifiedAndScheduledTest()
        {
            //Arrange
            var request = new AlumniCompanyMoveValidationRequest { Id = "SD2b7ilmSzwhPKeYVEbP3Q==" };
            MockUserManagementServiceProxy.Expect(x => x.ValidateMoveToAlumniCompanyRequest(1)).Return(ResponseStatus.RequestVerifiedAndScheduled).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.AreEqual(MessageType.Success, ((AlumniCompanyMoveValidationViewModel)actual.Model).PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method when response is NoDataFound.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenNoDataFoundTest()
        {
            //Arrange
            var request = new AlumniCompanyMoveValidationRequest { Id = "SD2b7ilmSzwhPKeYVEbP3Q==" };
            MockUserManagementServiceProxy.Expect(x => x.ValidateMoveToAlumniCompanyRequest(1)).Return(ResponseStatus.NoDataFound).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.AreEqual(MessageType.Error, ((AlumniCompanyMoveValidationViewModel)actual.Model).PublicActionMessage.MessageType);
        }

        #endregion
    }
}