using LI.Core.Test.TestConfiguration;
using LI.Core.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Reflection;

namespace LI.Core.Test.Xml
{
    /// <summary>
    /// XML parser test class
    /// </summary>
    [TestClass]
    public class XmlParserTest : TestBase
    {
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
        /// Scenario: Tests parse the given xml file.
        /// Expectation: Returns parsed data.
        /// </summary>
        [TestMethod]
        public void ParseTest()
        {
            //Act
            var actual = XmlParser.Parse<Person>(GetXmlData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual("test", actual.Name);
            Assert.AreEqual("test@demo.com", actual.Email);
        }

        /// <summary>
        /// Scenario: Tests parse with null data.
        /// Expectation: Returns null.
        /// </summary>
        [TestMethod]
        public void ParseWithNullTest()
        {
            //Act
            var actual = XmlParser.Parse<Person>(null);

            //Assert
            Assert.IsNull(actual);
        }


        #endregion

        #region TestData

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <returns>
        /// Returns Xml document
        /// </returns>
        private static string GetXmlData()
        {
            string text = null;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.Core.Test.TestResources.Person.xml"))
            {
                if (stream != null)
                {
                    var reader = new StreamReader(stream);
                    text = reader.ReadToEnd();
                }
            }
            return text;
        }

        #endregion
    }
}
