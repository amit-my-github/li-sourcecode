using LI.Core.Common.Constants;
using LI.WebApi.Controllers.Version1.Search;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Models.Version1.Search;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version1.Search
{
    /// <summary>
    /// Search controller test class
    /// </summary>
    [TestClass]
    public class SearchV1ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SearchV1Controller _target;

        /// <summary>
        /// The mock search service
        /// </summary>
        private Mock<ISearchService> _mockSearchService;
        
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSearchService = new Mock<ISearchService>();
            _target = new SearchV1Controller
            {
                SearchService = _mockSearchService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<SearchV1Controller>(_target, "search", new Uri("https://localhost/LIWebApi/search"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.TaxIntelligence);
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
        /// Scenario: Test "Get" method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                Q = "recht"
            };
            _mockSearchService.Setup(x => x.ExecuteSearch(It.IsAny<SearchRequest>())).Returns(new SearchResponse
            {
                Count = 1,
                Documents = new List<Document>
                {
                    new Document
                    {
                        Id = "17321931",
                        Title = "Nederlands Juristenblad, Fiscaal recht",
                        Subtitle = "NJB 2016/572 - 15-03-2016",
                        Url = "https://localhost/LIWeb/documents/17321931?srcfrm=basic+search&stext=recht&docindex=1"
                    }
                }
            });
            
            //Act
            var actual = _target.Get(request);
            var contentResult = actual as OkNegotiatedContentResult<SearchResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(1, contentResult.Content.Count);
            Assert.AreEqual(1, contentResult.Content.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test "Get" method with null request
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetWithNullRequestTest()
        {
            //Act
            var actual = _target.Get(null);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.BadRequest, contentResult.Response.StatusCode);
        }

        #endregion
    }
}
