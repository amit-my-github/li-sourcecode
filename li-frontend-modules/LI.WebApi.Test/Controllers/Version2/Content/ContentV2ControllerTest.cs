using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Content;
using LI.WebApi.Controllers.Version2.Content;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Filters;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Models.Version2.Content;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version2.Content
{
    /// <summary>
    /// Content v2 controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ContentV2ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ContentV2Controller _target;

        /// <summary>
        /// The mock content service
        /// </summary>
        private Mock<IContentService> _mockContentService;

        /// <summary>
        /// The mock document search service
        /// </summary>
        private Mock<IDocumentSearchService> _mockDocumentSearchService;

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
            _mockContentService = new Mock<IContentService>();
            _mockDocumentSearchService = new Mock<IDocumentSearchService>();
            _target = new ContentV2Controller
            {
                ContentService = _mockContentService.Object,
                DocumentSearchService = _mockDocumentSearchService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<ContentV2Controller>(_target, "content", new Uri("https://localhost/LIWebApi/content/documents"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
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
        /// Scenario: Test "GetRawContent" method for no found document/no access document.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetRawContentNotFoundTest()
        {
            //Arrange
            _mockContentService.Setup(x => x.GetContent(It.IsAny<string>())).Returns((DocumentContent)null);
            
            //Act
            var actual = _target.GetRawContent("11372637");
            
            //Assert
            Assert.IsInstanceOfType(actual, typeof(NotFoundResult));
        }

        /// <summary>
        /// Scenario: Test "GetRawContent" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetRawContentTest()
        {
            //Arrange
            _mockContentService.Setup(x => x.GetContent(It.IsAny<string>())).Returns(DocumentContent);
            
            //Act
            var actual = _target.GetRawContent("11372637");
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual("application/pdf", contentResult.Response.Content.Headers.ContentType.MediaType);
        }

        /// <summary>
        /// Scenario: Test "GetRawContent" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetRawContentForHtmlDocumentTest()
        {
            //Arrange
            _mockContentService.Setup(x => x.GetContent(It.IsAny<string>())).Returns(HtmlDocumentContent);
            
            //Act
            var actual = _target.GetRawContent("15321059");
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual("text/html", contentResult.Response.Content.Headers.ContentType.MediaType);
            Assert.AreEqual("utf-8", contentResult.Response.Content.Headers.ContentType.CharSet);
        }

        /// <summary>
        /// Scenario: Test "GetMetadata" method for no found document/no access document.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetMetadataNotFoundTest()
        {
            //Arrange
            _mockContentService.Setup(x => x.GetMetadata(It.IsAny<string>())).Returns((DocumentMetadata)null);

            //Act
            var actual = _target.GetMetadata("11372637");
            
            //Assert
            Assert.IsInstanceOfType(actual, typeof(NotFoundResult));
        }

        /// <summary>
        /// Scenario: Test "GetMetadata" method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetMetadataTest()
        {
            //Arrange
            _mockContentService.Setup(x => x.GetMetadata(It.IsAny<string>())).Returns(new DocumentMetadata
            {
                Id = "11372637"
            });

            //Act
            var actual = _target.GetMetadata("11372637");
            var result = actual as OkNegotiatedContentResult<DocumentMetadata>;

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("11372637", result.Content.Id);
        }

        /// <summary>
        /// Scenario: Test "Get" method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetMethodWithNullRequestTest()
        {
            //Act
            var actual = _target.Get(null);

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = (actual as ResponseMessageResult)?.Response;
            Assert.IsNotNull(actualResponse);
            Assert.AreEqual(HttpStatusCode.BadRequest, actualResponse.StatusCode);
            var validationError = actualResponse.Content as ObjectContent<ValidationError>;
            Assert.IsNotNull(validationError);
            var validationMessages = validationError.Value as ValidationError;
            Assert.IsNotNull(validationMessages);
            Assert.AreEqual("The request is invalid.", validationMessages.Message);
            Assert.IsNotNull(validationMessages.Errors);
            Assert.AreEqual(1, validationMessages.Errors.Count);
            Assert.AreEqual("The from-date is either empty or invalid based on coordinated universal time format. Date should in either yyyy-MM-ddTHH:mm:ss.fffZ or yyyy-MM-ddTHH:mm:ssZ format.", validationMessages.Errors[nameof(ModifiedContentRequest.FromDate)].First());
        }

        /// <summary>
        /// Scenario: Test "Get" method with invalid date format in request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetMethodWithValidRequestTest()
        {
            //Arrange
            var response = new ModifiedContentResponse {Count = 51};
            response.DocumentIds.AddRange(new List<string>{ "3587607", "3587608" });
            _mockDocumentSearchService.Setup(x => x.GetModifiedContent(It.IsAny<ModifiedContentRequest>())).Returns(response);

            //Act
            var actual = _target.Get(ModifiedContentRequest);

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual as OkNegotiatedContentResult<ModifiedContentResponse>;
            Assert.IsNotNull(actualResponse);
            var content = actualResponse.Content;
            Assert.IsNotNull(content);
            Assert.AreEqual(51, content.Count);
            Assert.AreEqual(2, content.DocumentIds.Count);
        }

        /// <summary>
        /// Scenario: Test "GetDeletedDocuments" method with null request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDeletedDocumentsWithNullRequestTest()
        {
            //Act
            var actual = _target.GetDeletedDocuments(null);

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = (actual as ResponseMessageResult)?.Response;
            Assert.IsNotNull(actualResponse);
            Assert.AreEqual(HttpStatusCode.BadRequest, actualResponse.StatusCode);
            var validationError = actualResponse.Content as ObjectContent<ValidationError>;
            Assert.IsNotNull(validationError);
            var validationMessages = validationError.Value as ValidationError;
            Assert.IsNotNull(validationMessages);
            Assert.AreEqual("The request is invalid.", validationMessages.Message);
            Assert.IsNotNull(validationMessages.Errors);
            Assert.AreEqual(1, validationMessages.Errors.Count);
            Assert.AreEqual("The from-date is either empty or invalid based on coordinated universal time format. Date should in either yyyy-MM-ddTHH:mm:ss.fffZ or yyyy-MM-ddTHH:mm:ssZ format.", validationMessages.Errors[nameof(ModifiedContentRequest.FromDate)].First());
        }

        /// <summary>
        /// Scenario: Test "GetDeletedDocuments" method with invalid date format in request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDeletedDocumentsWithValidRequestTest()
        {
            //Arrange
            var request = new DeletedContentRequest { Start = 0, Rows = 4, FromDate = "2010-05-01T00:00:00.000Z", ToDate = "2013-05-30T00:00:00.000Z" };
            _mockDocumentSearchService.Setup(x => x.GetDeletedContent(It.IsAny<DeletedContentRequest>())).Returns(GetDeletedContentResponse());

            //Act
            var actual = _target.GetDeletedDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual as OkNegotiatedContentResult<DeletedContentResponse>;
            Assert.IsNotNull(actualResponse);
            var content = actualResponse.Content;
            Assert.IsNotNull(content);
            Assert.AreEqual(6, content.Count);
            Assert.AreEqual(request.Rows.Value, content.DocumentIds.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the modified content request.
        /// </summary>
        /// <value>
        /// The modified content request.
        /// </value>
        private static ModifiedContentRequest ModifiedContentRequest => new ModifiedContentRequest { Start = 0, Rows = 2, FromDate = "2020-05-01T05:05:45.865Z", ToDate = "2020-05-30T05:05:45.865Z" };

        /// <summary>
        /// Gets the content of the document.
        /// </summary>
        /// <value>
        /// The content of the document.
        /// </value>
        private static DocumentContent DocumentContent => new DocumentContent
        {
            ContentType = "application/pdf",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        /// <summary>
        /// Gets the content of the HTML document.
        /// </summary>
        /// <value>
        /// The content of the HTML document.
        /// </value>
        private static DocumentContent HtmlDocumentContent => new DocumentContent
        {
            CharSet = "UTF-8",
            ContentType = "text/html",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        /// <summary>
        /// Gets the deleted content response.
        /// </summary>
        /// <returns>
        /// Returns Deleted content response
        /// </returns>
        private static DeletedContentResponse GetDeletedContentResponse()
        {
            var response = new DeletedContentResponse {Count = 6};
            response.DocumentIds.AddRange(new[] { "1006", "1005", "1004", "1003" });
            return response;
        }

        #endregion
    }
}