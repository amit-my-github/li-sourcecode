using LI.BusinessLayer.Content;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Internal content provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class InternalContentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalContentProvider _target;

        /// <summary>
        /// The mock internal content repository
        /// </summary>
        private Mock<IInternalContentRepository> _mockInternalContentRepository;

        /// <summary>
        /// The mock internal content author repository
        /// </summary>
        private Mock<IInternalContentAuthorRepository> _mockInternalContentAuthorRepository;

        /// <summary>
        /// The mock internal content keyword repository
        /// </summary>
        private Mock<IInternalContentKeywordRepository> _mockInternalContentKeywordRepository;

        /// <summary>
        /// The mock internal content law area repository
        /// </summary>
        private Mock<IInternalContentLawAreaRepository> _mockInternalContentLawAreaRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockInternalContentRepository = new Mock<IInternalContentRepository>();
            _mockInternalContentAuthorRepository = new Mock<IInternalContentAuthorRepository>();
            _mockInternalContentKeywordRepository = new Mock<IInternalContentKeywordRepository>();
            _mockInternalContentLawAreaRepository = new Mock<IInternalContentLawAreaRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            var internalContentUnitOfWork = new InternalContentUnitOfWork(_mockInternalContentRepository.Object, _mockInternalContentAuthorRepository.Object, _mockInternalContentKeywordRepository.Object, _mockInternalContentLawAreaRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object);
            _target = new InternalContentProvider(SubSiteCode.DefaultSubSiteCode, internalContentUnitOfWork)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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

        #region Test Methods

        /// <summary>
        /// Scenario: Get internal content information
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetInternalContentTest()
        {
            //Arrange
            var request = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            _mockInternalContentRepository.Setup(x => x.GetInternalContent(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(GetInternalContent());
            _mockInternalContentAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(GetInternalContentAuthors());
            _mockInternalContentLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(GetInternalContentLawAreas());
            _mockInternalContentKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(GetInternalContentKeywords());

            //Act
            var actual = _target.GetInternalContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual(3, actual.Authors.Count);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(3, actual.Keywords.Count);
            Assert.AreEqual(InternalContentVersion.Version2, actual.Version);
        }

        /// <summary>
        /// Scenario: Get old internal content information
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Data.Entity.InternalContent.set_Text(System.String)")]
        [TestMethod]
        public void GetOldInternalContentTest()
        {
            //Arrange
            var request = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            _mockInternalContentRepository.Setup(x => x.GetInternalContent(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new InternalContent { Id = 2, Title = "Old internal content", DocumentId = "5526423", Version = InternalContentVersion.Version1, Text = "Old internal content" });
            
            //Act
            var actual = _target.GetInternalContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Id);
            Assert.AreEqual(0, actual.Authors.Count);
            Assert.AreEqual(0, actual.LawAreas.Count);
            Assert.AreEqual(0, actual.Keywords.Count);
            Assert.AreEqual("Old internal content", actual.Title);
            Assert.AreEqual("Old internal content", actual.Text);
            Assert.AreEqual("5526423", actual.DocumentId);
            Assert.AreEqual(InternalContentVersion.Version1, actual.Version);            
        }

        /// <summary>
        /// Scenario: Get internal content information with invalid company identifier
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetInternalContentWithInvalidRequestTest()
        {
            //Arrange
            var request = new InternalContentRequest
            {
                InternalContentId = 0,
                CompanyId = 729,
            };

            //Act
            var actual = _target.GetInternalContent(request);

            //Assert
            Assert.IsNull(actual);            
        }

        /// <summary>
        /// Scenario: Get internal content document count
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetInternalContentDocumentCountTest()
        {
            //Arrange
            var documentIds = new[] { "9582614", "9583396", "9590192" };
            _mockInternalContentRepository.Setup(x => x.GetInternalContentDocumentCount(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(3);

            //Act
            var actual = _target.GetInternalContentDocumentCount(documentIds, 729);

            //Assert
            Assert.AreEqual(3, actual);
        }

        /// <summary>
        /// Scenario: Get internal content document count when company identifier invalid
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetInternalContentDocumentCountWithInvalidRequestTest()
        {
            //Arrange
            var documentIds = new[] { "9582614", "9583396", "9590192" };
            _mockInternalContentRepository.Setup(x => x.GetInternalContentDocumentCount(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(3);

            //Act
            var actual = _target.GetInternalContentDocumentCount(documentIds, 0);

            //Assert
            Assert.AreEqual(0, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <returns>Return internal content information</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Data.Entity.InternalContent.set_Text(System.String)")]
        private static InternalContent GetInternalContent()
        {
            return new InternalContent
            {
                Id = 1,
                CompanyId = 729,
                UploadedByUserId = 114907,
                UniqueId = "8b9b9d5b-dab2-49b6-bd4e-3010415ec273",
                DocumentId = "9589590",
                Title = "Internal content title",
                DocumentType = "Vaan",
                Topic = "Algemeen",
                PublicationDate = new DateTime(2023,03,31),
                EnactmentDate = new DateTime(2023,03,31),
                Language = "Dutch",
                Text = "<strong>Internal Content</strong><p>This is internal content text</p>This is dutch version of internal content",
                RelationType = DocumentRelation.Ecli,
                SearchNumber = "ECLI:NL:HR:2022:349",
                Institution = "Hoge Raad",
                IsOpenInViewer = true,
                UploadedFileName = "internal-content-attachment.pdf",
                IsFileUploaded = true,
                IsUploadedToBackEnd = true,
                MarkDeleted = false,
                DateCreated = new DateTime(2023,04,01),
                Version = InternalContentVersion.Version2
            };
        }

        /// <summary>
        /// Gets the internal content author list.
        /// </summary>
        /// <returns>
        /// Returns internal content authors
        /// </returns>
        private static ICollection<InternalContentAuthor> GetInternalContentAuthors()
        {
            var authors = new List<InternalContentAuthor>()
            {
                new InternalContentAuthor{Id = 1, Author = "Adam, A."},
                new InternalContentAuthor{Id = 2, Author = "Baak ter, M.H.J.M."},
                new InternalContentAuthor{Id = 3, Author = "Caanen, J.C."}
            };
            return authors;
        }

        /// <summary>
        /// Gets the internal content law areas.
        /// </summary>
        /// <returns>
        /// Returns internal content law areas
        /// </returns>
        private static ICollection<InternalContentLawArea> GetInternalContentLawAreas()
        {
            var lawAreas = new List<InternalContentLawArea>()
            {
                new InternalContentLawArea{Id = 1, LawArea = "Algemeen"},
                new InternalContentLawArea{Id = 2, LawArea = "Bank- en effectenrecht"},
                new InternalContentLawArea{Id = 3, LawArea = "Gezondheidsrecht"}
            };
            return lawAreas;
        }

        /// <summary>
        /// Gets or sets the get internal content keywords.
        /// </summary>
        /// <value>
        /// The get internal content keywords.
        /// </value>
        private static ICollection<InternalContentKeyword> GetInternalContentKeywords()
        {
            var keywords = new List<InternalContentKeyword>
            {
                new InternalContentKeyword{Id = 1, Keyword = "Arbeids"},
                new InternalContentKeyword{Id = 2, Keyword = "Sociaal"},
                new InternalContentKeyword{Id = 3, Keyword = "Recht"},
            };
            return keywords;
        }

        #endregion

    }
}
