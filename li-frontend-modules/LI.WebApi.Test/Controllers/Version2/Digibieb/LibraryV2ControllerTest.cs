using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.WebApi.Controllers.Version2.Digibieb;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.Digibieb;
using LI.WebApi.Models.Version2.Digibieb;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version2.Digibieb
{
    /// <summary>
    /// Library v2 controller test class
    /// </summary>
    [TestClass]
    public class LibraryV2ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private LibraryV2Controller _target;
        
        /// <summary>
        /// The mock library source service
        /// </summary>
        private Mock<ILibrarySourceService> _mockLibrarySourceService;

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
            _mockLibrarySourceService = new Mock<ILibrarySourceService>();
            _target = new LibraryV2Controller
            {
                LibrarySourceService = _mockLibrarySourceService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<LibraryV2Controller>(_target, "library/sources", new Uri("https://localhost/LIWebApi/library/sources"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.DefaultSubSiteCode);
            apiControllerMockup.Set();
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
        /// Scenario: Test "Get" method with null request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourceNullTest()
        {
            //Arrange
            var response = LibrarySourceResponseData;
            _mockLibrarySourceService.Setup(x => x.GetLibrarySources(null)).Returns(LibrarySourceResponseData).Verifiable();
            _mockLibrarySourceService.Setup(x => x.IsAuthorized()).Returns(string.Empty);

            //Act
            var actual = _target.Get(null);
            var contentResult = actual as OkNegotiatedContentResult<LibrarySourceResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Sources.Count, contentResult.Content.Sources.Count);
            Assert.AreEqual(response.Sources.ElementAt(0).SourceId, contentResult.Content.Sources.ElementAt(0).SourceId);
            Assert.AreEqual(response.Sources.ElementAt(0).Source, contentResult.Content.Sources.ElementAt(0).Source);
            Assert.AreEqual(response.Sources.ElementAt(0).IsbnIssn, contentResult.Content.Sources.ElementAt(0).IsbnIssn);
            Assert.AreEqual(response.Sources.ElementAt(0).IssueYear, contentResult.Content.Sources.ElementAt(0).IssueYear);
            Assert.AreEqual(response.Sources.ElementAt(1).SourceId, contentResult.Content.Sources.ElementAt(1).SourceId);
            Assert.AreEqual(response.Sources.ElementAt(1).Source, contentResult.Content.Sources.ElementAt(1).Source);
            Assert.AreEqual(response.Sources.ElementAt(1).IsbnIssn, contentResult.Content.Sources.ElementAt(1).IsbnIssn);
            Assert.AreEqual(response.Sources.ElementAt(1).IssueYear, contentResult.Content.Sources.ElementAt(1).IssueYear);
            _mockLibrarySourceService.Verify();
        }

        /// <summary>
        /// Scenario: Test "Get" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourceTest()
        {
            //Arrange
            var response = LibrarySourceResponseData;
            _mockLibrarySourceService.Setup(x => x.GetLibrarySources(It.IsAny<LibrarySourceRequest>())).Returns(LibrarySourceResponseData).Verifiable();
            _mockLibrarySourceService.Setup(x => x.IsAuthorized()).Returns(string.Empty);

            //Act
            var actual = _target.Get(LibrarySourceRequest);
            var contentResult = actual as OkNegotiatedContentResult<LibrarySourceResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Sources.Count, contentResult.Content.Sources.Count);
            Assert.AreEqual(response.Sources.ElementAt(0).SourceId, contentResult.Content.Sources.ElementAt(0).SourceId);
            Assert.AreEqual(response.Sources.ElementAt(0).Source, contentResult.Content.Sources.ElementAt(0).Source);
            Assert.AreEqual(response.Sources.ElementAt(0).IsbnIssn, contentResult.Content.Sources.ElementAt(0).IsbnIssn);
            Assert.AreEqual(response.Sources.ElementAt(0).IssueYear, contentResult.Content.Sources.ElementAt(0).IssueYear);
            Assert.AreEqual(response.Sources.ElementAt(1).SourceId, contentResult.Content.Sources.ElementAt(1).SourceId);
            Assert.AreEqual(response.Sources.ElementAt(1).Source, contentResult.Content.Sources.ElementAt(1).Source);
            Assert.AreEqual(response.Sources.ElementAt(1).IsbnIssn, contentResult.Content.Sources.ElementAt(1).IsbnIssn);
            Assert.AreEqual(response.Sources.ElementAt(1).IssueYear, contentResult.Content.Sources.ElementAt(1).IssueYear);
            _mockLibrarySourceService.Verify();
        }

        /// <summary>
        /// Scenario: Test "Get" method with searchtext
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourceWithSearchTextTest()
        {
            //Arrange
            var response = LibrarySourceResponseDataWithSearchText;
            _mockLibrarySourceService.Setup(x => x.GetLibrarySources(It.IsAny<LibrarySourceRequest>())).Returns(LibrarySourceResponseDataWithSearchText).Verifiable();
            _mockLibrarySourceService.Setup(x => x.IsAuthorized()).Returns(string.Empty).Verifiable();

            //Act
            var actual = _target.Get(LibrarySourceRequestWithSearchText);
            var contentResult = actual as OkNegotiatedContentResult<LibrarySourceResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Sources.Count, contentResult.Content.Sources.Count);
            Assert.AreEqual(response.Sources.ElementAt(0).SourceId, contentResult.Content.Sources.ElementAt(0).SourceId);
            Assert.AreEqual(response.Sources.ElementAt(0).Source, contentResult.Content.Sources.ElementAt(0).Source);
            Assert.AreEqual(response.Sources.ElementAt(0).IsbnIssn, contentResult.Content.Sources.ElementAt(0).IsbnIssn);
            Assert.AreEqual(response.Sources.ElementAt(0).IssueYear, contentResult.Content.Sources.ElementAt(0).IssueYear);
            _mockLibrarySourceService.Verify();
        }

        /// <summary>
        /// Scenario: Test "Get" method with fix start and rows
        /// Expectation: Result should be unauthorize access.
        /// </summary>
        [TestMethod]
        public void GetLibrarySourceUnauthorizedTest()
        {
            //Arrange
            _mockLibrarySourceService.Setup(x => x.IsAuthorized()).Returns(ResponseStatus.NoAccess).Verifiable();

            //Act
            var actual = _target.Get(LibrarySourceRequest);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
            _mockLibrarySourceService.Verify();
        }

        #endregion

        #region Test Data       

        /// <summary>
        /// Gets the library source request.
        /// </summary>
        /// <value>
        /// The library source request.
        /// </value>
        private static LibrarySourceRequest LibrarySourceRequest => new LibrarySourceRequest
        {
            Start = 0,
            Rows = 10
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
                DateAdded= 20190801,
                Publisher= "Kluwer",
                SourceId= 10084,
                Source= "Aanvullen van subjectieve rechten - druk: 1 - 2019",
                IsbnIssn= "9789013153453",
                IssueYear = "2010"
            },
            new LibrarySource
            {
                DateAdded= 20190801,
                Publisher= "Kluwer",
                SourceId=10069,
                Source= "Accountantsaansprakelijkheid - druk: 1 - 2019",
                IsbnIssn= "9789013151718",
                IssueYear = "1993"
            }
        };

        /// <summary>
        /// Gets the library source request with search text.
        /// </summary>
        /// <value>
        /// The library source request with search text.
        /// </value>
        private static LibrarySourceRequest LibrarySourceRequestWithSearchText => new LibrarySourceRequest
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
                DateAdded = 20190801,
                Publisher = "Kluwer",
                SourceId = 10069,
                Source = "Accountantsaansprakelijkheid - druk: 1 - 2019",
                IsbnIssn = "9789013151718",
                IssueYear = "2010"
            }
        };

        #endregion
    }
}
