using LI.BusinessLayer.Library;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library Catalog Checking Checkout Management Test
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    [System.Runtime.InteropServices.Guid("A4457823-9246-4893-95CC-6F54AFAA8036")]
    public class LibraryCatalogCheckInCheckoutManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogCheckInCheckoutManagement _target;

        /// <summary>
        /// The mock library catalog repository
        /// </summary>
        private Mock<ILibraryCatalogRepository> _mockLibraryCatalogRepository;

        /// <summary>
        /// The mock library catalog author repository
        /// </summary>
        private Mock<ILibraryCatalogAuthorRepository> _mockLibraryCatalogAuthorRepository;

        /// <summary>
        /// The mock library catalog information repository
        /// </summary>
        private Mock<ILibraryCatalogInformationRepository> _mockLibraryCatalogInformationRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock library catalog log repository
        /// </summary>
        private Mock<ILibraryCatalogLogRepository> _mockLibraryCatalogLogRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock library catalog keyword repository
        /// </summary>
        private Mock<ILibraryCatalogKeywordRepository> _mockLibraryCatalogKeywordRepository;

        /// <summary>
        /// The mock library catalog URL repository
        /// </summary>
        private Mock<ILibraryCatalogUrlRepository> _mockLibraryCatalogUrlRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock library catalog law area repository
        /// </summary>
        private Mock<ILibraryCatalogLawAreaRepository> _mockLibraryCatalogLawAreaRepository;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockLibraryCatalogInformationRepository = new Mock<ILibraryCatalogInformationRepository>();
            _mockLibraryCatalogRepository = new Mock<ILibraryCatalogRepository>();
            _mockLibraryCatalogLogRepository = new Mock<ILibraryCatalogLogRepository>();
            _mockLibraryCatalogAuthorRepository = new Mock<ILibraryCatalogAuthorRepository>();
            _mockLibraryCatalogInformationRepository = new Mock<ILibraryCatalogInformationRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockLibraryCatalogKeywordRepository = new Mock<ILibraryCatalogKeywordRepository>();
            _mockLibraryCatalogUrlRepository = new Mock<ILibraryCatalogUrlRepository>();
            _mockLibraryCatalogLawAreaRepository = new Mock<ILibraryCatalogLawAreaRepository>();
            _mockLog = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _target = new LibraryCatalogCheckInCheckoutManagement(SubSiteCode.LegalIntelligence, new LibraryCatalogUnitOfWork(_mockLibraryCatalogRepository.Object, _mockLibraryCatalogAuthorRepository.Object, _mockLibraryCatalogInformationRepository.Object, _mockLibraryCatalogLogRepository.Object, _mockAppUserRepository.Object, _mockLibraryCatalogKeywordRepository.Object, _mockLibraryCatalogUrlRepository.Object, _mockLibraryCatalogLawAreaRepository.Object, _mockLibraryCatalogTopicRepository.Object), _mockLog.Object, _mockSubSiteInformation.Object)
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

        #region Methods

        /// <summary>
        /// Scenario: Test the get check out document Id.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1306:SetLocaleForDataTypes")]
        [TestMethod]
        public void GetCheckoutDocumentIdTest()
        {
            //Arrange
            var catalog = new DataSet("CatalogTable");
            var catalogTable = new DataTable("Catalog");
            catalogTable.Columns.Add("DocumentId");
            catalogTable.Rows.Add("56353232");
            catalog.Tables.Add(catalogTable);
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>())).Returns(catalog);

            //Act
            var actual = _target.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test the get check out null document Id.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetCheckoutDocumentIdNullTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>()));

            //Act
            var actual = _target.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test the get checkIn document Id.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetCheckInDocumentIdTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckInDocumentIds(It.IsAny<int>(), It.IsAny<bool>())).Returns(new List<string> { "12359689", "1232689" });

            //Act
            var actual = _target.GetCheckInDocumentIds(It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test the get checkIn null document Id.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetCheckInDocumentIdNullTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckInDocumentIds(It.IsAny<int>(), It.IsAny<bool>()));

            //Act
            var actual = _target.GetCheckInDocumentIds(It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test the not access api while check in check out.
        /// Expectation: Result should not null and return checkout no access status.
        /// </summary>
        [TestMethod]
        public void CatalogBookNotAccessNullTest()
        {
            //Act
            var actual = _target.UpdateBorrowStatus(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the not access api while check in check out.
        /// Expectation: Result should not null and return invalid status.
        /// </summary>
        [TestMethod]
        public void CatalogBookNotAccessTest()
        {
            //Arrange
            var request = new LibraryCatalogBorrowRequest { Id = 0, DocumentId = "5659683", UserId = 1105657, CompanyId = 2, Action = LibraryCatalogBorrowAction.Checkout };

            //Act
            var actual = _target.UpdateBorrowStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the get check out book.
        /// Expectation: Result should not null and return checkout status.
        /// </summary>
        [TestMethod]
        public void CatalogBookCheckoutTest()
        {
            //Arrange
            var request = new LibraryCatalogBorrowRequest { Id = 1, DocumentId = "5659683", UserId = 1105657, CompanyId = 2, Action = LibraryCatalogBorrowAction.Checkout };
            _mockLibraryCatalogInformationRepository.Setup(x => x.IsCheckIn(It.IsAny<long>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetCatalogInformationById(It.IsAny<long>())).Returns(new LibraryCatalogInformationDTO { Id = 12, BorrowedOn = DateTime.Now });

            //Act
            var actual = _target.UpdateBorrowStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsBorrow);
        }

        /// <summary>
        /// Scenario: Test the get check out book.
        /// Expectation: Result should not null and return checkout status.
        /// </summary>
        [TestMethod]
        public void AdminCheckInLibraryCatalogBookTest()
        {
            //Arrange
            var request = new LibraryCatalogBorrowRequest { Id = 1, DocumentId = "5659683", UserId = 1105657, CompanyId = 2, Action = LibraryCatalogBorrowAction.Checkout };
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetLibraryCatalogById(It.IsAny<long>())).Returns(new LibraryCatalogDTO { Id = 12, DocumentId = "1556656", CompanyId = 2 });
            _mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLibraryCatalogInformationRepository.Setup(x => x.UpdateBorrowStatus(It.IsAny<long>(), It.IsAny<int?>())).Verifiable();

            //Act
            _target.UpdateBorrowStatus(request.Id, request.UserId);

            // Assert
            _mockLibraryCatalogInformationRepository.Verify(x => x.UpdateBorrowStatus(It.IsAny<long>(), It.IsAny<int?>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the get check in book.
        /// Expectation: Result should not null and return check in status.
        /// </summary>
        [TestMethod]
        public void CatalogBookCheckInTest()
        {
            //Arrange
            var request = new LibraryCatalogBorrowRequest { Id = 1, DocumentId = "5659683", UserId = 1105657, CompanyId = 2, Action = LibraryCatalogBorrowAction.CheckIn };
            _mockLibraryCatalogInformationRepository.Setup(x => x.IsCheckout(It.IsAny<long>(), It.IsAny<int>())).Returns(true);
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetCatalogInformationById(It.IsAny<long>())).Returns(new LibraryCatalogInformationDTO { Id = 12, BorrowedOn = DateTime.Now });
            _mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);

            //Act
            var actual = _target.UpdateBorrowStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsBorrow);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the check out not available book.
        /// Expectation: Result should not null and return not available in status.
        /// </summary>
        [TestMethod]
        public void CatalogBookAlreadyCheckoutOtherUserTest()
        {
            //Arrange
            var request = new LibraryCatalogBorrowRequest { Id = 1, DocumentId = "5659683", UserId = 1105657, CompanyId = 2, Action = LibraryCatalogBorrowAction.Checkout };
            _mockLibraryCatalogInformationRepository.Setup(x => x.IsCheckIn(It.IsAny<long>())).Returns(false);
            _mockLibraryCatalogInformationRepository.Setup(x => x.IsCheckout(It.IsAny<long>(), It.IsAny<int>())).Returns(false);
            _mockLibraryCatalogInformationRepository.Setup(x => x.BookIsTakenCurrentUser(It.IsAny<long>(), It.IsAny<int>())).Returns(true);
            _mockLibraryCatalogInformationRepository.Setup(x => x.IsCheckoutBook(It.IsAny<long>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            //Act
            var actual = _target.UpdateBorrowStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "CheckoutTest" method.
        /// Expectation: Result should verified enter data.
        ///</summary>
        [TestMethod]
        public void CheckoutTest()
        {
            var data = new LibraryCatalogCheckInCheckoutRequest { UserId = 1, Action = LibraryCatalogBorrowAction.Checkout, LibraryCatalogInformationId = 3 };
            _mockLibraryCatalogInformationRepository.Setup(x => x.UpdateBorrowStatus(It.IsAny<long>(), It.IsAny<int>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetLibraryCatalogById(It.IsAny<long>())).Returns(new LibraryCatalogDTO { Id = 12, DocumentId = "1556656", CompanyId = 2 });
            _mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);

            //Act
            _target.CheckInCheckout(data);

            //Assert
            _mockLibraryCatalogInformationRepository.Setup(x => x.UpdateBorrowStatus(It.IsAny<long>(), It.IsAny<int>())).Verifiable();
        }

        /// <summary>
        /// Scenario: Test "CheckInTest" method.
        /// Expectation: Result should verified enter data.
        ///</summary>
        [TestMethod]
        public void CheckInTest()
        {
            var data = new LibraryCatalogCheckInCheckoutRequest { UserId = 1, Action = LibraryCatalogBorrowAction.CheckIn, LibraryCatalogInformationId = 3 };
            _mockLibraryCatalogInformationRepository.Setup(x => x.UpdateBorrowStatus(It.IsAny<long>(), null));
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetLibraryCatalogById(It.IsAny<long>())).Returns(new LibraryCatalogDTO { Id = 12, DocumentId = "1556656", CompanyId = 2 });
            _mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);

            //Act
            _target.CheckInCheckout(data);

            //Assert
            _mockLibraryCatalogInformationRepository.Setup(x => x.UpdateBorrowStatus(It.IsAny<long>(), null)).Verifiable();
        }

        /// <summary>
        /// Scenario: Test "GetCheckoutId" method.
        /// Expectation: Result should verified enter data.
        ///</summary>
        [TestMethod]
        public void GetCheckoutIdTest()
        {
            //Arrange
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetCheckoutId(It.IsAny<long>())).Returns(5);

            //Act
            var actual = _target.GetCheckoutId(It.IsAny<long>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual);
        }

        /// <summary>
        /// Scenario: Test "GetCheckoutDocumentId" method when exclude depot catalog material.
        /// Expectation: Result should document ids whose depot value is false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1306:SetLocaleForDataTypes")]
        [TestMethod]
        public void GetCheckoutDocumentIdForExcludeDepotCatalogMaterialTest()
        {
            //Arrange
            var catalog = new DataSet("CatalogTable");
            var catalogTable = new DataTable("Catalog");
            catalogTable.Columns.Add("DocumentId");
            catalogTable.Rows.Add("56353232");
            catalog.Tables.Add(catalogTable);
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>())).Returns(catalog);

            //Act
            var actual = _target.GetCheckoutDocumentIds(1, true);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetCheckoutDocumentId" method when not to exclude depot catalog material.
        /// Expectation: Result should document ids whose depot value is false/true both.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1306:SetLocaleForDataTypes")]
        [TestMethod]
        public void GetCheckoutDocumentIdForNotExcludeDepotCatalogMaterialTest()
        {
            //Arrange
            var catalog = new DataSet("CatalogTable");
            var catalogTable = new DataTable("Catalog");
            catalogTable.Columns.Add("DocumentId");
            catalogTable.Rows.Add("56353232");
            catalog.Tables.Add(catalogTable);
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>())).Returns(catalog);

            //Act
            var actual = _target.GetCheckoutDocumentIds(1, false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetCheckinDocumentId" method when not to exclude depot catalog material.
        /// Expectation: Result should document ids whose depot value is false/true both.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Checkin")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1306:SetLocaleForDataTypes")]
        [TestMethod]
        public void GetCheckinDocumentIdForNotExcludeDepotCatalogMaterialTest()
        {
            //Arrange
            var catalog = new DataSet("CatalogTable");
            var catalogTable = new DataTable("Catalog");
            catalogTable.Columns.Add("DocumentId");
            catalogTable.Rows.Add("56353232");
            catalog.Tables.Add(catalogTable);
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>())).Returns(catalog);

            //Act
            var actual = _target.GetCheckoutDocumentIds(1, false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetCheckinDocumentId" method when exclude depot catalog material.
        /// Expectation: Result should document ids whose depot value is false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Checkin")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1306:SetLocaleForDataTypes")]
        [TestMethod]
        public void GetCheckinDocumentIdForExcludeDepotCatalogMaterialTest()
        {
            //Arrange
            var catalog = new DataSet("CatalogTable");
            var catalogTable = new DataTable("Catalog");
            catalogTable.Columns.Add("DocumentId");
            catalogTable.Rows.Add("56353232");
            catalog.Tables.Add(catalogTable);
            _mockLibraryCatalogRepository.Setup(x => x.GetCheckoutDocumentIds(It.IsAny<int>(), It.IsAny<bool>())).Returns(catalog);

            //Act
            var actual = _target.GetCheckoutDocumentIds(1, true);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// The expected publisher name
        /// </summary>
        public const string ExpectedPublisherName = "testPublisher";

        /// <summary>
        /// The expected author name
        /// </summary>
        public const string ExpectedAuthorName = "testAuthor";

        /// <summary>
        /// The expected isbn number
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public const string ExpectedIsbnNumber = "256624145454";

        /// <summary>
        /// Gets the library catalog data.
        /// </summary>
        /// <returns>
        /// Return library data.
        /// </returns>
        public static LibraryCatalogDTO GetLibraryCatalogDetails => new LibraryCatalogDTO
        {
            Id = 1,
            Publisher = "testPublisher",
            Isbn = "256624145454"
        };

        /// <summary>
        /// Gets the site information dto.
        /// </summary>
        /// <value>
        /// The site information dto.
        /// </value>
        private static SiteInformationDTO SiteInformationDto
        {
            get
            {
                var siteInformationDto = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    IsDefault = true
                };
                return siteInformationDto;
            }
        }

    }

    #endregion
}