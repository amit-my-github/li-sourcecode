using LI.BusinessLayer.Mapping;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.BusinessLayer.Test.Mapping
{
    /// <summary>
    /// Data row custom resolver test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DataRowCustomResolverTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DataRowCustomResolver _target;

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
        /// Scenario: Test method for null. 
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void ResolveNullTest()
        {
            //Arrange
            _target = new DataRowCustomResolver("FilterQueries");

            //Act
            var actual = _target.Resolve(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}