using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company expiry report generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CompanyExpiryReportGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyExpiryReportGenerator _target;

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
            _target = new CompanyExpiryReportGenerator(SubSiteCode.DefaultSubSiteCode)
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
        /// Scenario: Test method to get byte for company expiry data.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void CompanyExpiryReportFileTest()
        {
            //Act
            var actual = _target.CompanyExpiryReportFile(ExcelSheetData, "Test");

            //Assert
            Assert.IsNotNull(actual, "Value is not null");
            Assert.AreEqual(4037, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method to get null byte for company expiry data.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void CompanyExpiryReportFileNullTest()
        {
            //Act
            var actual = _target.CompanyExpiryReportFile(null, "Test");

            //Assert
            Assert.IsNull(actual, "Value is null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the excel sheet data.
        /// </summary>
        /// <value>
        /// The excel sheet data.
        /// </value>
        public static ICollection<CompanyExpiryReportData> ExcelSheetData
        {
            get
            {
                var selectedData = new Collection<CompanyExpiryReportData>
                {
                    new CompanyExpiryReportData
                    {
                        CompanyType = "Pilot",
                        CompanyName = "Test",
                        EndDate = "03-03-2017",
                        PublicationTitle = "AR Updates",
                        PublisherName = "BJU",
                        UserEmail = "Test@test.com",
                        MessageText = "Publication contract will expire in 5 days",
                        UserName = "Test",
                        PublicationDisplayCode = "AR Updates"
                    },
                    new CompanyExpiryReportData
                    {
                        CompanyType = "Pilot",
                        CompanyName = "Test",
                        EndDate = "03-03-2017",
                        PublicationTitle = string.Empty,
                        PublisherName = string.Empty,
                        UserEmail = "Test@test.com",
                        MessageText = "Publisher contract will expire in 5 days",
                        UserName = "Test",
                        PublicationDisplayCode = string.Empty
                    }
                };
                return selectedData;
            }
        }

        #endregion

    }
}
