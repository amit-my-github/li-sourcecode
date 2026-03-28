using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Book purchase questionnaire management test class
    /// </summary>
    [TestClass]
    public class BookPurchaseQuestionnaireManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookPurchaseQuestionnaireManagement _target;

        /// <summary>
        /// The mock bookshop book purchase questionnaire repository
        /// </summary>
        private Mock<IBookshopBookPurchaseQuestionnaireRepository> _mockBookshopBookPurchaseQuestionnaireRepository;

        /// <summary>
        /// The mock bookshop book metadata provider
        /// </summary>
        private Mock<IBookMetadataProvider> _mockBookMetadataProvider;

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
            _mockBookshopBookPurchaseQuestionnaireRepository = new Mock<IBookshopBookPurchaseQuestionnaireRepository>();
            _mockBookMetadataProvider = new Mock<IBookMetadataProvider>();
            _target = new BookPurchaseQuestionnaireManagement(SubSiteCode.LegalIntelligence, _mockBookshopBookPurchaseQuestionnaireRepository.Object, _mockBookMetadataProvider.Object)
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
        /// Scenario: Test Save method with null request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveWithNullTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Save method with book information not available.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveWithoutBookInformationTest()
        {
            //Arrange
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(new List<BasketProductMetadata>());

            //Act
            var actual = _target.Save(BookshopBookPurchaseQuestionnaireRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Save method without request data.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveWithoutRequestDataTest()
        {
            //Arrange
            var request = new BookshopBookPurchaseQuestionnaireRequest { UserId = 1, Isbn = "9789013127706", };
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(BookMetaData);

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Save method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(BookMetaData);
            _mockBookshopBookPurchaseQuestionnaireRepository.Setup(x => x.Save(It.IsAny<List<BookshopBookPurchaseQuestionnaire>>())).Verifiable();

            //Act
            var actual = _target.Save(BookshopBookPurchaseQuestionnaireRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Status are equal");
        }        

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the book meta data.
        /// </summary>
        /// <value>
        /// The book meta data.
        /// </value>
        private static ICollection<BasketProductMetadata> BookMetaData
        {
            get
            {
                return new List<BasketProductMetadata>
                {
                    new BasketProductMetadata
                    {
                        PrimaryTitle = "De meerwaarde van meervoud - druk: 1 - 2020", Publisher = "Wolters Kluwer"
                    }
                };
            }            
        }

        /// <summary>
        /// Gets the bookshop book purchase questionnaire request.
        /// </summary>
        /// <value>
        /// The bookshop book purchase questionnaire request.
        /// </value>
        private static BookshopBookPurchaseQuestionnaireRequest BookshopBookPurchaseQuestionnaireRequest
        {
            get
            {
                var bookshopBookPurchaseQuestionnaireRequest = new BookshopBookPurchaseQuestionnaireRequest
                {
                    UserId = 1,
                    Isbn = "9789013127706",
                    Subject = "test",
                    NumberOfStudents = 100,
                    StartDate = new DateTime(2025, 09, 09)
                };
                bookshopBookPurchaseQuestionnaireRequest.Reasons.AddRange(new List<string> { BookPurchaseQuestionnaire.RequestReasonUserCopy });
                bookshopBookPurchaseQuestionnaireRequest.StudyYears.AddRange(new List<string> { BookPurchaseQuestionnaire.StudyYearBachelor1, BookPurchaseQuestionnaire.StudyYearMaster1 });
                bookshopBookPurchaseQuestionnaireRequest.Semesters.AddRange(new List<string> { BookPurchaseQuestionnaire.ForSemester1 });
                return bookshopBookPurchaseQuestionnaireRequest;
            }
        }

        #endregion
    }
}
