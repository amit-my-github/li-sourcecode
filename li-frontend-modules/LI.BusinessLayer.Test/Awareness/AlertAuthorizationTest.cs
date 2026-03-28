using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Repository.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert authorization test class
    /// </summary>
    [TestClass]
    public class AlertAuthorizationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertAuthorization _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;
        
        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.Setup(x => x.GetAccessibleAlerts(It.IsAny<int>(), new List<int> { 123 }, It.IsAny<AlertAuthorizationMode>())).Returns(GenerateTestData());

            _target = new AlertAuthorization("LI", _mockAlertRepository.Object)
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
        /// Scenario: Test Authorize Alert access with unauthorized user
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeAlertAccessWithUnauthorizedUserTest()
        {
            //Act
            var actual = _target.AuthorizeAlertAccess(444, new List<int> { 456 }, AlertAuthorizationMode.Access);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test Authorize Alert access with authorized user
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void AuthorizeAlertAccessWithAuthorizedUserTest()
        {
            //Act
            var actual = _target.AuthorizeAlertAccess(444, new List<int> { 123 }, AlertAuthorizationMode.Access);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test Authorize Alert access with authorized user and is company accessible.
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void AuthorizeAlertAccessWithIsCompanyAccessibleTest()
        {
            //Arrange
            const int userId = 444;
            var awarenessItems = new List<int> { 123 };

            //Act
            var actual = _target.AuthorizeAlertAccess(userId, awarenessItems, AlertAuthorizationMode.Access);

            //Assert 
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Generates the test data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GenerateTestData()
        {
            var alertAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("AlertId", typeof(int));

            var dr = dt.NewRow();
            dr["AlertId"] = 123;
            dt.Rows.Add(dr);

            alertAccessData.Tables.Add(dt);
            return alertAccessData;
        }

        #endregion
    }
}
