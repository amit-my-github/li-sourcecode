using LI.BusinessLayer.Library;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog excel generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCatalogExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogExcelGenerator _target;

        /// <summary>
        /// The mock library catalog provider
        /// </summary>
        private Mock<ILibraryCatalogProvider> _mockLibraryCatalogProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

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
            _mockLibraryCatalogProvider = new Mock<ILibraryCatalogProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _target = new LibraryCatalogExcelGenerator(SubSiteCode.LegalIntelligence, _mockLibraryCatalogProvider.Object, _mockAppUserRepository.Object, _mockMailManager.Object)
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
        /// Scenario: Test method to test Export method.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var request = new LibraryCatalogExportRequest
            {
                CompanyId = 1,
                UserId = 2
            };
            _mockLibraryCatalogProvider.Setup(x => x.GetLibraryCatalogDetails(It.IsAny<LibraryCatalogExportRequest>())).Returns(LibraryCatalogExportItem);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method to test Export method for null catalog.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportNullableTest()
        {
            //Arrange
            var request = new LibraryCatalogExportRequest
            {
                CompanyId = 1,
                UserId = 2
            };
            _mockLibraryCatalogProvider.Setup(x => x.GetLibraryCatalogDetails(It.IsAny<LibraryCatalogExportRequest>())).Returns(new List<LibraryCatalogExportItem>());
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            
            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserImportNoData, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Export method for null request.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportNullableRequestTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library catalog export item.
        /// </summary>
        /// <value>
        /// The library catalog export item.
        /// </value>
        private static ICollection<LibraryCatalogExportItem> LibraryCatalogExportItem
        {
            get
            {
                return new List<LibraryCatalogExportItem>
                {
                    new LibraryCatalogExportItem
                    {
                        Title = "Test",
                        Publisher = "Kluwer",
                        DocumentType = "Book",
                        Isbn = "1234lk",
                        BookCode = "11",
                        Location = "L1",
                        UserName = "test",
                        Authors = "Test, test",
                        IssueYear = 2019,
                        OtherPublisher = "ABA Publishing",
                        SeriesName = "Test",
                        SeriesNumber = "A123",
                        PlaceCode = "L546",
                        Place = "Amsterdam"
                    }
                };
            }
        }

        #endregion
    }
}

