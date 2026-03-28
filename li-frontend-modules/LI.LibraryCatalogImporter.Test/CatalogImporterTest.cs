using LI.BusinessLayer.Library;
using LI.Core.Common.Constants;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Parser.Data;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using LibraryCatalogInformation = LI.LibraryCatalogImporter.Parser.Data.LibraryCatalogInformation;
using LibraryCatalogUrl = LI.LibraryCatalogImporter.Parser.Data.LibraryCatalogUrl;

namespace LI.LibraryCatalogImporter.Test
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class CatalogImporterTest
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private CatalogImporter _target;

        /// <summary>
        /// The library catalog management
        /// </summary>
        private Mock<ILibraryCatalogManager> _libraryCatalogManager;

        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger;

        /// <summary>
        /// The library catalog provider
        /// </summary>
        private Mock<ILibraryCatalogProvider> _libraryCatalogProvider;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private Mock<IFileWrapper> _fileWrapper;

        /// <summary>
        /// The application setting wrapper
        /// </summary>
        private Mock<IAppSettingManager> _appSettingManager;

        /// <summary>
        /// The file uploader
        /// </summary>
        private Mock<IFileUploader> _fileUploader;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _libraryCatalogManager = new Mock<ILibraryCatalogManager>();
            _logger = new Mock<ILogger>();
            _libraryCatalogProvider = new Mock<ILibraryCatalogProvider>();
            _directoryWrapper = new Mock<IDirectoryWrapper>();
            _fileWrapper = new Mock<IFileWrapper>();
            _appSettingManager = new Mock<IAppSettingManager>();
            _fileUploader = new Mock<IFileUploader>();
            _target = new CatalogImporter(_libraryCatalogManager.Object, _logger.Object, _libraryCatalogProvider.Object, _directoryWrapper.Object, _fileWrapper.Object, _appSettingManager.Object, _fileUploader.Object);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method is verifying saving of catalog information into db. 
        /// Expectation: Expected result should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ImportDataTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            var pdfLookupPath = string.Empty;
            const string importType = ParseType.BibisAkd;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested",
                    Isbn = "978908722629",
                    LawAreas = { "Belastingrecht", "Arbeidsrecht" },
                    Topics = { "Topic1", "Topic2"},
                    Annotation = "Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Title-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Returns(new LibraryCatalogSaveResponse
            {
                Status = ResponseStatus.Success,
                CatalogId = 1,
                AccessCode = "xyz",
                DocumentUrl = "https://www.lipsum.com/",
                DocumentId = "3928787"
            });
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Returns(new[] { "978908722629.JPG" });
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageUpload\\");
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageLookup\\");

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-AKD.xlsx", pdfLookupPath, importType);

            //Assert
            _libraryCatalogManager.Verify(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying saving of catalog information when ISBN value has some illegal character(s) which should not allow to lookup inside directory with file name, Hence tool discard such character and try to lookup at location for cover image but could not found and log warning message. 
        /// Expectation: Expected result should be successful without catalog cover image.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ImportDataWhenIsbnHasIllegalCharactersWhichUsedForCoverImageLookupTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            var actualFileNameForCoverImageLookup = "";
            var pdfLookupPath = string.Empty;
            const string importType = ParseType.BibisAkd;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested",
                    Isbn = "ISBN/08722629",
                    Document = "Inhoud E-2019-01.pdf"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Title-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Returns(new LibraryCatalogSaveResponse
            {
                Status = ResponseStatus.Success,
                CatalogId = 1,
                AccessCode = "xyz",
                DocumentUrl = "https://www.lipsum.com/",
                DocumentId = "3928787"
            });
            _directoryWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(true);
            _directoryWrapper.Setup(x => x.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Callback((string path, string searchPattern) => { actualFileNameForCoverImageLookup = searchPattern; }).Returns(new string[] { });
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageUpload\\");
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageLookup\\");

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-AKD.xlsx", pdfLookupPath, importType);

            //Assert
            Assert.AreEqual("ISBN08722629*.*", actualFileNameForCoverImageLookup);
            _libraryCatalogManager.Verify(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
            _fileWrapper.Verify(x => x.Copy(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _logger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method is verifying updating of catalog information into db. 
        /// Expectation: Expected result should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDataUpdateCatalogTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            var pdfLookupPath = string.Empty;
            const string importType = ParseType.BibisAkd;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Ttile-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Returns(new LibraryCatalogSaveResponse
            {
                Status = ResponseStatus.Success,
                CatalogId = 1,
                AccessCode = "xyz",
                DocumentUrl = "https://www.lipsum.com/",
                DocumentId = "3928787"
            });

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-AKD.xlsx", pdfLookupPath, importType);

            //Assert
            _libraryCatalogManager.Verify(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying saving of catalog information into db. 
        /// Expectation: Expected result should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDataExceptionHandlingTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            var pdfLookupPath = string.Empty;
            const string importType = ParseType.BibisAkd;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Ttile-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Throws(new Exception());

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-AKD.xlsx", pdfLookupPath, importType);

            //Assert
            _libraryCatalogManager.Verify(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Test method is verifying updating of catalog information into db. 
        /// Expectation: Expected result should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateLibraryCatalogTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            var pdfLookupPath = string.Empty;
            const string importType = ParseType.BibisAkd;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested",
                    Isbn = "978908722629",
                    CoverImageFile ="9789027142818.jpg"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Title-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Returns(new LibraryCatalogSaveResponse
            {
                Status = ResponseStatus.Success,
                CatalogId = 1,
                AccessCode = "xyz",
                DocumentUrl = "https://www.lipsum.com/",
                DocumentId = "3928787"
            });
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(true);
            _directoryWrapper.Setup(x => x.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Returns(new[] { "978908722629.JPG" });
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageUpload\\");
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageLookup\\");
            _libraryCatalogProvider.Setup(x => x.GetLibraryCatalog(It.IsAny<LibraryCatalogExistingRequest>())).Returns(new LibraryCatalogDetail { Id = 1, DocumentId = "2674740", UniqueId = "d640a60b-beeb-48a8-ad4a-638ccd505ea4", CoverImageFile = "d640a60b-beeb-48a8-ad4a-638ccd505ea4.JPG" });
            _fileWrapper.Setup(x => x.Copy(It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _fileWrapper.Setup(x => x.Delete(It.IsAny<string>())).Verifiable();

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-AKD.xlsx", pdfLookupPath, importType);

            //Assert
            _fileWrapper.Verify(x => x.Copy(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _fileWrapper.Verify(x => x.Delete(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test Import method for bibis van traa. 
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ImportDataForBibisVanTraaTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            const string importType = ParseType.BibisVanTraa;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested",
                    Isbn = "978908722629",
                    LawAreas = { "Belastingrecht", "Arbeidsrecht" },
                    Topics = { "Topic1", "Topic2"},
                    Annotation = "Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950",
                    Document = "Inhoud E-2019-01.pdf"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Title-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Returns(new LibraryCatalogSaveResponse
            {
                Status = ResponseStatus.Success,
                CatalogId = 1,
                AccessCode = "xyz",
                DocumentUrl = "https://www.lipsum.com/",
                DocumentId = "3928787"
            });
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Returns(new[] { "3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" });
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageUpload\\");
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageLookup\\");
            _fileUploader.Setup(x => x.Upload(It.IsAny<FileUploadRequest>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf");

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-VANTRAA.xlsx", pdfLookupPath, importType);

            //Assert
            _libraryCatalogManager.Verify(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
            _libraryCatalogManager.Verify(x => x.SaveLibraryCatalogInformation(It.IsAny<LibraryCatalogInformationSaveRequest>()), Times.Once);
            _fileUploader.Verify(x => x.Upload(It.IsAny<FileUploadRequest>()), Times.Once);
            _libraryCatalogManager.Verify(x => x.RemoveFile(It.IsAny<RemoveFileRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to test Import method for bibis van traa when it throws exception while uploading file. 
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void FileUploadExceptionTest()
        {
            //Arrange 
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            const string importType = ParseType.BibisVanTraa;
            var libraryCatalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Authors = { "aut-1", "aut-2" },
                    Keywords = { "key-1", "key-2" },
                    Summary = "Tested",
                    Isbn = "978908722629",
                    LawAreas = { "Belastingrecht", "Arbeidsrecht" },
                    Topics = { "Topic1", "Topic2"},
                    Annotation = "Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950",
                    Document = "Inhoud E-2019-01.pdf"
                }
            };
            libraryCatalog[0].Urls.Add(new LibraryCatalogUrl
            {
                Title = "Title-1",
                Url = "https://local-web.legalintelligence.com/personalhome"
            });
            libraryCatalog[0].BookLocations.Add(new LibraryCatalogInformation
            {
                Location = "x",
                PlaceCode = "p",
                BookCode = "b",
                Material = "m"
            });
            _libraryCatalogManager.Setup(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>())).Returns(new LibraryCatalogSaveResponse
            {
                Status = ResponseStatus.Success,
                CatalogId = 1,
                AccessCode = "xyz",
                DocumentUrl = "https://www.lipsum.com/",
                DocumentId = "3928787"
            });
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Returns(new[] { "d640a60b-beeb-48a8-ad4a-638ccd505ea4.pdf" });
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageUpload\\");
            _appSettingManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>())).Returns("D:\\Temp\\LibraryCatalogCoverImageLookup\\");
            _fileUploader.Setup(x => x.Upload(It.IsAny<FileUploadRequest>())).Throws(new AggregateException());
            _libraryCatalogProvider.Setup(x => x.GetLibraryCatalog(It.IsAny<LibraryCatalogExistingRequest>())).Returns(new LibraryCatalogDetail { Id = 1, DocumentId = "3928787", UniqueId = "d640a60b-beeb-48a8-ad4a-638ccd505ea4", CoverImageFile = "d640a60b-beeb-48a8-ad4a-638ccd505ea4.JPG", FileLocation = "d640a60b-beeb-48a8-ad4a-638ccd505ea4.pdf" });
            _libraryCatalogManager.Setup(x => x.RemoveFile(It.IsAny<RemoveFileRequest>())).Returns(false);

            //Act
            _target.Import(libraryCatalog, imageLookupPath, "Final-BIBIS-VANTRAA.xlsx", pdfLookupPath, importType);

            //Assert
            _libraryCatalogManager.Verify(x => x.Save(It.IsAny<LibraryCatalogSaveRequest>()), Times.Never);
            _libraryCatalogManager.Verify(x => x.SaveLibraryCatalogInformation(It.IsAny<LibraryCatalogInformationSaveRequest>()), Times.Never);
            _fileUploader.Verify(x => x.Upload(It.IsAny<FileUploadRequest>()), Times.Once);
            _libraryCatalogManager.Verify(x => x.RemoveFile(It.IsAny<RemoveFileRequest>()), Times.Once);
        }

        #endregion
    }
}
