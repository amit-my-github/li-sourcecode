using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Reports;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Publication access controller test class
    /// </summary>
    [TestClass]
    public class PublicationAccessControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private PublicationAccessController _target;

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
            _target = new PublicationAccessController
            {
                PublicationAccessReportService = MockPublicationAccessServiceProxy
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
        /// Scenario: Test Index with valid data when publisher admin requested.
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void PublicationAccessReportLoadWhenPublisherAdminRequestedTest()
        {
            //Arrange
            const int publisherUserId = 114907;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
            SessionManager.IsPublisherLogOn = true;
            MockPublicationAccessServiceProxy.Expect(x => x.GetPublisher(publisherUserId)).Return(new PublisherData{Id = 1, Name = "Kluwer"}).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ICollection<PublisherData>;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.Count);
        }

        /// <summary>
        /// Scenario: Test Index with valid data
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void PublicationAccessReportLoadTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            var publisherData = GetPublisherData();
            MockPublicationAccessServiceProxy.Expect(x => x.GetAllPublishers()).Return(publisherData).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ICollection<PublisherData>;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(publisherData.Count, viewModel.Count);
        }

        /// <summary>
        /// Scenario: Test Export with valid data
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void PublicationAccessReportExportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>{ UserRole.CompanyAdministrator };
            SessionManager.IsPublisherLogOn = true;
            var request = new PublicationAccessExportRequest {UserId = 114754, PublisherId = 1, IsPublisherAdmin = true};
            MockPublicationAccessServiceProxy.Expect(x => x.Export(request)).Return(GetBytes()).IgnoreArguments();

            //Act
            var actual = _target.Export(1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("Document_Access.xlsx", actual.FileDownloadName);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static ICollection<PublisherData> GetPublisherData()
        {
            return new List<PublisherData>
                {
                    new PublisherData {Id = 1, Name = "abc", Status = "Y"}, new PublisherData {Id = 2, Name = "def", Status = "N"}
                };
        }

        /// <summary>
        /// Get the bytes.
        /// </summary>
        /// <value>
        /// Returns random bytes.
        /// </value>
        private static byte[] GetBytes()
        {
            const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
            return Convert.FromBase64String(someScenario);
        }

        #endregion
    }
}
