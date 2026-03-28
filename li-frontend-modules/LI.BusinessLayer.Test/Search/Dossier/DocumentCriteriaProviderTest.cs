using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Document criteria provider test class
    /// </summary>
    [TestClass]
    public class DocumentCriteriaProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentCriteriaProvider _target;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        #endregion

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
            const string subSiteCode = "LI";
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _target = new DocumentCriteriaProvider(subSiteCode, _mockDossierDocRepository.Object, _mockDossierRepository.Object)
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
        /// Scenario: When we want to get the document criteria of dossier having no headers.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDocumentCriteriaWithDossierIdHavingNoHeader()
        {
            //Arrange
            _target.DossierId = 4250;
            _mockDossierDocRepository.Setup(x => x.GetUnassignedDocumentsMaximumSortingPriority(It.IsAny<long>())).Returns((int?)null);

            //Act
            var actual = _target.GetDocumentCriteria();

            //Assert
            Assert.IsNull(actual.MaximumSortingPriority);
            Assert.IsNull(actual.MinimumSortingPriority);
            _mockDossierDocRepository.Verify(x => x.GetNextSubDossiersSortingPriority(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When we want to get the document criteria of dossier having headers.
        /// Expectation: Result should not be null and returns the maximum sorting priority and null as minimum sorting priority.
        ///</summary>
        [TestMethod]
        public void GetDocumentCriteriaWithDossierId()
        {
            //Arrange
            _target.DossierId = 4250;
            _mockDossierDocRepository.Setup(x => x.GetUnassignedDocumentsMaximumSortingPriority(It.IsAny<long>())).Returns(32);

            //Act
            var actual = _target.GetDocumentCriteria();

            //Assert
            Assert.IsNotNull(actual.MaximumSortingPriority);
            Assert.AreEqual(32, actual.MaximumSortingPriority);
            Assert.IsNull(actual.MinimumSortingPriority);
            _mockDossierDocRepository.Verify(x => x.GetNextSubDossiersSortingPriority(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When we want to get the document criteria of dossier having no headers.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDocumentCriteriaWithSubDossierIdHavingNoHeaders()
        {
            //Arrange
            _target.DossierId = 4250;
            _target.SubDossierId = 16384;
            var noSubDossierSortingPriority = SubDossierSortingPriority.Clone();
            _mockDossierDocRepository.Setup(x => x.GetNextSubDossiersSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(noSubDossierSortingPriority);

            //Act
            var actual = _target.GetDocumentCriteria();

            //Assert
            Assert.IsNull(actual.MaximumSortingPriority);
            Assert.IsNull(actual.MinimumSortingPriority);
            _mockDossierDocRepository.Verify(x => x.GetUnassignedDocumentsMaximumSortingPriority(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When we want to get the document criteria of dossier having only one header.
        /// Expectation: Result should not be null returns the minimum sorting priority.
        ///</summary>
        [TestMethod]
        public void GetDocumentCriteriaWithSubDossierIdHavingOneHeader()
        {
            //Arrange
            _target.DossierId = 4250;
            _target.SubDossierId = 16384;
            _mockDossierDocRepository.Setup(x => x.GetNextSubDossiersSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(SubDossierSortingPriority);

            //Act
            var actual = _target.GetDocumentCriteria();

            //Assert
            Assert.IsNull(actual.MaximumSortingPriority);
            Assert.IsNotNull(actual.MinimumSortingPriority);
            Assert.AreEqual(SubDossierSortingPriority.Tables[0].Rows[0].Field<int?>("SortingPrio"), actual.MinimumSortingPriority);
            _mockDossierDocRepository.Verify(x => x.GetUnassignedDocumentsMaximumSortingPriority(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When we want to get the document criteria of dossier having more than one headers.
        /// Expectation: Result should not be null returns the minimum sorting priority.
        ///</summary>
        [TestMethod]
        public void GetDocumentCriteriaWithSubDossierIdHavingHeaders()
        {
            //Arrange
            _target.DossierId = 4250;
            _target.SubDossierId = 16384;
            _mockDossierDocRepository.Setup(x => x.GetNextSubDossiersSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(SubDossiersSortingPriorities);

            //Act
            var actual = _target.GetDocumentCriteria();

            //Assert
            Assert.IsNotNull(actual.MaximumSortingPriority);
            Assert.IsNotNull(actual.MinimumSortingPriority);
            Assert.AreEqual(SubDossiersSortingPriorities.Tables[0].Rows[0].Field<int?>("SortingPrio"), actual.MinimumSortingPriority);
            Assert.AreEqual(SubDossiersSortingPriorities.Tables[0].Rows[1].Field<int?>("SortingPrio"), actual.MaximumSortingPriority);
            Assert.AreEqual(SubDossierSortingPriority.Tables[0].Rows[0].Field<int?>("SortingPrio"), actual.MinimumSortingPriority);
            _mockDossierDocRepository.Verify(x => x.GetUnassignedDocumentsMaximumSortingPriority(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of last child sub dossier max sorting priority.
        /// Expectation: Expected result should be same.
        ///</summary>
        [TestMethod]
        public void GetSubDossierDocumentCriteria()
        {
            //Arrange
            _target.DossierId = 4250;
            _target.SubDossierId = 16384;
            _mockDossierDocRepository.Setup(x => x.GetNextSubDossiersSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(SubDossiersSortingPriorities);
            _mockDossierRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(new DossierDocDTO
            {
                DossierID = 4250,
                DossierHeaderID = 1,
                Level = 1,
                DocType = "Header",
                SortingPrio = 3
            });
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfChildSubDossier(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(10);

            //Act
            var actual = _target.GetDocumentCriteriaForSubDossier();

            //Assert
            Assert.IsNotNull(actual.MaximumSortingPriority);
            Assert.IsNotNull(actual.MinimumSortingPriority);
            Assert.AreEqual(3, actual.MinimumSortingPriority, "Minimum sorting priority should be same");
            Assert.AreEqual(10, actual.MaximumSortingPriority, "Maximum sorting priority should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the sub dossier sorting priority.
        /// </summary>
        /// <value>
        /// The sub dossier sorting priority.
        /// </value>
        private static DataSet SubDossierSortingPriority
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("SortingPrio", typeof(int));
                var row = dataTable.NewRow();
                row["SortingPrio"] = 101;
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets or sets the sub dossiers sorting priorities.
        /// </summary>
        /// <value>
        /// The sub dossiers sorting priorities.
        /// </value>
        private static DataSet SubDossiersSortingPriorities
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("SortingPrio", typeof(int));
                var row = dataTable.NewRow();
                row["SortingPrio"] = 101;
                dataTable.Rows.Add(row);
                row = dataTable.NewRow();
                row["SortingPrio"] = 102;
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        #endregion
    }
}