using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document bookmark management test class
    /// </summary>
    [TestClass]
    public class DocumentBookmarkManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentBookmarkManagement _target;

        /// <summary>
        /// The mock document bookmark repository
        /// </summary>
        private Mock<IDocumentBookmarkRepository> _mockDocumentBookmarkRepository;

        /// <summary>
        /// The mock document information provider
        /// </summary>
        private Mock<IDocumentInformationProvider> _mockDocumentInformationProvider;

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
            _mockDocumentBookmarkRepository = new Mock<IDocumentBookmarkRepository>();
            _mockDocumentInformationProvider = new Mock<IDocumentInformationProvider>();
            _target = new DocumentBookmarkManagement(SubSiteCode.LegalIntelligence, _mockDocumentBookmarkRepository.Object, _mockDocumentInformationProvider.Object)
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
        /// Scenario: Test "Add" method to add the document bookmark record.
        /// Expectation: Add method should be call once.
        /// </summary>
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            _mockDocumentBookmarkRepository.Setup(x => x.Add(It.IsAny<Data.Entity.DocumentBookmark>()));
            var bookReadingLock = new DocumentBookmark
            {
                UserId = 1,
                SourceId = 21721917,
                PageNumber = 10,
                Name = "Pagina 10"
            };

            //Act
            _target.Add(bookReadingLock);

            //Assert
            _mockDocumentBookmarkRepository.Verify(x => x.Add(It.IsAny<Data.Entity.DocumentBookmark>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Add" method to add the document bookmark record.
        /// Expectation: Add method never call.
        /// </summary>
        [TestMethod]
        public void AddNullTest()
        {
            //Act
            _target.Add(null);

            //Assert
            _mockDocumentBookmarkRepository.Verify(x => x.Add(It.IsAny<Data.Entity.DocumentBookmark>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Delete" method to delete the document bookmark record.
        /// Expectation: Delete method should be call once.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockDocumentBookmarkRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<long>()));
            var bookReadingLock = new RemoveDocumentBookmark
            {
                UserId = 1,
                Id = 297
            };

            //Act
            _target.Delete(bookReadingLock);

            //Assert
            _mockDocumentBookmarkRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Delete" method to delete the specific user document bookmark record.
        /// Expectation: Delete method should be call once.
        /// </summary>
        [TestMethod]
        public void DeleteSpecificUserTest()
        {
            //Arrange
            _mockDocumentBookmarkRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()));

            //Act
            _target.Delete(1, 655656, 1);

            //Assert
            _mockDocumentBookmarkRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "UpdateBookmarkName" method to update the document bookmark name.
        /// Expectation: update method should be call once.
        /// </summary>
        [TestMethod]
        public void UpdateBookmarkNameTest()
        {
            //Arrange
            const int id = 5;
            const string bookmarkName = "Test";
            _mockDocumentBookmarkRepository.Setup(x => x.UpdateBookmarkName(It.IsAny<long>(), It.IsAny<string>()));

            //Act
            _target.UpdateBookmarkName(id, bookmarkName);

            //Assert
            _mockDocumentBookmarkRepository.Verify(x => x.UpdateBookmarkName(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Delete" method to delete the document bookmark record.
        /// Expectation: Delete method never call.
        /// </summary>
        [TestMethod]
        public void DeleteNullTest()
        {
            //Act
            _target.Delete(null);

            //Assert
            _mockDocumentBookmarkRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentBookmarks" method to get the document bookmarks.
        /// Expectation: It should return the document bookmarks.
        /// </summary>
        [TestMethod]
        public void GetDocumentBookmarksTest()
        {
            //Arrange
            _mockDocumentBookmarkRepository.Setup(x => x.GetDocumentBookmarks(It.IsAny<int>(), It.IsAny<int>())).Returns(DocumentBookmarks);
            _mockDocumentInformationProvider.Setup(x => x.GetSourceIdBySource(It.IsAny<string>())).Returns(21721917);

            //Act
            var actual = _target.GetDocumentBookmarks(1, "Huurrechtmemo 2018/2019 - druk: 1 - 2018");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(21721917, actual.ElementAt(0).SourceId);
            Assert.AreEqual("INHOUDSOPGAVE", actual.ElementAt(0).Name);
            Assert.AreEqual(10, actual.ElementAt(0).PageNumber);
            Assert.AreEqual(21721918, actual.ElementAt(1).SourceId);
            Assert.IsNull(actual.ElementAt(1).Name);
            Assert.AreEqual(12, actual.ElementAt(1).PageNumber);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentBookmarks" method to get the document bookmarks.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetDocumentBookmarksWithNullTest()
        {
            //Arrange
            _mockDocumentInformationProvider.Setup(x => x.GetSourceIdBySource(It.IsAny<string>())).Returns(21721917);
            _mockDocumentBookmarkRepository.Setup(x => x.GetDocumentBookmarks(It.IsAny<int>(), It.IsAny<int>())).Returns((ICollection<Data.Entity.DocumentBookmark>)null);

            //Act
            var actual = _target.GetDocumentBookmarks(1, "Huurrechtmemo 2018/2019 - druk: 1 - 2018");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentBookmarks" method to get the document bookmarks with invalid userid.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetDocumentBookmarksWithInvalidUserIdTest()
        {
            //Act
            var actual = _target.GetDocumentBookmarks(0, "Huurrechtmemo 2018/2019 - druk: 1 - 2018");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockDocumentBookmarkRepository.Verify(x => x.GetDocumentBookmarks(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <value>
        /// The document bookmarks.
        /// </value>
        private static ICollection<Data.Entity.DocumentBookmark> DocumentBookmarks => new List<Data.Entity.DocumentBookmark>
        {
            new Data.Entity.DocumentBookmark { Name = "INHOUDSOPGAVE",SourceId = 21721917,PageNumber = 10 },
            new Data.Entity.DocumentBookmark { Name = null,SourceId = 21721918,PageNumber = 12 }
        };

        #endregion
    }
}
