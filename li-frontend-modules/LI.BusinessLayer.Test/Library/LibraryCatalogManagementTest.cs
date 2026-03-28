using LI.BusinessLayer.Library;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog managementTest
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class LibraryCatalogManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogManagement _target;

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
        /// The mock library catalog law area repository
        /// </summary>
        private Mock<ILibraryCatalogLawAreaRepository> _mockLibraryCatalogLawAreaRepository;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new LibraryCatalogManagement(SubSiteCode.LegalIntelligence, new LibraryCatalogUnitOfWork(_mockLibraryCatalogRepository.Object, _mockLibraryCatalogAuthorRepository.Object, _mockLibraryCatalogInformationRepository.Object, _mockLibraryCatalogLogRepository.Object, _mockAppUserRepository.Object, _mockLibraryCatalogKeywordRepository.Object, _mockLibraryCatalogUrlRepository.Object, _mockLibraryCatalogLawAreaRepository.Object, _mockLibraryCatalogTopicRepository.Object), _mockLog.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test "RemoveCoverImage" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void RemoveCoverImageTest()
        {
            //Arrange
            var request = new RemoveCoverImageRequest { CatalogId = 1, CompanyId = 2 };
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>())).Verifiable();

            //Act
            _target.RemoveCoverImage(request);

            //Assert
            _mockLibraryCatalogRepository.Verify(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test "GetDuplicateBookCodeTest" method.
        /// Expectation: Result should be error and return duplicate book code as expected.
        ///</summary>
        [TestMethod]
        public void GetDuplicateBookCodeTest()
        {
            //Arrange
            var request = new LibraryCatalogBookCodeValidationRequest
            {
                CompanyId = 10,
                LibraryBookCodeInformation = new List<LibraryBookCode>
                {
                    new LibraryBookCode
                    {
                        CatalogInformationId = 1,
                        BookCode = "L1"
                    },
                    new LibraryBookCode
                    {
                        CatalogInformationId = 2,
                        BookCode = "L2"
                    }
                }
            };
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetDuplicateBookCodes(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<long>>())).Returns(new List<string> { "L1", "L2", "L3" });
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogsIds(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<long> { 5, 10 });

            //Act
            var actual = _target.GetDuplicateBookCode(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("L1, L2, L3", string.Join(", ", actual.DuplicateBookCode));
            Assert.AreEqual(ResponseStatus.InError, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "GetDuplicateBookCodeTest" method.
        /// Expectation: Result should be not found status and did not return duplicate book code as expected.
        ///</summary>
        [TestMethod]
        public void GetDuplicateBookCodeNotFoundTest()
        {
            //Arrange
            var request = new LibraryCatalogBookCodeValidationRequest
            {
                CompanyId = 10,
                LibraryBookCodeInformation = new List<LibraryBookCode>
                {
                    new LibraryBookCode
                    {
                        CatalogInformationId = 1,
                        BookCode = "L1"
                    },
                    new LibraryBookCode
                    {
                        CatalogInformationId = 2,
                        BookCode = "L2"
                    }
                }
            };
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetDuplicateBookCodes(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogsIds(It.IsAny<long>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetDuplicateBookCode(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.DuplicateBookCode);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
        }

        #endregion
    }
}