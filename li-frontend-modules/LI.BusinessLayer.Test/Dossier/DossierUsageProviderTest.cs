using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier usage provider test class
    /// </summary>
    [TestClass]
    public class DossierUsageProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierUsageProvider _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _target = new DossierUsageProvider(subSiteCode, _mockDossierRepository.Object, _mockDossierDocTagRepository.Object, _mockDossierDocRepository.Object)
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
        /// Scenario: Test "GetRelatedDossiers" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetRelatedDossiersTest()
        {
            //Arrange
            const int userId = 11109;
            const string documentId = "6353622";
            _mockDossierRepository.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns(RelatedDossiers);

            //Act
            var actual = _target.GetRelatedDossiers(userId, documentId);

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetRelatedDossiers" method when no data.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetRelatedDossiersWhenNoDataTest()
        {
            //Arrange
            const int userId = 11109;
            const string documentId = "6353622";
            _mockDossierRepository.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetRelatedDossiers(userId, documentId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetAssociatedTags" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAssociatedTagsTest()
        {
            //Arrange
            const int dossierId = 333;
            const string documentId = "6353622";
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("TagName", typeof(string));
            var row = table.NewRow();
            row["TagName"] = "Test1";
            table.Rows.Add(row);
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            data.Tables.Add(table);
            data.AcceptChanges();
            _mockDossierDocTagRepository.Setup(x => x.GetAssociatedTags(It.IsAny<long>(), It.IsAny<string>())).Returns(data);

            //Act
            var actual = _target.GetAssociatedTags(dossierId, documentId);

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAssociatedTags" method when no data.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAssociatedTagsWhenNoDataTest()
        {
            //Arrange
            const int dossierId = 333;
            const string documentId = "6353622";
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("TagName", typeof(string));
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            data.Tables.Add(table);
            data.AcceptChanges();
            _mockDossierDocTagRepository.Setup(x => x.GetAssociatedTags(It.IsAny<long>(), It.IsAny<string>())).Returns(data);

            //Act
            var actual = _target.GetAssociatedTags(dossierId, documentId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetDossierDocIdByDocumentId" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetDossierDocIdByDocumentIdTest()
        {
            //Arrange
            const int dossierId = 333;
            const string documentId = "6353622";
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(4443);

            //Act
            var actual = _target.GetDossierDocIdByDocumentId(dossierId, documentId);

            //Assert
            Assert.AreEqual(4443, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the related dossiers.
        /// </summary>
        /// <value>
        /// The related dossiers.
        /// </value>
        private static DataSet RelatedDossiers
        {
            get
            {
                var relatedDossiers = new DataSet("RelatedDossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var relatedDossier = new DataTable("RelatedDossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                relatedDossier.Clear();
                relatedDossier.Columns.Add("DossierId", typeof(long));
                relatedDossier.Columns.Add("DossierName", typeof(string));
                relatedDossier.Columns.Add("DocumentAddedDate", typeof(DateTime));
                var subSiteDataRow = relatedDossier.NewRow();
                subSiteDataRow["DossierId"] = 242;
                subSiteDataRow["DossierName"] = "Test1";
                subSiteDataRow["DocumentAddedDate"] = DBNull.Value;
                relatedDossier.Rows.Add(subSiteDataRow);
                relatedDossiers.Tables.Add(relatedDossier);
                return relatedDossiers;
            }
        }

        #endregion
    }
}