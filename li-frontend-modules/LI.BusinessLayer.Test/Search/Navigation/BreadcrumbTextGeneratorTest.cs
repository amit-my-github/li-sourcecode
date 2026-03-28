using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Navigation
{
    /// <summary>
    /// Breadcrumb text generator test class
    /// </summary>
    [TestClass]
    public class BreadcrumbTextGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBreadcrumbTextGenerator _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user identifier
        /// </summary>
        private const int UserId = 11109;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new BreadcrumbTextGenerator("LI", _mockAppUserRepository.Object)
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
        /// Scenario: Test method for "GetBreadcrumbText" without filter
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithoutFilterTest()
        {
            //Arrange
            _target.Filters.Clear();

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText"
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie",
                "IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State",
                "Source_HF:0|100_Intern",
                "Source:NJ",
                "Dummy",
                "PublicationYearGroup:2010-heden",
                "Annotated:/*Geannoteerd*/True"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");
            const string expected = "Nederland/Rechtspraak > Cassatie, Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State, Legal Intelligence, NJ, 2010-heden, Geannoteerd";

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with negative filters
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithNegativeFilterTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "-Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie",
                "-IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State",
                "-Source_HF:0|100_Intern",
                "-Source:NJ",
                "-PublicationYearGroup:2010-heden",
                "-Annotated:/*Geannoteerd*/True"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");
            const string expected = "-Nederland/Rechtspraak > Cassatie, -Centrale Nederlandse rechtscolleges > Hoge Raad, -Centrale Nederlandse rechtscolleges > Raad van State, -Legal Intelligence, -NJ, -2010-heden, -Geannoteerd";

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with internal navigation filters
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithInternalNavigationFilterTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "Source_HF:1|100_Intern|250_Bestanden"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");
            const string expected = "Bestanden";

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with Search2_FC filter
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithSearchFcFilterTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "Search2_FC:1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");
            const string expected = "Asser (bzo) 7-XI Pensioen";

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with Search2_FC filter (old format)
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithSearchFcFilterOldFormatTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "Search2_FC:Asser (bzo) 7-XI Pensioen"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");
            const string expected = "Asser (bzo) 7-XI Pensioen";

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with purchased through shop filter
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithPurchasedThroughShopFilterTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "LibraryFilter:PURCHASED_THROUGH_SHOP"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Purchased via shop", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with recently added filter
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithRecentlyAddedFilterTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "RecentlyAdded:RAWB$$RAMB"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Last week (7 days), Last month (30 days)", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumbText" with recently published filter
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTextWithRecentlyPublishedFilterTest()
        {
            //Arrange
            _target.Filters.Clear();
            _target.Filters.AddRange(new List<string>
            {
                "RecentlyAdded:RPWB$$RPMB"
            });
            _target.UserId = UserId;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Legal Intelligence");

            //Act
            var actual = _target.GetBreadcrumbText();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Last week (7 days), Last month (30 days)", actual);
        }

        #endregion
    }
}
