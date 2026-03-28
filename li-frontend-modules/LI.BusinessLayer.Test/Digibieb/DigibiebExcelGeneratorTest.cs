using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Digibieb;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Digibieb excel generator test class
    /// </summary>
    [TestClass]
    public class DigibiebExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebExcelGenerator _target;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new DigibiebExcelGenerator(SubSiteCode.LegalIntelligence)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to export.
        /// Expectation: The Export function should call GetAuditTrailsForExport from solr and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Act
            _target.Header.Add("Title", "Titel");
            _target.Header.Add("Publisher", "Uitgever");
            _target.Header.Add("Author", "Auteur");
            _target.Header.Add("Isbn", "Isbn");
            _target.Header.Add("License", "Licentie");
            _target.ExcelData.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {Title = "Dividendbelasting - druk: 26", Publisher = "Kluwer", Author = "Author-X", Isbn = "9789013123784", License = 1},
                new DigibiebBook {Title = "Verbintenissenrecht algemeen - druk: onbekend", Publisher = "Kluwer", Author = "Author-Z", Isbn = "9789013141542", License = 2}
            });
            var actual = _target.Export();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Method is verifying nullable type that might be come in export data.
        /// Expectation: Prevent object null reference error and report will generate.
        /// </summary>
        [TestMethod]
        public void ExportAuthorNullableTest()
        {
            //Act
            _target.Header.Add("Title", "Titel");
            _target.Header.Add("Publisher", "Uitgever");
            _target.Header.Add("Author", "Auteur");
            _target.Header.Add("Isbn", "Isbn");
            _target.Header.Add("License", "Licentie");
            _target.Header.Add("LI", "LI");
            _target.Header.Add("PI", "PI");
            _target.Header.Add("TI", "TI");
            _target.ExcelData.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {Title = "Dividendbelasting - druk: 26", Publisher = "Kluwer", Author = null, Isbn = "9789013123784", License = 1},
                new DigibiebBook {Title = "Verbintenissenrecht algemeen - druk: onbekend", Publisher = "Kluwer", Author = null, Isbn = "9789013141542", License = 2}
            });
            var actual = _target.Export();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Method is verifying export reset.
        /// Expectation: Header and Exceldata item count should be same.
        /// </summary>
        [TestMethod]
        public void ExportResetTest()
        {
            //Act
            _target.Header.Add("Title", "Titel");
            _target.Header.Add("Publisher", "Uitgever");
            _target.Header.Add("Author", "Auteur");
            _target.Header.Add("Isbn", "Isbn");
            _target.Header.Add("License", "Licentie");
            _target.ExcelData.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {Title = "Dividendbelasting - druk: 26", Publisher = "Kluwer", Author = null, Isbn = "9789013123784", License = 1},
                new DigibiebBook {Title = "Verbintenissenrecht algemeen - druk: onbekend", Publisher = "Kluwer", Author = null, Isbn = "9789013141542", License = 2}
            });

            _target.Reset();

            //Assert
            Assert.AreEqual(0,_target.Header.Count, "Header count should be same");
            Assert.AreEqual(0, _target.ExcelData.Count, "Item count should be same");
        }

        #endregion

    }
}
