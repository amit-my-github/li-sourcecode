using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company statistics test class
    /// </summary>
    [TestClass]
    public class CompanyStatisticsAggregatorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CompanyStatisticsAggregator _target;

        /// <summary>
        /// The company statistics repository
        /// </summary>
        private Mock<ICompanyStatisticsRepository> _mockCompanyStatisticRepository;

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
            _mockCompanyStatisticRepository = new Mock<ICompanyStatisticsRepository>();
            _target = new CompanyStatisticsAggregator(SubSiteCode.LegalIntelligence, _mockCompanyStatisticRepository.Object)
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
        /// Scenario: test the get statistics information.
        /// Expectation: returns company statistics list.
        /// </summary>
        [TestMethod]
        public void GetStatisticsTest()
        {
            //Arrange
            _mockCompanyStatisticRepository.Setup(x => x.GetStatistics()).Returns(StatisticDataSet);

            //Act
            var actual = _target.GetStatistics();

            //Assert
            Assert.IsNotNull(actual);

        }

        /// <summary>
        /// Scenario: save statistics information.
        /// Expectation: verified the save data.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            _mockCompanyStatisticRepository.Setup(x => x.Save(new CompanyStatistic { ID = 1, MaxUsers = 5, Month = 5, TotalFreeUsers = 87, TotalPaidUsers = 54, CompID = 526 }));

            //Act
            _target.Save(new Model.BusinessModel.Company.CompanyStatistic { Id = 1, MaximumUsers = 5, Month = 5, TotalFreeUsers = 87, TotalPaidUsers = 54, CompanyId = 526 });

            //Assert
            _mockCompanyStatisticRepository.Verify();

        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the statistics data.
        /// </summary>
        /// <value>
        /// The statistics report data.
        /// </value>
        private static DataTable StatisticData
        {
            get
            {
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompID", typeof(int));
                dataTable.Columns.Add("TotalPaidUsers", typeof(int));
                dataTable.Columns.Add("TotalFreeUsers", typeof(int));
                dataTable.Columns.Add("MaxUsers", typeof(int));
                DataRow dataRow = dataTable.NewRow();
                dataRow["CompID"] = 11;
                dataRow["TotalPaidUsers"] = 55;
                dataRow["TotalFreeUsers"] = 878;
                dataRow["MaxUsers"] = 876;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompID"] = 11;
                dataRow["TotalPaidUsers"] = 55;
                dataRow["TotalFreeUsers"] = 878;
                dataRow["MaxUsers"] = 876;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the statistic dataset.
        /// </summary>
        /// <value>
        /// The statistic dataset.
        /// </value>
        private static DataSet StatisticDataSet
        {
            get
            {
                var response = new DataSet("StatisticData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var statisticDataTable = StatisticData;
                response.Tables.Add(statisticDataTable);
                return response;
            }
        }

        #endregion
    }
}