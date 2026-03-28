using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Dossier information provider test class.
    /// </summary>
    [TestClass]
    public class DossierInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierInformationProvider _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock document criteria provider
        /// </summary>
        private Mock<IDocumentCriteriaProvider> _mockDocumentCriteriaProvider;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDocumentCriteriaProvider = new Mock<IDocumentCriteriaProvider>();
            _target = new DossierInformationProvider(subSiteCode, _mockDossierRepository.Object, _mockDossierNoteRepository.Object, _mockDocumentCriteriaProvider.Object)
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

        #region TestMethods

        /// <summary>
        /// Scenario: When to retrive the dossier type but passes zero as dossier id or no dossier exist with respect to passed dossier id.
        /// Expectation: Result should not be null but return empty string.
        ///</summary>
        [TestMethod]
        public void GetDossierTypeEmptyTest()
        {
            //Arrange
            const long dossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);

            //Act
            var actual = _target.GetDossierType(dossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier type and returns the dossier type with respect to dossier id passed.
        /// Expectation: Result should not be null and returns dossier type.
        ///</summary>
        [TestMethod]
        public void GetDossierTypeTest()
        {
            //Arrange
            const long dossierId = 7894;
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.GetDossierType(dossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierType.Dossier, actual);
        }

        /// <summary>
        /// Scenario: To get the total pending note of the dossier but passes zero as dossier id or user id.
        /// Expectation: Result should not be null and returns zero as count.
        ///</summary>
        [TestMethod]
        public void GetTotalPendingNotesDossierIdZeroTest()
        {
            //Arrange
            const long dossierId = 0;
            const int userId = 114754;

            //Act
            var actual = _target.GetTotalPendingNotes(userId, dossierId, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            _mockDocumentCriteriaProvider.Verify(x => x.GetDocumentCriteria(), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetPendingDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get the total pending note of the dossier.
        /// Expectation: Result should not be null and returns the count of pending note.
        ///</summary>
        [TestMethod]
        public void GetTotalPendingNotesTest()
        {
            //Arrange
            const long dossierId = 4789;
            const int userId = 114754;
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MaximumSortingPriority = 54, MinimumSortingPriority = 10 });
            _mockDossierNoteRepository.Setup(x => x.GetPendingDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>())).Returns(5);

            //Act
            var actual = _target.GetTotalPendingNotes(userId, dossierId, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual);
            _mockDocumentCriteriaProvider.Verify(x => x.GetDocumentCriteria(), Times.Once);
            _mockDossierNoteRepository.Verify(x => x.GetPendingDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>()), Times.Once);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing userid, dossier id and sub dossier id.
        /// Expectation: Result should not be null and set the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 1147;
            const long subDossierId = 16834;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossierDetail(It.IsAny<long>())).Returns(SubDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNotNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id and sub dossier id zero.
        /// Expectation: Result should be null for DossierData , DubDossierData and no sub dossiers will be shown.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationWithZeroDossierIdTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 0;
            const long subDossierId = 0;

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.AreEqual(0, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetSubDossiers(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id.
        /// Expectation: Result should not be null and filled the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationTypeNewLetterTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 77954;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(DossierTypeDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id of shared dossier.
        /// Expectation: Result should not be null and filled the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationOfSharedDossierTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 77954;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(SharedDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual("Gedeeld met mij", _target.DossierData.SharingInfo);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id of public shared dossier.
        /// Expectation: Result should not be null and filled the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationOfPublicTypeSharedDossierTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 77954;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(PublicTypeSharedDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual("Gedeeld met mij", _target.DossierData.SharingInfo);
            Assert.AreEqual("Public", _target.DossierData.ShareType);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id of company shared dossier.
        /// Expectation: Result should not be null and filled the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationOfCompanySharedDossierTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 77954;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(CompanySharedDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual("Gedeeld met mij", _target.DossierData.SharingInfo);
            Assert.AreEqual("Company", _target.DossierData.ShareType);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id of group shared dossier.
        /// Expectation: Result should not be null and filled the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationOfGroupSharedDossierTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 77954;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(GroupSharedDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual("Gedeeld met mij", _target.DossierData.SharingInfo);
            Assert.AreEqual("Group", _target.DossierData.ShareType);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: To get dossier information by passing dossier id of public shared dossier.
        /// Expectation: Result should not be null and filled the required properties.
        ///</summary>
        [TestMethod]
        public void GetDossierInformationOfPublicSharedDossierTest()
        {
            //Arrange
            const int userId = 114754;
            const long dossierId = 77954;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(PublicSharedDossierDetail);
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            _target.GetDossierInformation(userId, dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(_target.DossierData);
            Assert.IsNull(_target.SubDossierData);
            Assert.IsNotNull(_target.SubDossiers);
            Assert.AreEqual("Gedeeld met mij", _target.DossierData.SharingInfo);
            Assert.AreEqual("Public", _target.DossierData.ShareType);
            Assert.AreEqual(SubDossiers.Tables[0].Rows.Count, _target.SubDossiers.Count);
            _mockDossierRepository.Verify(x => x.GetSubDossierDetail(It.IsAny<long>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier detail.
        /// </summary>
        /// <value>
        /// The dossier detail.
        /// </value>
        private static DataSet DossierTypeDossierDetail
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
                GetColumns(dataTable);

                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "Full";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = string.Empty;
                row["SharingInfo"] = "Niet gedeeld";
                row["ItemID"] = 2501;
                row["AccessFrom"] = "OWNER";
                row["ParentNewsletterId"] = 587;
                row["DossierType"] = "NEWSLETTER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the dossier detail.
        /// </summary>
        /// <value>
        /// The dossier detail.
        /// </value>
        private static DataSet DossierDetail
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
                GetColumns(dataTable);
                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "Full";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = string.Empty;
                row["SharingInfo"] = "Niet gedeeld";
                row["ItemID"] = 2501;
                row["AccessFrom"] = "OWNER";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the shared dossier detail.
        /// </summary>
        /// <value>
        /// The shared dossier detail.
        /// </value>
        private static DataSet SharedDossierDetail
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
                GetColumns(dataTable);
                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "L";
                row["IsPublic"] = 1;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = "Openbaar";
                row["SharingInfo"] = "Openbaar";
                row["ItemID"] = -1;
                row["AccessFrom"] = "PUBLIC";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "R";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = "Extern Gedeeld";
                row["SharingInfo"] = "Gedeeld met mij";
                row["ItemID"] = 2501;
                row["AccessFrom"] = "SHARING";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sub dossier detail.
        /// </summary>
        /// <value>
        /// The sub dossier detail.
        /// </value>
        private static DataSet SubDossierDetail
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
                dataTable.Columns.Add("Id", typeof(long));
                dataTable.Columns.Add("Name", typeof(string));

                var row = dataTable.NewRow();
                row["Id"] = 2504;
                row["Name"] = "Test Dossier 1.1";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sub dossiers.
        /// </summary>
        /// <value>
        /// The sub dossiers.
        /// </value>
        private static DataSet SubDossiers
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
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("HeaderId", typeof(long));
                dataTable.Columns.Add("Level", typeof(int));
                dataTable.Columns.Add("Name", typeof(string));

                var row = dataTable.NewRow();
                row["ID"] = 153697;
                row["SortingPrio"] = 47;
                row["HeaderId"] = 575;
                row["Level"] = 1;
                row["Name"] = "Sub Dossier 1";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 162727;
                row["SortingPrio"] = 54;
                row["HeaderId"] = 2630;
                row["Level"] = 2;
                row["Name"] = "Sub Dossier 1.1";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 153696;
                row["SortingPrio"] = 55;
                row["HeaderId"] = 311;
                row["Level"] = 1;
                row["Name"] = "Sub Dossier 2";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the public type shared dossier detail.
        /// </summary>
        /// <value>
        /// The public type shared dossier detail.
        /// </value>
        private static DataSet PublicTypeSharedDossierDetail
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
                GetColumns(dataTable);
                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "R";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["TypeName"] = "Openbaar";
                row["SharingInfo"] = "Gedeeld met mij";
                row["ItemID"] = 2501;
                row["AccessFrom"] = "SHARING";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the company shared dossier detail.
        /// </summary>
        /// <value>
        /// The company shared dossier detail.
        /// </value>
        private static DataSet CompanySharedDossierDetail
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
                GetColumns(dataTable);
                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "R";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = "Extern Gedeeld";
                row["SharingInfo"] = "Gedeeld met mij";
                row["ItemID"] = 2504;
                row["AccessFrom"] = "SHARING";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the group shared dossier detail.
        /// </summary>
        /// <value>
        /// The group shared dossier detail.
        /// </value>
        private static DataSet GroupSharedDossierDetail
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
                GetColumns(dataTable);
                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "R";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = "Extern Gedeeld";
                row["SharingInfo"] = "Gedeeld met mij";
                row["ItemID"] = 2502;
                row["AccessFrom"] = "SHARING";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the public shared dossier detail.
        /// </summary>
        /// <value>
        /// The public shared dossier detail.
        /// </value>
        private static DataSet PublicSharedDossierDetail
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
                GetColumns(dataTable);
                var row = dataTable.NewRow();
                row["Name"] = "Dossier 1";
                row["Remarks"] = "Test Dossier";
                row["Access"] = "R";
                row["IsPublic"] = 0;
                row["LastChangedDate"] = DateTime.Now;
                row["DateCreated"] = DateTime.Now;
                row["TypeName"] = "Extern Gedeeld";
                row["SharingInfo"] = "Gedeeld met mij";
                row["ItemID"] = -1;
                row["AccessFrom"] = "SHARING";
                row["ParentNewsletterId"] = 0;
                row["DossierType"] = "DOSSIER";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the columns.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        private static void GetColumns(DataTable dataTable)
        {
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("Remarks", typeof(string));
            dataTable.Columns.Add("Access", typeof(string));
            dataTable.Columns.Add("IsPublic", typeof(int));
            dataTable.Columns.Add("LastChangedDate", typeof(DateTime));
            dataTable.Columns.Add("DateCreated", typeof(DateTime));
            dataTable.Columns.Add("TypeName", typeof(string));
            dataTable.Columns.Add("SharingInfo", typeof(string));
            dataTable.Columns.Add("ItemID", typeof(int));
            dataTable.Columns.Add("AccessFrom", typeof(string));
            dataTable.Columns.Add("ParentNewsletterId", typeof(long));
            dataTable.Columns.Add("DossierType", typeof(string));
        }

        #endregion
    }
}