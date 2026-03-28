using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document.HighlightedAnnotation
{
    /// <summary>
    /// Document annotation highlighted text management test class
    /// </summary>
    [TestClass]
    public class DocumentAnnotationHighlightedTextManagementTest : TestBase
    {
        #region Member veriables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentAnnotationHighlightedTextManagement _target;

        /// <summary>
        /// The mock document annotation highlighted text repository
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextRepository> _mockDocumentAnnotationHighlightedTextRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDocumentAnnotationHighlightedTextRepository = new Mock<IDocumentAnnotationHighlightedTextRepository>();
            _target = new DocumentAnnotationHighlightedTextManagement(SubSiteCode.LegalIntelligence, _mockDocumentAnnotationHighlightedTextRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to save document annotation highlighted text of li library content highlighted with source with signed-in user test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.Save(It.IsAny<DocumentAnnotationHighlightedText>())).Returns(true);

            //Act
            var actual = _target.Save(DocumentAnnotationHighlightedTextRequest);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to save document annotation highlighted text of li library content highlighted with zero source id found test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextWithZeroSourceIdTest()
        {
            //Arrange
            var request = DocumentAnnotationHighlightedTextRequest;
            request.SourceId = 0;

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to save document annotation highlighted text of li library content highlighted with null or empty annotation id found test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextWithNullAnnotationIdTest()
        {
            //Arrange
            var request = DocumentAnnotationHighlightedTextRequest;
            request.AnnotationId = null;

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to save document annotation highlighted text of li library content highlighted with null or empty highlighted text found test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextWithNullHighlightedTextTest()
        {
            //Arrange
            var request = DocumentAnnotationHighlightedTextRequest;
            request.HighlightedText = null;

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to delete document annotation highlighted text of li library content highlighted with source with signed-in user test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.Delete(114978, 11165, "c6cd8174-4d40-bd31-78f9-57b22770c064");

            //Assert
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to delete document annotation highlighted text of li library content highlighted with zero user id found test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextWithZeroUserIdTest()
        {
            //Act
            _target.Delete(0, 11165, "c6cd8174-4d40-bd31-78f9-57b22770c064");

            //Assert
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to delete document annotation highlighted text of li library content highlighted with zero source id found test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextWithZeroSourceIdTest()
        {
            //Act
            _target.Delete(114978, 0, "c6cd8174-4d40-bd31-78f9-57b22770c064");

            //Assert
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to delete document annotation highlighted text of li library content highlighted with null or empty annotation id found test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextWithNullAnnotationIdTest()
        {
            //Act
            _target.Delete(114978, 11165, null);

            //Assert
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document annotation highlighted text request.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text request.
        /// </value>
        private static DocumentAnnotationHighlightedTextRequest DocumentAnnotationHighlightedTextRequest => new DocumentAnnotationHighlightedTextRequest
        {
            UserId = 114978,
            SourceId = 11165,
            PageNumber = 39,
            AnnotationId = "c6cd8174-4d40-bd31-78f9-57b22770c064",
            HighlightedText = "Artikel 107, tweede lid, van de Grondwet"
        };

        #endregion
    }
}
