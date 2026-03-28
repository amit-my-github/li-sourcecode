using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document annotation management test class
    /// </summary>
    [TestClass]
    public class DocumentAnnotationManagementTest : TestBase
    {
        #region Member veriables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentAnnotationManagement _target;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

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
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _target = new DocumentAnnotationManagement(SubSiteCode.LegalIntelligence, _mockDocumentAnnotationRepository.Object)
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
        /// Scenario: Test "SaveDocumentAnnotation" action method to save document annotation of li library content highlighted with source with signed-in user test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationTest()
        {
            //Arrange
            _mockDocumentAnnotationRepository.Setup(x => x.Save(It.IsAny<DocumentAnnotation>())).Returns(true);

            //Act
            var actual = _target.SaveDocumentAnnotation(DocumentAnnotationRequest);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotation" action method with null request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationWithNullRequestTest()
        {
            //Act
            var actual = _target.SaveDocumentAnnotation(null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotation" action method to save document annotation of li library content highlighted with zero source id found test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationWithZeroSourceIdTest()
        {
            //Arrange
            var request = DocumentAnnotationRequest;
            request.SourceId = 0;

            //Act
            var actual = _target.SaveDocumentAnnotation(DocumentAnnotationRequest);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotationDossierNoteMapping" method to save document annotation dossier note mapping.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationDossierNoteMappingTest()
        {
            //Arrange
            _mockDocumentAnnotationRepository.Setup(x => x.SaveDocumentAnnotationDossierNoteMapping(It.IsAny<DocumentAnnotationDossierNoteMapping>())).Returns(true);

            //Act
            var actual = _target.SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMappingRequest);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotationDossierNoteMapping" method with null request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationDossierNoteMappingWithNullRequestTest()
        {
            //Act
            var actual = _target.SaveDocumentAnnotationDossierNoteMapping(null);

            //Assert
            Assert.IsFalse(actual);
            _mockDocumentAnnotationRepository.Verify(x => x.SaveDocumentAnnotationDossierNoteMapping(It.IsAny<DocumentAnnotationDossierNoteMapping>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotationDossierNoteMapping" method with invalid request.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationDossierNoteMappingWithInvalidRequestTest()
        {
            //Act
            var actual = _target.SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMappingInvalidRequest);

            //Assert
            Assert.IsFalse(actual);
            _mockDocumentAnnotationRepository.Verify(x => x.SaveDocumentAnnotationDossierNoteMapping(It.IsAny<DocumentAnnotationDossierNoteMapping>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test "DeleteDocumentAnnotationDossierNoteMapping" method to delete document annotation dossier note mapping.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationDossierNoteMappingTest()
        {
            //Arrange
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteDocumentAnnotationDossierNoteMapping(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.DeleteDocumentAnnotationDossierNoteMapping(DeleteDocumentAnnotationDossierNoteMappingRequest);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "DeleteDocumentAnnotationDossierNoteMapping" method with null request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationDossierNoteMappingWithNullRequestTest()
        {
            //Act
            var actual = _target.DeleteDocumentAnnotationDossierNoteMapping(null);

            //Assert
            Assert.IsFalse(actual);
            _mockDocumentAnnotationRepository.Verify(x => x.DeleteDocumentAnnotationDossierNoteMapping(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test "DeleteDocumentAnnotationDossierNoteMapping" method with invalid request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationDossierNoteMappingWithInvalidRequestTest()
        {
            //Act
            var actual = _target.DeleteDocumentAnnotationDossierNoteMapping(DeleteDocumentAnnotationDossierNoteMappingInvalidRequest);

            //Assert
            Assert.IsFalse(actual);
            _mockDocumentAnnotationRepository.Verify(x => x.DeleteDocumentAnnotationDossierNoteMapping(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never());
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document annotation request.
        /// </summary>
        /// <value>
        /// The document annotation request.
        /// </value>
        private static DocumentAnnotationRequest DocumentAnnotationRequest => new DocumentAnnotationRequest
        {
            UserId = 10479,
            SourceId = 107045,
            Version = "8.8.0",
            Xfdf = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields><field name=\"ACombo\"><value>Red</value></field></fields><annots><square subject=\"Rectangle\" page=\"0\" rect=\"306.01,744.85,408.98,775.94\" flags=\"print\" name=\"447c49b7-5e50-4b13-adc8-c291102466e6\" title=\"Guest\" date=\"D:20171226120150-08'00'\" color=\"#000000\" width=\"5\" creationdate=\"D:20171226120147-08'00'\"><popup flags=\"print,nozoom,norotate\" page=\"0\" rect=\"0,767,112.5,842\" open=\"no\"/></square></annots></xfdf>"
        };

        /// <summary>
        /// Gets the document annotation dossier note mapping request.
        /// </summary>
        /// <value>
        /// The document annotation dossier note mapping request.
        /// </value>
        private static DocumentAnnotationDossierNoteMappingRequest DocumentAnnotationDossierNoteMappingRequest => new DocumentAnnotationDossierNoteMappingRequest
        {
            AnnotationId = "e537beb3-d10e-8594-3f06-7023d5492f89",
            SourceId = 11018,
            UserId = 1,
            PageNumber = 111,
            DossierNoteId = 10981
        };

        /// <summary>
        /// Gets the document annotation dossier note mapping invalid request.
        /// </summary>
        /// <value>
        /// The document annotation dossier note mapping invalid request.
        /// </value>
        private static DocumentAnnotationDossierNoteMappingRequest DocumentAnnotationDossierNoteMappingInvalidRequest => new DocumentAnnotationDossierNoteMappingRequest
        {
            AnnotationId = "",
            SourceId = 0,
            UserId = 1,
            PageNumber = 0
        };

        /// <summary>
        /// Gets the delete document annotation dossier note mapping request.
        /// </summary>
        /// <value>
        /// The delete document annotation dossier note mapping request.
        /// </value>
        private static DeleteDocumentAnnotationDossierNoteMappingRequest DeleteDocumentAnnotationDossierNoteMappingRequest => new DeleteDocumentAnnotationDossierNoteMappingRequest
        {
            AnnotationId = "e537beb3-d10e-8594-3f06-7023d5492f89",
            SourceId = 11018,
            UserId = 1
        };

        /// <summary>
        /// Gets the delete document annotation dossier note mapping invalid request.
        /// </summary>
        /// <value>
        /// The delete document annotation dossier note mapping invalid request.
        /// </value>
        private static DeleteDocumentAnnotationDossierNoteMappingRequest DeleteDocumentAnnotationDossierNoteMappingInvalidRequest => new DeleteDocumentAnnotationDossierNoteMappingRequest
        {
            AnnotationId = "",
            SourceId = 0,
            UserId = 1
        };

        #endregion
    }
}
