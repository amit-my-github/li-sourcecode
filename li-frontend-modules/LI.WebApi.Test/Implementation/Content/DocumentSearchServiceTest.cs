using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Logging;
using LI.WebApi.Controllers.Version2.Content;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Models.Version2.Content;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using DeletedContentResponse = LI.Model.BusinessModel.Documents.DeletedContentResponse;

namespace LI.WebApi.Test.Implementation.Content
{
    /// <summary>
    /// Document search service test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentSearchServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentSearchService _target;


        /// <summary>
        /// The API controller mockup
        /// </summary>
        private ApiControllerMockup<BaseApiController> _apiControllerMockup;
        /// <summary>
        /// The mock document searcher service proxy
        /// </summary>
        private Mock<IDocumentSearcherServiceProxy> _mockDocumentSearcherServiceProxy;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ILoggingServiceProxy> _mockLoggingServiceProxy;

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
            _mockDocumentSearcherServiceProxy = new Mock<IDocumentSearcherServiceProxy>();
            _mockLoggingServiceProxy = new Mock<ILoggingServiceProxy>();
            var controller = new ContentV2Controller();
            _apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "content/documents", new Uri("https://localhost/LIWebApi/content/documents"));
            _apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            _apiControllerMockup.Set();
            _target = new DocumentSearchService(_mockDocumentSearcherServiceProxy.Object, _mockLoggingServiceProxy.Object) { Controller = controller };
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
        /// Scenario: Test "GetModifiedContent" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetModifiedContentMethodTest()
        {
            //Arrange
            var request = new ModifiedContentRequest {Start = 0, Rows = 2, FromDate = "2020-05-01T05:05:45.865Z", ToDate = "2020-05-30T05:05:45.865Z", Fq = new List<string> {"Publisher:Kluwer", "DocumentVisibility:DEFAULT"}};
            var response = new Model.BusinessModel.Documents.ModifiedContentResponse {Count = 51};
            response.DocumentIds.AddRange(new List<string> { "3587607", "3587608" });
            Model.BusinessModel.Documents.ModifiedContentRequest actualRequest = null;
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });
            _mockDocumentSearcherServiceProxy.Setup(x => x.GetModifiedContent(It.IsAny<Model.BusinessModel.Documents.ModifiedContentRequest>())).Returns(response).Callback((Model.BusinessModel.Documents.ModifiedContentRequest req) => { actualRequest = req; });

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualRequest);
            Assert.AreNotEqual(DateTime.MinValue, actualRequest.FromDate);
            Assert.AreNotEqual(DateTime.MinValue, actualRequest.ToDate);
            Assert.AreEqual(2, actualRequest.FilterQueries.Count);
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.AreEqual(258, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
        }

        /// <summary>
        /// Scenario: Test "GetDeletedContent" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDeletedContentMethodTest()
        {
            //Arrange
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            var request = new DeletedContentRequest {Start = 0, Rows = 4, FromDate = "2010-05-01T00:00:00.000Z", ToDate = "2013-05-30T00:00:00.000Z"};
            _mockDocumentSearcherServiceProxy.Setup(x => x.GetDeletedContent(It.IsAny<Model.BusinessModel.Documents.DeletedContentRequest>())).Returns(GetDeletedContent(request.Rows.Value));
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });

            //Act
            var actual = _target.GetDeletedContent(request);
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual(request.Rows.Value, actual.DocumentIds.Count);
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.AreEqual(260, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
        }

        /// <summary>
        /// Scenario: Test "GetDeletedContent" method with zero rows
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDeletedContentMethodWithZeroRowsTest()
        {
            //Arrange
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            var request = new DeletedContentRequest { Start = 0, Rows = 0, FromDate = "2010-05-01T00:00:00.000Z", ToDate = "2013-05-30T00:00:00.000Z" };
            _mockDocumentSearcherServiceProxy.Setup(x => x.GetDeletedContent(It.IsAny<Model.BusinessModel.Documents.DeletedContentRequest>())).Returns(GetDeletedContent(request.Rows.Value));
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });

            //Act
            var actual = _target.GetDeletedContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual(request.Rows.Value, actual.DocumentIds.Count);
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.AreEqual(260, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="rows">The rows.</param>
        /// <returns>Returns deleted content response</returns>
        private static DeletedContentResponse GetDeletedContent(int rows)
        {
            var response = new DeletedContentResponse {Count = 6};
            if (rows > 0)
            {
                response.DocumentIds.AddRange(new[] {"1006", "1005", "1004", "1003"});
            }
            return response;
        }

        #endregion

    }
}
