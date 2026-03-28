using LI.Core.Extensions.Test.Common;
using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Enumerable extensions test class
    /// </summary>
    [TestClass]
    public class EnumerableExtensionsTest : TestBase
    {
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
        /// Scenario: Convert IEnumerable object to hashset
        /// Expectation: Result should be hashset type
        ///</summary>
        [TestMethod]
        public void ToHashSetTest()
        {
            //Arrange 
            IEnumerable<string> items = new List<string>{"This","is","the","test"};

            //Act
            var actual = items.ToHashSet();

            //Assert
            Assert.IsInstanceOfType(actual, typeof(HashSet<string>), "Object datatype is not valid");
        }

        /// <summary>
        /// Scenario: Get Distinct IEnumerable object from list.
        /// Expectation: Result should be Distinct IEnumerable object
        ///</summary>
        [TestMethod]
        public void DistinctTest()
        {
            //Arrange 
            var data = new List<TestData>
            {
                new TestData
                {
                    Code = 1,
                    Name = "Mark"
                },
                new TestData
                {
                    Code = 1,
                    Name = "Devid"
                }
            };

            //Act
            var actual = data.DistinctBy(x=>x.Code);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1,actual.Count());
        }
        
        #endregion
    }
}
