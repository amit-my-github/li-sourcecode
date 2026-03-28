using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document identifier updater test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentIdUpdaterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentIdUpdater _target;

        /// <summary>
        /// The mock document unit of work
        /// </summary>
        private Mock<IDocumentUnitOfWork> _mockDocumentUnitOfWork;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockDocumentUnitOfWork = new Mock<IDocumentUnitOfWork>();
            _target = new DocumentIdUpdater(subSiteCode, _mockDocumentUnitOfWork.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario:Test method to test Updates the document ids method.
        /// Expectation: Should update document ids
        /// </summary>
        [TestMethod]
        public void UpdateDocumentIdTest()
        {
            //Arrange
            const string oldDocumentId = "123";
            const string newDocumentId = "456";
            _mockDocumentUnitOfWork.Setup(x => x.DossierDocRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockDocumentUnitOfWork.Setup(x => x.DossierNoteRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockDocumentUnitOfWork.Setup(x => x.LibraryCatalogRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockDocumentUnitOfWork.Setup(x => x.InternalContentRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.UpdateDocumentId(oldDocumentId, newDocumentId);

            //Assert
            _mockDocumentUnitOfWork.Verify(x => x.DossierDocRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockDocumentUnitOfWork.Verify(x => x.DossierNoteRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockDocumentUnitOfWork.Verify(x => x.LibraryCatalogRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockDocumentUnitOfWork.Verify(x => x.InternalContentRepository.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        #endregion
    }
}
