using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Digibieb;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Book contract report generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BookContractReportGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookContractReportGenerator _target;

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
            _target = new BookContractReportGenerator(SubSiteCode.DefaultSubSiteCode)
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
        /// Scenario: Test method to get byte for send email.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetReportFileTest()
        {
            //Act
            var actual = _target.GetReportFile(BookContractData, "Test");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the book contract data.
        /// </summary>
        /// <value>
        /// The book contract data.
        /// </value>
        private static ICollection<BookContractDocument> BookContractData => new List<BookContractDocument>
                {
                    new BookContractDocument
                    {
                        CompanyName = "GWN",
                        AccessCode = "DIGIBIEB_9789013040487",
                        Publisher = "Kluwer",
                        Source = "Gewogen rechtsmacht in het IPR - druk: 1 - 2007",
                        SubSiteName = "Legal Intelligence",
                        Price = new decimal(150.0)
                    },
                    new BookContractDocument
                    {
                        CompanyName = "GWN",
                        AccessCode = "DIGIBIEB_9789013040487",
                        Publisher = "Kluwer",
                        Source = "Gewogen rechtsmacht in het IPR - druk: 1 - 2007",
                        SubSiteName = "Tax Intelligence",
                        Price = new decimal(150.0)
                    }
                };

        #endregion
    }
}
