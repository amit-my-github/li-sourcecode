using System;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Department and function area list provider test class.
    /// </summary>
    [TestClass]
    public class DepartmentAndFunctionAreaListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDepartmentAndFunctionAreaListProvider _target;

        /// <summary>
        /// The mock for solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new DepartmentAndFunctionAreaListProvider("LI", _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test get departments with null request data
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentsTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DepartmentAndFunctionAreaListProviderTestData.DepartmentResponseData);

            //Act
            var actual = _target.GetDepartments(DepartmentRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get departments with null request data
        /// Expectation: Response will be null
        /// </summary>
        [TestMethod]
        public void GetDepartmentNullResponseTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DepartmentAndFunctionAreaListProviderTestData.DepartmentNullResponseData);

            //Act
            var actual = _target.GetDepartments(DepartmentRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0,actual.Count);
        }

        /// <summary>
        /// Scenario: Test get department where company Id zero request data
        /// Expectation: Response will be null
        /// </summary>
        [TestMethod]
        public void GetDepartmentCompanyIdTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DepartmentAndFunctionAreaListProviderTestData.DepartmentNullResponseData);

            //Act
            var actual = _target.GetDepartments(DepartmentRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0,actual.Count);
        }

        /// <summary>
        /// Scenario: Test get function areas 
        /// Expectation: Response will be not null
        /// </summary>
        [TestMethod]
        public void GetFunctionDataTest()
        {
            //Arrange
            var functionRequest = new FunctionRequest {CompanyId = 1, Department = "All"};
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DepartmentAndFunctionAreaListProviderTestData.FunctionResponseData);

            //Act
            var actual = _target.GetFunctionAreas(functionRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test  get function areas based on no department. 
        /// Expectation: Response will be not null
        /// </summary>
        [TestMethod]
        public void GetFunctionDataWithNoDepartmentTest()
        {
            //Arrange
            var functionRequest = new FunctionRequest { CompanyId = 1, Department = "-geen-" };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DepartmentAndFunctionAreaListProviderTestData.FunctionResponseData);

            //Act
            var actual = _target.GetFunctionAreas(functionRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get function areas
        /// Expectation: Response will be null
        /// </summary>
        [TestMethod]
        public void GetFunctionDataNullTest()
        {
            //Arrange
            var functionRequest = new FunctionRequest { CompanyId = 0, Department = "All" };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DepartmentAndFunctionAreaListProviderTestData.FunctionResponseData);

            //Act
            var actual = _target.GetFunctionAreas(functionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0,actual.Count);
        }

        /// <summary>
        /// Gets or sets the department request.
        /// </summary>
        /// <value>
        /// The department request.
        /// </value>
        private static DepartmentRequest DepartmentRequest
        {
            get
            {
                return new DepartmentRequest { CompanyId = 1, StartDate = new DateTime(2015, 02, 10), EndDate = new DateTime(2016, 02, 10) };
            }
        }

        /// <summary>
        /// Gets the department request without company.
        /// </summary> 
        /// <value>
        /// The department request without company.
        /// </value>
        private static DepartmentRequest DepartmentRequestWithoutCompany
        {
            get
            {
                return new DepartmentRequest { CompanyId = 0, StartDate = new DateTime(2015, 02, 10), EndDate = new DateTime(2016, 02, 10) };
            }
        }

        #endregion
    }
}
