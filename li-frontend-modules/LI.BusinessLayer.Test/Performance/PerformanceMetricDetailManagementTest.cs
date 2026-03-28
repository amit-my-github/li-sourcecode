using LI.BusinessLayer.Performance;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Performance;
using LI.Model.BusinessModel.Performance;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Performance
{
    /// <summary>
    /// Performance metric detail management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PerformanceMetricDetailManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPerformanceMetricDetailManagement _target;

        /// <summary>
        /// The mock performance metric detail repository
        /// </summary>
        private Mock<IPerformanceMetricDetailRepository> _mockPerformanceMetricDetailRepository;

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
            _mockPerformanceMetricDetailRepository = new Mock<IPerformanceMetricDetailRepository>();
            _target = new PerformanceMetricDetailManagement(SubSiteCode.LegalIntelligence, _mockPerformanceMetricDetailRepository.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Add new performance metrics detail with empty collection
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void AddWithEmptyCollectionTest()
        {
            //Act
            _target.Add(null);

            //Assert
            _mockPerformanceMetricDetailRepository.Verify(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetail>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Add new performance metrics detail with empty collection
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void AddTest()
        {
            //Act
            _target.Add(new List<PerformanceMetricDetailResponse>{new PerformanceMetricDetailResponse{PerformanceMetricId = 1, MetricValue = 10.94M, PercentileLevel = 80, Percentile = 14.75M, MetricDate = DateTime.Today.AddDays(-1), DateAdded = DateTime.Now} });

            //Assert
            _mockPerformanceMetricDetailRepository.Verify(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetail>>()), Times.Once);
        }

        #endregion

    }
}
