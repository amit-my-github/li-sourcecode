using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Parser;
using LI.LibraryCatalogImporter.Parser.Adlib;
using LI.LibraryCatalogImporter.Parser.Bibis;
using LI.LibraryCatalogImporter.Parser.Bibis.Akd;
using LI.LibraryCatalogImporter.Parser.Bibis.Cxtb;
using LI.LibraryCatalogImporter.Parser.Bibis.VanTraa;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.LibraryCatalogImporter.Test.Parser
{
    /// <summary>
    /// Catalog Parser Factory Test
    /// </summary>

    [TestClass]
    public class CatalogParserFactoryTest
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private ICatalogParserFactory _target;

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
            _target = new CatalogParserFactory();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: This method is verifying instance of bibis parser class. 
        /// Expectation: Expected result should be get bibis parser reference. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [TestMethod]
        public void GetBibisParserTest()
        {
            //Act
            var actual = _target.GetCatalogParser(ParseType.Bibis);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(BibisParser), "Should be bibis parser instance");
        }

        /// <summary>
        /// Scenario: This method is verifying instance of bibis akd parser class. 
        /// Expectation: Expected result should be get bibis akd parser reference. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Akd")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [TestMethod]
        public void GetBibisAkdParserTest()
        {
            //Act
            var actual = _target.GetCatalogParser(ParseType.BibisAkd);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(BibisAkdParser), "Should be bibis akd parser instance");
        }


        /// <summary>
        /// Scenario: This method is verifying instance of adlib parser class. 
        /// Expectation: Expected result should be get adlib parser reference. 
        ///</summary>
        [TestMethod]
        public void GetAdlibParserTest()
        {
            //Act
            var actual = _target.GetCatalogParser(ParseType.Adlib);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(AdlibParser), "Should be adlib parser instance");
        }

        /// <summary>
        /// Scenario: This method is verifying instance of adlib parser class. 
        /// Expectation: Expected result should be get adlib parser reference. 
        ///</summary>
        [TestMethod]
        public void GetNullParserTest()
        {
            //Act
            var actual = _target.GetCatalogParser("-");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: This method is verifying instance of bibis cxtb parser class. 
        /// Expectation: Expected result should be get bibis cxtb parser reference. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cxtb")]
        [TestMethod]
        public void GetBibisCxtbParserTest()
        {
            //Act
            var actual = _target.GetCatalogParser(ParseType.BibisCxtb);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(BibisCxtbParser), "Should be adlib parser instance");
        }

        /// <summary>
        /// Scenario: This method is verifying instance of bibis van traa parser class. 
        /// Expectation: Expected result should be get bibis van traa parser reference. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
        [TestMethod]
        public void GetBibisVanTraaParserTest()
        {
            //Act
            var actual = _target.GetCatalogParser(ParseType.BibisVanTraa);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(BibisVanTraaParser), "Should be bibis van traa parser instance");
        }

        /// <summary>
        /// Scenario: This method is verifying GetCatalogParser method with null value. 
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetParserWithNullValueTest()
        {
            //Act
            var actual = _target.GetCatalogParser(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}
