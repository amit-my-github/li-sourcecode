using LI.Model.BusinessModel.Company;
using LI.StatisticsAggregator.Log;
using LI.StatisticsAggregator.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.StatisticsAggregator.Test
{
    /// <summary>
    /// Audit trail processor test class
    /// </summary>
    [TestClass]
    public class AuditTrailProcessorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The audit trail processor.
        /// </summary>
        private IAuditTrailProcessor _target;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new AuditTrailProcessor
            {
                Logger = MockLogger.Object,
                CompanyStatisticsAggregator = MockCompanyStatisticsAggregator.Object

            };
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: When get administrative audit trail report.
        /// Expectation: User will get passed the company statistic with type 'Report'.
        /// </summary>
        [TestMethod]
        public void GetAdministrativeAuditTrailReportTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockCompanyStatisticsAggregator.Setup(x => x.GetStatistics()).Returns(CompanyStatistic).Verifiable();

            //Act
            _target.Process();

            //Assert
            MockCompanyStatisticsAggregator.Verify(x => x.GetStatistics(), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()));
        }

        /// <summary>
        /// Scenario: When get administrative audit trail report.
        /// Expectation: User will get passed the company statistic with type 'Report'.
        /// </summary>
        [TestMethod]
        public void GetAdministrativeAuditTrailProcessTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockCompanyStatisticsAggregator.Setup(x => x.GetStatistics()).Returns(CompanyStatistic).Verifiable();
            CommandLineArgument.ProcessMode=ProcessModeType.Process;

            //Act
            _target.Process();

            //Assert
            MockCompanyStatisticsAggregator.Verify(x => x.GetStatistics(), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()));
        }

        /// <summary>
        /// Scenario: When get administrative audit trail no data found report.
        /// Expectation: User will get passed the company statistic with type 'Report'.
        /// </summary>
        [TestMethod]
        public void GetAdministrativeAuditTrailReportNoStatisticsFoundTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockCompanyStatisticsAggregator.Setup(x => x.GetStatistics()).Returns((ICollection<CompanyStatistic>)null);
            

            //Act
            _target.Process();

            //Assert
            MockCompanyStatisticsAggregator.Verify(x => x.GetStatistics(), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When get administrative audit trail report no processing data.
        /// Expectation: User will get passed the company statistic with type 'Report'.
        /// </summary>
        [TestMethod]
        public void GetAdministrativeAuditTrailReportNoProcessingDataTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockCompanyStatisticsAggregator.Setup(x => x.GetStatistics()).Returns(It.IsAny<ICollection<CompanyStatistic>>()).Verifiable();

            //Act
            _target.Process();

            //Assert
            MockCompanyStatisticsAggregator.Verify(x => x.GetStatistics(), Times.Once);
        }

        /// <summary>
        /// Scenario: When get administrative audit trail report exception fire.
        /// Expectation: User will get passed the company statistic with type 'Report'.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetAdministrativeAuditTrailReportExceptionTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockCompanyStatisticsAggregator.Setup(x => x.GetStatistics()).Throws(new Exception());

            //Act
            _target.Process();

            //Assert
            MockCompanyStatisticsAggregator.Verify(x => x.GetStatistics(), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets or sets the company statistic.
        /// </summary>
        /// <value>
        /// The company statistic.
        /// </value>
        private static ICollection<CompanyStatistic> CompanyStatistic
        {
            get
            {
                return new List<CompanyStatistic>
                {
                    new CompanyStatistic
                    {
                       CompanyId = 1,
                       MaximumUsers = 250,
                       TotalFreeUsers=658,
                       TotalPaidUsers = 974
                    }
                };
            }
        }

        #endregion
    }
}
