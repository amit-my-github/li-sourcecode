using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Publisher contract report generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PublisherContractReportGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherContractReportGenerator _target;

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
            _target = new PublisherContractReportGenerator(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Act
            var actual = _target.Export(ExportData);

            //Assert
            Assert.IsNotNull(actual);

        }

        /// <summary>
        /// Scenario: Test for nullable
        /// Expectation: Export method should return empty.
        /// </summary>
        [TestMethod]
        public void ExportNullTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0,actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GeneratePublisherContractReportTest()
        {
            //Act
            var actual = _target.GeneratePublisherContractReport(GeneratedData, "Test");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test for nullable
        /// Expectation: Generates the publisher contract report method should return empty.
        /// </summary>
        [TestMethod]
        public void GeneratePublisherContractReportNullTest()
        {
            //Act
            var actual = _target.GeneratePublisherContractReport(null, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <value>
        /// The export data.
        /// </value>
        private static ICollection<PublisherContractReportData> ExportData
        {
            get
            {
                return new List<PublisherContractReportData>
                {
                    new PublisherContractReportData
                    {
                        Name = "Ars Aequi" ,Title = "Ars Aequi KwartaalSignaal", Code = "AAK" , StartDate = new DateTime(2016,01,01) , EndDate= new DateTime(2016,12,31)
                    },
                    new PublisherContractReportData
                    {
                        Name = "Ars Aequi" ,Title = "Ars Aequi Maandblad", Code = "AA" , StartDate = new DateTime(2016,01,01) , EndDate= new DateTime(2016,12,31)
                    },
                    new PublisherContractReportData
                    {
                        Name = "Ars Aequi" ,Title = "Juris. Media- en Informatierecht", Code = "JPB_MediaEnInfo" , StartDate = new DateTime(2016,01,01) , EndDate= new DateTime(2016,12,31)
                    }
                };
            }
        }

        /// <summary>
        /// Gets the generated data.
        /// </summary>
        /// <value>
        /// The generated data.
        /// </value>
        private static ICollection<PublisherContractItem> GeneratedData => new List<PublisherContractItem>
        {
            new PublisherContractItem { CompanyName = "Deval Company", SiteName = "Public Intelligence", AccessCodeId = 1114, Remarks = "Access added(All-In subscription)", PublicationTitle = "Tijds. v. Religie, Recht en Beleid", AccessCode = "BJU_TVRRB_NW" },
            new PublisherContractItem { CompanyName = "Deval Company", SiteName = "Public Intelligence", AccessCodeId = 1743, Remarks = "Access added(All-In subscription)", PublicationTitle = "Tijds. v. Toezicht", AccessCode = "BJU_TVT_NW" },
            new PublisherContractItem { CompanyName = "Deval Company", SiteName = "Legal Intelligence", AccessCodeId = 1114, Remarks = "Access added(All-In subscription)", PublicationTitle = "Tijds. v. Religie, Recht en Beleid", AccessCode = "BJU_TVRRB_NW" },
            new PublisherContractItem { CompanyName = "Deval Company", SiteName = "Legal Intelligence", AccessCodeId = 1743, Remarks = "Access added(All-In subscription)", PublicationTitle = "Tijds. v. Toezicht", AccessCode = "BJU_TVT_NW" },
            new PublisherContractItem { CompanyName = "Deval Company", SiteName = "Legal Intelligence", AccessCodeId = 2218, Remarks = "Deactive access (Contract not yet started or expired)", PublicationTitle = "BJu boeken - Arbeidsrecht en socialezekerheidsrecht", AccessCode = "BJU_LIBRA_NW", StartDate = "01/01/2001",EndDate = "17/12/2019" }
        };

        #endregion
    }
}