using LI.Model.BusinessModel.Company;
using LI.Web.Controllers.Common;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Globalization;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Logo controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LogoControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private LogoController _target;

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
            _target = new LogoController
            {
                CompanySettingManagementService = MockCompanySettingServiceProxy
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
        /// Scenario: Test GetCompanyLogo action to get logo details.
        /// Expectation: Excpected result should be Image File.
        /// </summary>
        [TestMethod]
        public void GetCompanyLogoTest()
        {
            //Arrange
            var expectedResult = LogoData;
            SessionManager.CompanyId = 1;
            MockCompanySettingServiceProxy.Expect(x => x.GetLogoByCompanyId(2)).Return(expectedResult).IgnoreArguments();

            //Act
            var actual = _target.GetCompanyLogo(1) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetCompanyLogo action to get logo details.
        /// Expectation: Excpected result should be Image File.
        /// </summary>
        [TestMethod]
        public void GetCompanyLogoBadRequestTest()
        {
            //Arrange
            var expectedResult = LogoEmptyData;
            SessionManager.CompanyId = 1;
            MockCompanySettingServiceProxy.Expect(x => x.GetLogoByCompanyId(2)).Return(expectedResult).IgnoreArguments();

            //Act
            var actual = _target.GetCompanyLogo(2) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test IsCompanyLogoExist action to Determines whether is company logo exists the specified company identifier .
        /// Expectation: Excpected result should True if is company logo exist the specified company identifier otherwise false.
        /// </summary>
        [TestMethod]
        public void IsCompanyLogoExistTest()
        {
            //Arrange
            SessionManager.CompanyId = 1;
            const string expectedResult = "True";
            MockCompanySettingServiceProxy.Expect(x => x.IsCompanyLogoExist(1, 1)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsCompanyLogoExist(1, DateTime.Now.ToString(CultureInfo.InvariantCulture), "LI", "20140604") as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual.Content);
        }

        /// <summary>
        /// Scenario: Test method for Unauthorized access.
        /// Expectation: http status 400 return.
        /// </summary>
        [TestMethod]
        public void IsCompanyLogoExistBadRequestTest()
        {
            //Arrange
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.IsCompanyLogoExist(2, DateTime.Now.ToString(CultureInfo.InvariantCulture), "LI", "20140604") as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company data response.
        /// </summary>
        /// <value>
        /// The company respose data.
        /// </value>
        private static Logo LogoData
        {
            get
            {
                var logo = new Logo
                {

                    LogoImage = new byte[] { 100, 32, 31, 24 },
                    LogoImageContentType = "image/gif"
                };
                return logo;
            }
        }

        /// <summary>
        /// Gets the company setting data with empty data.
        /// </summary>
        /// <value>
        /// The company setting data with empty data.
        /// </value>
        private static Logo LogoEmptyData
        {
            get
            {
                var logo = new Logo
                {
                    LogoImage = new byte[] { },
                    LogoImageContentType = ""
                };
                return logo;
            }
        }

        #endregion
    }
}
