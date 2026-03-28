using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Resources.Localization;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Search;
using LI.WebApi.Controllers.Version2.Digibieb;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Digibieb;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using LibrarySource = LI.Model.BusinessModel.Digibieb.LibrarySource;
using LibrarySourceRequest = LI.Model.BusinessModel.Digibieb.LibrarySourceRequest;
using LibrarySourceResponse = LI.Model.BusinessModel.Digibieb.LibrarySourceResponse;

namespace LI.WebApi.Test.Implementation.Digibieb
{
    /// <summary>
    /// Library source service test class
    /// </summary>
    [TestClass]
    public class LibrarySourceServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibrarySourceService _target;

        /// <summary>
        /// The mock source service proxy
        /// </summary>
        private Mock<ISourceServiceProxy> _mockSourceServiceProxy;

        /// <summary>
        /// The mock company setting management service
        /// </summary>
        private Mock<ICompanySettingManagementServiceProxy> _mockCompanySettingManagementService;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSourceServiceProxy = new Mock<ISourceServiceProxy>();
            _mockCompanySettingManagementService = new Mock<ICompanySettingManagementServiceProxy>();
            _mockSourceServiceProxy.SetupAllProperties();
            _mockCompanySettingManagementService.SetupAllProperties();
            var controller = new LibraryV2Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "library/sources", new Uri("https://localhost/LIWebApi/library/sources"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.DefaultSubSiteCode);
            apiControllerMockup.Set();
            _target = new LibrarySourceService(_mockSourceServiceProxy.Object, _mockCompanySettingManagementService.Object) { Controller = controller };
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
        /// Scenario: Test "GetLibrarySources" method with null request
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourcesNullTest()
        {
            //Arrange
            var response = LibrarySourceResponseData;
            _mockSourceServiceProxy.Setup(x => x.GetLibrarySources(It.IsAny<LibrarySourceRequest>())).Returns(response);

            //Act
            var actual = _target.GetLibrarySources(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Sources.Count, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourcesTest()
        {
            //Arrange
            var response = LibrarySourceResponseData;
            _mockSourceServiceProxy.Setup(x => x.GetLibrarySources(It.IsAny<LibrarySourceRequest>())).Returns(response);

            //Act
            var actual = _target.GetLibrarySources(LibrarySourceRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Sources.Count, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourcesWithSearchTextTest()
        {
            //Arrange
            var response = LibrarySourceResponseDataWithSearchText;
            _mockSourceServiceProxy.Setup(x => x.GetLibrarySources(It.IsAny<LibrarySourceRequest>())).Returns(response);

            //Act
            var actual = _target.GetLibrarySources(LibrarySourceRequestWithSearchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Sources.Count, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method when no library sources available
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourcesWithNoResponseTest()
        {
            //Arrange
            _mockSourceServiceProxy.Setup(x => x.GetLibrarySources(It.IsAny<LibrarySourceRequest>()));

            //Act
            var actual = _target.GetLibrarySources(LibrarySourceRequestWithSearchText);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "IsAuthorized" method for company is authorized for library source.
        /// Expectation: Result should be string empty.
        /// </summary>
        [TestMethod]
        public void CompanyAuthorizedLibrarySourceTest()
        {
            //Arrange
            _mockCompanySettingManagementService.Setup(x => x.IsAuthorizedToRetrieveLibraryBooksViaApi(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAuthorized" method for company is unauthorized for library source.
        /// Expectation: Result should be unaithorized access message.
        /// </summary>
        [TestMethod]
        public void CompanyUnauthorizedLibrarySourceTest()
        {
            //Arrange
            _mockCompanySettingManagementService.Setup(x => x.IsAuthorizedToRetrieveLibraryBooksViaApi(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResourceManager.GetResource(TextResourceKeys.UnauthorizedAccess, CultureCode.DutchNetherlands), actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library source request.
        /// </summary>
        /// <value>
        /// The library source request.
        /// </value>
        private static Models.Version2.Digibieb.LibrarySourceRequest LibrarySourceRequest => new Models.Version2.Digibieb.LibrarySourceRequest
        {
            Start = 0,
            Rows = 10
        };

        /// <summary>
        /// Gets the library source request with search text.
        /// </summary>
        /// <value>
        /// The library source request with search text.
        /// </value>
        private static Models.Version2.Digibieb.LibrarySourceRequest LibrarySourceRequestWithSearchText => new Models.Version2.Digibieb.LibrarySourceRequest
        {
            Start = 0,
            Rows = 10,
            Q = "Accountantsaansprakelijkheid - druk: 1 - 2019"
        };

        /// <summary>
        /// Gets the library source response data with search text.
        /// </summary>
        /// <value>
        /// The library source response data with search text.
        /// </value>
        private static LibrarySourceResponse LibrarySourceResponseDataWithSearchText
        {
            get
            {
                var sourceListResponse = new LibrarySourceResponse { Count = 1 };
                sourceListResponse.Sources.AddRange(LibrarySourceWithSearchText);
                return sourceListResponse;
            }
        }

        /// <summary>
        /// Gets the library source with search text.
        /// </summary>
        /// <value>
        /// The library source with search text.
        /// </value>
        private static ICollection<LibrarySource> LibrarySourceWithSearchText => new List<LibrarySource> {
            new LibrarySource {
                NumericDateAdded = 20190801,
                Publisher = "Kluwer",
                SourceId = 10069,
                Source = "Accountantsaansprakelijkheid - druk: 1 - 2019",
                IsbnIssn = "9789013151718",
                IssueYear = "2010"
            }
        };

        /// <summary>
        /// Gets the library source response data.
        /// </summary>
        /// <value>
        /// The library source response data.
        /// </value>
        private static LibrarySourceResponse LibrarySourceResponseData
        {
            get
            {
                var sourceListResponse = new LibrarySourceResponse { Count = 2 };
                sourceListResponse.Sources.AddRange(LibrarySourceData);
                return sourceListResponse;
            }
        }

        /// <summary>
        /// Gets the library source data.
        /// </summary>
        /// <value>
        /// The library source data.
        /// </value>
        private static ICollection<LibrarySource> LibrarySourceData => new List<LibrarySource>
        {
            new LibrarySource
            {
                NumericDateAdded= 20190801,
                Publisher= "Kluwer",
                SourceId= 10084,
                Source= "Aanvullen van subjectieve rechten - druk: 1 - 2019",
                IsbnIssn= "9789013153453",
                IssueYear = "2010"
            },
            new LibrarySource
            {
                NumericDateAdded= 20190801,
                Publisher= "Kluwer",
                SourceId=10069,
                Source= "Accountantsaansprakelijkheid - druk: 1 - 2019",
                IsbnIssn= "9789013151718",
                IssueYear = "2011"
            }
        };

        #endregion
    }
}
