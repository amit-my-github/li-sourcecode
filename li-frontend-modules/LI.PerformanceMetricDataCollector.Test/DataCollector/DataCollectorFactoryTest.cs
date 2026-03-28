using LI.Core.Common.Constants;
using LI.PerformanceMetricDataCollector.DataCollector;
using LI.PerformanceMetricDataCollector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.PerformanceMetricDataCollector.Test.DataCollector
{
    /// <summary>
    /// Data collector factory test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DataCollectorFactoryTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDataCollectorFactory _target;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _target = new DataCollectorFactory();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Get data collector object when the source request parameter value is null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDataCollectorWhenSourceIsNullTest()
        {
            //Act
            var actual = _target.GetDataCollector(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Get data collector object when the source request parameter value is new relic.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDataCollectorWhenSourceIsNewRelicTest()
        {
            //Act
            var actual = _target.GetDataCollector(PerformanceMetricSource.NewRelic);

            //Assert
            Assert.IsNotNull(actual);
            var instanceObjectType = actual.GetType();
            Assert.IsNotNull(instanceObjectType);
            Assert.AreEqual("NewRelicDataCollector", instanceObjectType.Name);
        }

        #endregion

    }
}
