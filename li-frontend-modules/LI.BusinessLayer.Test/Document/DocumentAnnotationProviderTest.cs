using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document annotation provider test class
    /// </summary>
    [TestClass]
    public class DocumentAnnotationProviderTest : TestBase
    {
        #region Member veriables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentAnnotationProvider _target;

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
            _target = new DocumentAnnotationProvider(SubSiteCode.LegalIntelligence, _mockDocumentAnnotationRepository.Object)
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
        /// Scenario: Test "GetDocumentAnnotation" action method to get xfdf string to highlighted content in li library when feature enable test.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationTest()
        {
            //Arrange
            const int sourceId = 107045;
            const int userId = 10479;
            const string xfdf = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields><field name=\"ACombo\"><value>Red</value></field></fields><annots><square subject=\"Rectangle\" page=\"0\" rect=\"306.01,744.85,408.98,775.94\" flags=\"print\" name=\"447c49b7-5e50-4b13-adc8-c291102466e6\" title=\"Guest\" date=\"D:20171226120150-08'00'\" color=\"#000000\" width=\"5\" creationdate=\"D:20171226120147-08'00'\"><popup flags=\"print,nozoom,norotate\" page=\"0\" rect=\"0,767,112.5,842\" open=\"no\"/></square></annots></xfdf>";
            _mockDocumentAnnotationRepository.Setup(x => x.GetDocumentAnnotation(sourceId, userId)).Returns(DocumentAnnotation);

            //Act
            var actual = _target.GetDocumentAnnotation(sourceId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(xfdf, actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotation" action method to get xfdf string to highlighted content in li library without source identifier test
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationWithoutSourceIdTest()
        {
            //Act
            var actual = _target.GetDocumentAnnotation(0, 10479);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotation" action method to get xfdf string to highlighted content in li library without source identifier test
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationWithoutUserIdTest()
        {
            //Act
            var actual = _target.GetDocumentAnnotation(107045, 0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationDossierNoteDetails" method to get document annotation dossier note details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationDossierNoteDetailsTest()
        {
            //Arrange
            const string annotationId = "06cfc278-ec3b-576e-618d-715149161269";
            const int sourceId = 11018;
            const int userId = 1;
            _mockDocumentAnnotationRepository.Setup(x => x.GetDossierDocId(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns((long?)null);
            _mockDocumentAnnotationRepository.Setup(x => x.GetDocumentAnnotationDossierNoteDetails(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long?>())).Returns(DocumentAnnotationDossierNoteDetails);

            //Act
            var actual = _target.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(121, actual.DossierId);
            Assert.AreEqual(10, actual.DossierNoteId);
            _mockDocumentAnnotationRepository.Verify(x => x.GetDossierDocId(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once());
            _mockDocumentAnnotationRepository.Verify(x => x.GetDocumentAnnotationDossierNoteDetails(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long?>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationDossierNoteDetails" method to get document annotation dossier note details when request is invalid.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationDossierNoteDetailsWithInvalidRequestTest()
        {
            //Act
            var actual = _target.GetDocumentAnnotationDossierNoteDetails("", 0, 0);

            //Assert
            Assert.IsNotNull(actual);
            _mockDocumentAnnotationRepository.Verify(x => x.GetDossierDocId(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never());
            _mockDocumentAnnotationRepository.Verify(x => x.GetDocumentAnnotationDossierNoteDetails(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long?>()), Times.Never());
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document annotation.
        /// </summary>
        /// <value>
        /// The document annotation.
        /// </value>
        private static DocumentAnnotation DocumentAnnotation => new DocumentAnnotation
        {
            UserId = 10479,
            SourceId = 107045,
            Version = "8.8.0",
            XFDF = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields><field name=\"ACombo\"><value>Red</value></field></fields><annots><square subject=\"Rectangle\" page=\"0\" rect=\"306.01,744.85,408.98,775.94\" flags=\"print\" name=\"447c49b7-5e50-4b13-adc8-c291102466e6\" title=\"Guest\" date=\"D:20171226120150-08'00'\" color=\"#000000\" width=\"5\" creationdate=\"D:20171226120147-08'00'\"><popup flags=\"print,nozoom,norotate\" page=\"0\" rect=\"0,767,112.5,842\" open=\"no\"/></square></annots></xfdf>"
        };

        /// <summary>
        /// Gets the document annotation dossier note details.
        /// </summary>
        /// <value>
        /// The document annotation dossier note details.
        /// </value>
        private static DocumentAnnotationDossierNoteMappingDto DocumentAnnotationDossierNoteDetails => new DocumentAnnotationDossierNoteMappingDto
        {
            DossierId = 121,
            DossierNoteId = 10
        };

        #endregion
    }
}
