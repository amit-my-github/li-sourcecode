using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;
using LI.Data.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Library credit provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCreditProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCreditProvider _target;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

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
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _target = new LibraryCreditProvider(SubSiteCode.LegalIntelligence, _mockLibraryCreditRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test to get library credits.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void GetLibraryCreditsTest()
        {
            //Arrange
            _mockLibraryCreditRepository.Setup(x => x.GetLibraryCredits(It.IsAny<int>(), It.IsAny<string>())).Returns(LibraryCredits);
            _mockLibraryCreditRepository.Setup(x => x.GetUsedLibraryCredits(It.IsAny<int>(), It.IsAny<string>())).Returns(RemainingLibraryCredits);

            //Act
            var actual = _target.GetLibraryCredits(913, "Ars Aequi");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(LibraryCredits.ElementAt(0).Id, actual.ElementAt(0).Id);
            Assert.AreEqual(LibraryCredits.ElementAt(0).StartDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(LibraryCredits.ElementAt(0).EndDate, actual.ElementAt(0).EndDate);
            Assert.AreEqual(LibraryCredits.ElementAt(0).Amount, actual.ElementAt(0).Amount);
            Assert.AreEqual(LibraryCredits.ElementAt(1).Id, actual.ElementAt(1).Id);
            Assert.AreEqual(LibraryCredits.ElementAt(1).StartDate, actual.ElementAt(1).StartDate);
            Assert.AreEqual(LibraryCredits.ElementAt(1).EndDate, actual.ElementAt(1).EndDate);
            Assert.AreEqual(LibraryCredits.ElementAt(1).Amount, actual.ElementAt(1).Amount);
        }

        /// <summary>
        /// Scenario: Test to get library credits when pass invalid argument.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void GetLibraryCreditsNullTest()
        {
            //Act
            var actual = _target.GetLibraryCredits(1, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockLibraryCreditRepository.Verify(x => x.GetLibraryCredits(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockLibraryCreditRepository.Verify(x => x.GetUsedLibraryCredits(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        private static ICollection<LibraryCredit> LibraryCredits => new List<LibraryCredit>
                {
                    new LibraryCredit
                    {
                        Id = 1,
                        StartDate = new DateTime(2019, 11, 01, 00, 00, 00),
                        EndDate = new DateTime(2019, 11, 10, 00, 00, 00),
                        Amount = 100,
                        IsEnabled = true
                    },
                    new LibraryCredit
                    {
                        Id = 2,
                        StartDate = new DateTime(2019, 11, 01, 00, 00, 00),
                        EndDate = new DateTime(2019, 11, 20, 00, 00, 00),
                        Amount = new decimal(50.50),
                        IsEnabled = true
                    },
                    new LibraryCredit
                    {
                        Id = 3,
                        StartDate = new DateTime(2019, 11, 11, 00, 00, 00),
                        EndDate = new DateTime(2019, 11, 25, 00, 00, 00),
                        Amount = 10,
                        IsEnabled = true
                    }
                };

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static DataSet RemainingLibraryCredits
        {
            get
            {
                var libraryCreditData = new DataSet("LibraryCreditData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var remainingLibraryCredit = new DataTable("LibraryCredit")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                remainingLibraryCredit.Clear();
                remainingLibraryCredit.Columns.Add("Id", typeof(long));
                remainingLibraryCredit.Columns.Add("Amount", typeof(decimal));
                var libraryCreditDataRow = remainingLibraryCredit.NewRow();
                libraryCreditDataRow["Id"] = 1;
                libraryCreditDataRow["Amount"] = 20.00;
                remainingLibraryCredit.Rows.Add(libraryCreditDataRow);
                libraryCreditData.Tables.Add(remainingLibraryCredit);
                return libraryCreditData;
            }
        }

        #endregion
    }
}