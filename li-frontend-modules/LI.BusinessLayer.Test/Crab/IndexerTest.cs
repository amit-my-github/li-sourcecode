using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Crab
{
    /// <summary>
    /// Indexer test class
    /// </summary>
    [TestClass]
    public class IndexerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private Indexer _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new Indexer("LI")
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
        /// Scenario: Test GetCrabUrl with valid data
        /// Expectation: Actual url should be same as expected
        /// </summary>
        [TestMethod]
        public void GetCrabUrlValidDataTest()
        {
            //Arrange 
            const string expected = "http://backend:1234/content/upload/dossiernote/LI/123/upload";

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetCrabUrl", new object[] { "upload", "LI", 123 }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// Scenario: Test ReplaceCrabUrlUnsafeCharacters with null data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void ReplaceCrabUrlUnsafeCharactersNullTest()
        {
            //Act
            var pt = new PrivateType(typeof(Indexer));
            var actual = pt.InvokeStatic("ReplaceCrabUrlUnsafeCharacters", new object[] { string.Empty }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(string.Empty, actual);

        }

        /// <summary>
        /// Scenario: Test ReplaceCrabUrlUnsafeCharacters with valid data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void ReplaceCrabUrlUnsafeCharactersValidDataTest()
        {
            //Act
            var pt = new PrivateType(typeof(Indexer));
            var actual = pt.InvokeStatic("ReplaceCrabUrlUnsafeCharacters", new object[] { @"\Legal&:?Intelligence/" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("_Legal_:_Intelligence_", actual);
        }

        /// <summary>
        /// Scenario: Test PostData with null data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void PostDataWithNullTest()
        {
            //Act
            var actual = _target.PostData(null, CrabActionType.Delete, "Test-1", 1);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test PostData method with null data
        /// Expectation: Response should be same as expected
        /// </summary>
        [TestMethod]
        public void PostDataWithNullDataTest()
        {
            //Act
            var actual = _target.PostData(null, LibraryCatalogOperation.Delete, null, "Test company");

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdQuery method
        /// Expectation: Response should be same as expected
        /// </summary>
        [TestMethod]
        public void GetDocumentIdQueryTest()
        {
            //Act
            var pt = new PrivateType(typeof(Indexer));
            var actual = pt.InvokeStatic("GetDocumentIdQuery", new object[] { new List<string> { "1", "2" } }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("documentId=1&documentId=2", actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdQuery method without any document id
        /// Expectation: Response should be same as expected
        /// </summary>
        [TestMethod]
        public void GetDocumentIdQueryWithoutDocumentIdTest()
        {
            //Act
            var pt = new PrivateType(typeof(Indexer));
            var actual = pt.InvokeStatic("GetDocumentIdQuery", new object[] { null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test ParseOutput method
        /// Expectation: Response should be same as expected
        /// </summary>
        [TestMethod]
        public void ParseOutputTest()
        {
            //Act
            var pt = new PrivateType(typeof(Indexer));
            var actual = pt.InvokeStatic("ParseOutput", new object[] { "{\"result\":{\"deliveryId\":206978,\"documentIds\":{\"2c3e344c-f7e0-4174-9155-8ddabb6fe7be\":\"9493605\"},\"errors\":{}}}" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("9493605", actual);
        }

        #endregion
    }
}
