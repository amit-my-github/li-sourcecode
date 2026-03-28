using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.IO;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Library book cache manager test class
    /// </summary>
    [TestClass]
    public class LibraryBookCacheManagerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _mockDirectoryWrapper;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock file information wrapper
        /// </summary>
        private Mock<IFileInfoWrapper> _mockFileInfoWrapper;

        /// <summary>
        /// The mock local content provider
        /// </summary>
        private Mock<ILocalContentProvider> _mockLocalContentProvider;

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookCacheManager _target;

        /// <summary>
        /// The file name
        /// </summary>
        private const string FileName = "4105636.xod";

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _mockDirectoryWrapper = new Mock<IDirectoryWrapper>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockFileInfoWrapper = new Mock<IFileInfoWrapper>();
            _mockLocalContentProvider = new Mock<ILocalContentProvider>();
            _target = new LibraryBookCacheManager(subSiteCode, _mockDirectoryWrapper.Object, _mockFileWrapper.Object, _mockFileInfoWrapper.Object, _mockLocalContentProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for clear library book cache.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void ClearLibraryBookCacheTest()
        {
            //Arrange
            const string documentId = "4105636";
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileInfoWrapper.Setup(x => x.Exists(It.IsAny<FileInfo>())).Returns(true);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileInfoWrapper.Setup(x => x.Delete(It.IsAny<FileInfo>()));
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DocumentOpenFileCachePath, It.IsAny<string>(), string.Empty)).Returns("C:\\DigibiebCache");

            //Act
            _target.ClearLibraryBookCache(documentId);

            //Assert
            _mockDirectoryWrapper.Verify(x => x.Exists(It.IsAny<string>()), Times.Exactly(1));
            _mockFileInfoWrapper.Verify(x => x.Exists(It.IsAny<FileInfo>()), Times.Exactly(1));
            _mockFileWrapper.Verify(x => x.Exists(It.IsAny<string>()), Times.Exactly(1));
            _mockFileInfoWrapper.Verify(x => x.Delete(It.IsAny<FileInfo>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for get library book cache folder path.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookCacheFolderPathTest()
        {
            //Arrange
            const string noOfFiles = "1000";
            const string documentId = "4105636";
            var expected = "\\4\\1\\0\\5\\";

            //Act
            var actual = _target.GetLibraryBookCacheFolderPath(noOfFiles, documentId);

            //Assert
            Assert.AreEqual(expected, actual, "Folder path is not equal");
        }

        /// <summary>
        /// Scenario: Test method for delete file.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void DeleteFileTest()
        {
            //Arrange
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileInfoWrapper.Setup(x => x.Delete(It.IsAny<FileInfo>()));

            //Act
            _target.DeleteFile(FileInformation);

            //Assert
            _mockFileWrapper.Verify(x => x.Exists(It.IsAny<string>()), Times.Exactly(1));
            _mockFileInfoWrapper.Verify(x => x.Delete(It.IsAny<FileInfo>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the file information.
        /// </summary>
        /// <value>
        /// The file information.
        /// </value>
        private static FileInfo FileInformation => new FileInfo(FileName);

        #endregion
    }
}
