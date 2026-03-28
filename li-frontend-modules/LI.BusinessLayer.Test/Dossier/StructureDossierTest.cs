using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using LI.Core.Extensions;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Test class for structure dossier functionality
    /// </summary>
    [TestClass]
    public class StructureDossierTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IStructureDossier _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierDocRepository.SetupAllProperties();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierAuthorization.SetupAllProperties();
            _target = new StructureDossier("LI", _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierAuthorization.Object)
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
        /// Scenario: SubDossier details for move functionality.
        /// Expectation: Method should return subdossier list and depth of the selected subdossier for move. 
        ///</summary>
        [TestMethod]
        public void GetSubDossierDetailsForMoveTest()
        {
            //Arrange 
            const long dossierId = 1981;
            const long subDossierId = 52854;
            var expectedResult = Common.TestData.SubDossierDataSet;
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(Common.TestData.SubDossierDataSet);

            //Act
            var actual = _target.GetSubDossierDetailsForMove(dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(actual.SubDossierList);
            Assert.IsTrue(actual.SubDossierList.Count > 0);
            Assert.AreEqual(Convert.ToInt64(expectedResult.Tables[0].Rows[2]["HeaderId"], CultureInfo.InvariantCulture), actual.SubDossierList[3].Id, "HeaderIds are not equal");
            Assert.AreEqual(Convert.ToInt32(expectedResult.Tables[0].Rows[2]["ID"], CultureInfo.InvariantCulture), actual.SubDossierList[3].SubDossierDocumentId, "Ids are not equal");
            Assert.AreEqual(Convert.ToInt32(expectedResult.Tables[0].Rows[2]["Level"], CultureInfo.InvariantCulture), actual.SubDossierList[3].SubDossierLevel, "Levels are not equal");
            Assert.AreEqual(expectedResult.Tables[0].Rows[2]["Name"].ToString(), actual.SubDossierList[3].SubDossierTitle, "Names are not equal");
            Assert.AreEqual(3, actual.SubDossierDepth, "SubDossier depth are not equal");
        }

        /// <summary>
        /// Scenario: SubDossier details for move functionality of first level subdossier having subdossier inside upto 4 level.
        /// Expectation: Method should return subdossier list and depth of selected subdossier. 
        ///</summary>
        [TestMethod]
        public void GetSubDossierDetailsForMoveFirstLevelSubDossierTest()
        {
            //Arrange 
            const long dossierId = 1981;
            const long subDossierId = 52852;
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(Common.TestData.SubDossierDataSet);

            //Act
            var actual = _target.GetSubDossierDetailsForMove(dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubDossierList.Count > 0);
            Assert.AreEqual(4, actual.SubDossierDepth, "SubDossier depth are not equal");
        }

        /// <summary>
        /// Scenario: SubDossier details for move functionality for last level subdossier.
        /// Expectation: Method should return subdossier list and depth of selected dossier. 
        ///</summary>
        [TestMethod]
        public void GetSubDossierDetailsForMoveLastLevelSubDossierTest()
        {
            //Arrange 
            const long dossierId = 1981;
            const long subDossierId = 52856;
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(Common.TestData.SubDossierDataSet);

            //Act
            var actual = _target.GetSubDossierDetailsForMove(dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubDossierList.Count > 0);
            Assert.AreEqual(1, actual.SubDossierDepth, "SubDossier depth are not equal");
        }

        /// <summary>
        /// Scenario: SubDossier list for move document functionality with invalid dossierId.
        /// Expectation: Method should return null. 
        ///</summary>
        [TestMethod]
        public void GetSubDossierListForMoveDocumentInvalidDossierIdTest()
        {
            //Arrange 
            const long dossierId = 0;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(Common.TestData.EmptyTable);

            //Act
            var actual = _target.GetSubDossierDetailsForMove(dossierId, subDossierId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: SubDossier list for move document functionality sub Dossier Id.
        /// Expectation: Method should return subdossier depth as null. 
        ///</summary>
        [TestMethod]
        public void GetSubDossierListForMoveDocumentInvalidSubDossierIdTest()
        {
            //Arrange 
            const long dossierId = 1981;
            const long subDossierId = 0;
            _mockDossierRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(Common.TestData.SubDossierDataSet);

            //Act
            var actual = _target.GetSubDossierDetailsForMove(dossierId, subDossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubDossierList.Count > 0);
            Assert.IsNull(actual.SubDossierDepth);
        }

        /// <summary>
        /// Scenario: Check existing dossier list data 
        /// Expectation: Existing dossier list should not be empty 
        ///</summary>
        [TestMethod]
        public void GetExistingDossierListTest()
        {
            //Arrange 
            const int userId = 1;
            long? excludedDossierId = 1;
            const bool isCollection = true;
            const bool isOnlyNoteMove = true;
            var expectedResult = Common.TestData.ExistingDossiersResponse;
            _mockDossierRepository.Setup(x => x.GetExistingDossiers(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(Common.TestData.ExistingDossiers);

            //Act
            var actual = _target.GetExistingDossierList(userId, excludedDossierId, isCollection, isOnlyNoteMove);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExistingOtherDossiers, "Other dossiers list should be null");
            Assert.IsNotNull(actual.ExistingRecentDossiers, "Recent dossiers list should be null");
            Assert.AreEqual(expectedResult.ExistingOtherDossiers.Count, actual.ExistingOtherDossiers.Count, "Invalid Other dossiers count");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers.Count, actual.ExistingRecentDossiers.Count, "Invalid Recent dossiers count");
            Assert.AreEqual(expectedResult.ExistingOtherDossiers[0].DossierId, actual.ExistingOtherDossiers[0].DossierId, "Invalid other dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[0].DossierId, actual.ExistingRecentDossiers[0].DossierId, "Invalid first recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[1].DossierId, actual.ExistingRecentDossiers[1].DossierId, "Invalid second recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[2].DossierId, actual.ExistingRecentDossiers[2].DossierId, "Invalid third recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[3].DossierId, actual.ExistingRecentDossiers[3].DossierId, "Invalid fourth recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[4].DossierId, actual.ExistingRecentDossiers[4].DossierId, "Invalid fifth recent dossier");
        }


        /// <summary>
        /// Scenario: Check existing dossier list data when any level is missing in data
        /// Expectation: Existing dossier list should not be empty 
        ///</summary>
        [TestMethod]
        public void GetExistingDossierListMissingLevelTest()
        {
            //Arrange 
            const int userId = 1;
            long? excludedDossierId = 1;
            const bool isCollection = true;
            const bool isOnlyNoteMove = true;
            var expectedResult = Common.TestData.ExistingDossiersResponse;
            _mockDossierRepository.Setup(x => x.GetExistingDossiers(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ExistingDossiers);

            //Act
            var actual = _target.GetExistingDossierList(userId, excludedDossierId, isCollection, isOnlyNoteMove);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExistingOtherDossiers, "Other dossiers list should be null");
            Assert.IsNotNull(actual.ExistingRecentDossiers, "Recent dossiers list should be null");
            Assert.AreEqual(expectedResult.ExistingOtherDossiers.Count, actual.ExistingOtherDossiers.Count, "Invalid Other dossiers count");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers.Count, actual.ExistingRecentDossiers.Count, "Invalid Recent dossiers count");
            Assert.AreEqual(expectedResult.ExistingOtherDossiers[0].DossierId, actual.ExistingOtherDossiers[0].DossierId, "Invalid other dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[0].DossierId, actual.ExistingRecentDossiers[0].DossierId, "Invalid first recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[1].DossierId, actual.ExistingRecentDossiers[1].DossierId, "Invalid second recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[2].DossierId, actual.ExistingRecentDossiers[2].DossierId, "Invalid third recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[3].DossierId, actual.ExistingRecentDossiers[3].DossierId, "Invalid fourth recent dossier");
            Assert.AreEqual(expectedResult.ExistingRecentDossiers[4].DossierId, actual.ExistingRecentDossiers[4].DossierId, "Invalid fifth recent dossier");
        }

        /// <summary>
        /// Scenario: Get filtered sub dossier list when called from export dossier
        /// Expectation: Returns sub dossiers for which atleast one document exist under that subdossier or its child subdossier under which atleast one document exist.
        /// </summary>
        [TestMethod]
        public void RemoveEmptySubDossierWhenExportDossierCallTest()
        {
            //Arrange
            var document = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document { Id="150", DossierSearchInformation = new DossierSearchInformation {DossierSortingPriority = 3} },
                new Model.BusinessModel.SearchV2.Document { Id="151", DossierSearchInformation = new DossierSearchInformation {DossierSortingPriority = 6} }
            };

            //Act
            var actual = _target.RemoveEmptySubDossier(true, DossierHeaders, document);

            //Assert
            var expected = ResultantDossierHeader;
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Tables);
            Assert.AreEqual(actual.Tables[0].Rows.Count, expected.Tables[0].Rows.Count);
        }

        /// <summary>
        /// Scenario: Get sub dossier list when called from no export dossier call test.
        /// Expectation: Returns all sub dossiers.
        /// </summary>
        [TestMethod]
        public void RemoveEmptySubDossierWhenNoExportDossierCallTest()
        {
            //Arrange
            var document = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document { Id="150", DossierSearchInformation = new DossierSearchInformation {DossierSortingPriority = 3} },
                new Model.BusinessModel.SearchV2.Document { Id="151", DossierSearchInformation = new DossierSearchInformation {DossierSortingPriority = 6} }
            };

            //Act
            var actual = _target.RemoveEmptySubDossier(false, DossierHeaders, document);

            //Assert
            var expected = DossierHeaders;
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Tables);
            Assert.AreEqual(actual.Tables[0].Rows.Count, expected.Tables[0].Rows.Count);
        }

        /// <summary>
        /// Scenario: Test "FillArchiveDossier" 
        /// Expectation: Method should verified 
        ///</summary>
        [TestMethod]
        public void FillArchiveDossierTest()
        {
            //Arrange 
            const long dossierId = 1981;
            const long subDossierId = 52854;
            const bool isAllowDeletionAfterNewsletterSent = true;
            _mockDossierDocRepository.Setup(x => x.MoveToArchiveDossier(It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            _target.FillArchiveDossier(dossierId, subDossierId, isAllowDeletionAfterNewsletterSent);

            //Assert
            _mockDossierDocRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test "FillArchiveDossier" method when allow deletion after newsletter sent is false
        /// Expectation: Method should verified 
        ///</summary>
        [TestMethod]
        public void FillArchiveDossierWhenAllowDeletionAfterNewsletterSentIsFalseTest()
        {
            //Arrange 
            const long dossierId = 1981;
            const long subDossierId = 52854;
            const bool isAllowDeletionAfterNewsletterSent = false;
            _mockDossierDocRepository.Setup(x => x.CopyToArchiveDossier(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.ChangePublicDossierNote(It.IsAny<long>())).Verifiable();

            //Act
            _target.FillArchiveDossier(dossierId, subDossierId, isAllowDeletionAfterNewsletterSent);

            //Assert
            _mockDossierDocRepository.Verify();
            _mockDossierDocRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test the method Gets the existing dossiers count with dossiers.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetExistingDossiersCountWithDossiersTest()
        {
            //Arrange
            const int userId = 12;
            const long excludeDossierId = 2;
            const bool isOnlyNoteMove = false;
            const int dossierId = 7489;
            _mockDossierRepository.Setup(x => x.GetExistingDossiersCount(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(dossierId);

            //Act
            var actual = _target.GetExistingDossiersSummary(userId, excludeDossierId, isOnlyNoteMove);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.HasBookshelf);
            Assert.AreEqual(true, actual.HasDossier);
        }

        /// <summary>
        /// Scenario: Tests the method Gets the existing dossiers count with bookshelf.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetExistingDossiersCountWithBookshelfTest()
        {
            //Arrange
            const int userId = 12;
            const long excludeDossierId = 2;
            const bool isOnlyNoteMove = false;
            const int dossierId = 7489;
            _mockDossierRepository.Setup(x => x.GetExistingBookshelfCount(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(dossierId);

            //Act
            var actual = _target.GetExistingDossiersSummary(userId, excludeDossierId, isOnlyNoteMove);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.HasBookshelf);
            Assert.AreEqual(false, actual.HasDossier);
        }

        /// <summary>
        /// Scenario: Test the method for move dossier document. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentGeneralTypeTest()
        {
            //Arrange

            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DocumentId = "42424", DossierId = 8570, UserId = 101, SpecialType = DossierDocumentType.General, IsTopLevel = false, SubDossierDocumentId = null };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: Test the method for move dossier document with null request. 
        /// Expectation: Result should be no access status.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentRequestNullTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);

        }

        /// <summary>
        /// Scenario: Test the method for move dossier document with not authorize dossier. 
        /// Expectation: Result should be no access.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Un")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "UnAuthorized")]
        [TestMethod]
        public void MoveDossierDocumentUnAuthorizedDossierTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DocumentId = "42424", DossierId = 8570, UserId = 101, SpecialType = DossierDocumentType.General, IsTopLevel = false, SubDossierDocumentId = null };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);

        }

        /// <summary>
        /// Scenario: Test the method for move dossier document for sub dossier. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentSubDossierTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DossierId = 8570, SubDossierId = 34343, UserId = 101, SpecialType = null, IsTopLevel = false, SubDossierDocumentId = 2323 };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the method for move dossier document for top level document. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentTopLevelTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DossierId = 8570, SubDossierId = 34343, UserId = 101, SpecialType = null, IsTopLevel = true, SubDossierDocumentId = 2323 };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the method for move dossier document for top level sub dossier. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentTopLevelSubDossierTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DossierId = 8570, SubDossierId = -1, UserId = 101, SpecialType = null, IsTopLevel = true, SubDossierDocumentId = 2323 };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the method for move dossier document for top level sub dossier to inner level. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentTopLevelInnerDossierTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "323", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DossierId = 8570, SubDossierId = 323, UserId = 101, SpecialType = null, IsTopLevel = true, SubDossierDocumentId = 2323 };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the method for move dossier document for general dossier type. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentGeneralDossierTypeTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DossierId = 8570, SubDossierId = 34343, UserId = 101, SpecialType = null, IsTopLevel = false, SubDossierDocumentId = 323 };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: Test the method for move dossier document in sub dossier. 
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentSubDossierRegularDocumentTest()
        {
            //Arrange
            var moveDocuments = new List<MoveDossierDocument> { new MoveDossierDocument { Id = "1", SpecialType = DossierDocumentType.General }, new MoveDossierDocument { Id = "42424", SpecialType = DossierDocumentType.General } };
            var request = new MoveDossierDocumentRequest { DossierId = 8570, SubDossierId = 34343, UserId = 101, SpecialType = null, IsTopLevel = false, SubDossierDocumentId = 3231 };
            request.Documents.AddRange(moveDocuments);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<long>())).Returns(GetDossierData);

            //Act
            var actual = _target.MoveDossierDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);

        }

        #endregion

        #region TestData 

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <returns>Return dossier details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetDossierData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("DocumentID", typeof(string));
            table.Columns.Add("DossierHeaderID", typeof(long));
            table.Columns.Add("SortingPrio", typeof(int));
            var row = table.NewRow();
            row["ID"] = 323;
            row["DocumentID"] = "42424";
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            row = table.NewRow();
            row["ID"] = 3231;
            row["DocumentID"] = "424241";
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            row = table.NewRow();
            row["ID"] = 323;
            row["DocumentID"] = "4244424";
            row["DossierHeaderID"] = 2424;
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            row = table.NewRow();
            row["ID"] = 65656;
            row["DocumentID"] = "42444234";
            row["DossierHeaderID"] = 24324;
            row["SortingPrio"] = 33;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the existing dossiers.
        /// </summary>
        /// <value>
        /// The existing dossiers.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public static DataSet ExistingDossiers
        {
            get
            {
                var existingDossierData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dossierList = new DataTable("DossierList") { Locale = CultureInfo.InvariantCulture };
                dossierList.Columns.Add("ID");
                dossierList.Columns.Add("Name");
                dossierList.Columns.Add("DisplayName");
                dossierList.Columns.Add("LastChangedDate");
                dossierList.Columns.Add("Remarks");
                dossierList.Rows.Add(1984, "dossier 1", "dossier 1", "5/19/2015", "");
                dossierList.Rows.Add(1985, "dossier 2", "dossier 2", "5/18/2015", "");
                dossierList.Rows.Add(1986, "dossier 3", "dossier 3", "5/17/2015", "");
                dossierList.Rows.Add(1987, "dossier 4", "dossier 4", "5/16/2015", "");
                dossierList.Rows.Add(1988, "dossier 5", "dossier 5", "5/15/2015", "");
                dossierList.Rows.Add(1989, "dossier 6", "dossier 6", "5/14/2015", "");
                var subDossierList = new DataTable("SubDossierList") { Locale = CultureInfo.InvariantCulture };
                subDossierList.Columns.Add("DossierId");
                subDossierList.Columns.Add("DossierName");
                subDossierList.Columns.Add("DossierHeaderID");
                subDossierList.Columns.Add("DossierHeaderName");
                subDossierList.Columns.Add("SortingPrio");
                subDossierList.Columns.Add("DossierDocID");
                subDossierList.Columns.Add("Level");
                subDossierList.Columns.Add("Name");
                subDossierList.Rows.Add(1985, "dossier 2", 1675, "h1", 1, 54459, 2);
                subDossierList.Rows.Add(1985, "dossier 2", 1670, "h111", 1, 54455, 3);
                subDossierList.Rows.Add(1985, "dossier 2", 1671, "h1111", 2, 54451, 2);
                subDossierList.Rows.Add(1984, "dossier 1", 1674, "h2", 2, 54458, 1);
                subDossierList.Rows.Add(1984, "dossier 1", 1681, "h4", 3, 54460, 1);
                subDossierList.Rows.Add(1984, "dossier 1", 1689, "h5", 4, 54461, 3);
                subDossierList.Rows.Add(1984, "dossier 1", 1699, "h11", 11, 54487, 4);
                subDossierList.Rows.Add(1984, "dossier 1", 1690, "h12", 11, 54488, 4);
                subDossierList.Rows.Add(1984, "dossier 1", 1698, "h22", 12, 54417, 4);
                subDossierList.Rows.Add(1984, "dossier 1", 1673, "h3", 13, 54445, 1);
                existingDossierData.Tables.Add(dossierList);
                existingDossierData.Tables.Add(subDossierList);
                return existingDossierData;
            }
        }

        /// <summary>
        /// Gets the dossier headers.
        /// </summary>
        /// <value>
        /// The dossier headers.
        /// </value>
        public static DataSet DossierHeaders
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
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Level", typeof(int));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DID", typeof(long));
                dataTable.Columns.Add("dossierHeaderId", typeof(long));
                dataTable.Columns.Add("AlertName", typeof(string));
                dataTable.Columns.Add("NewResults", typeof(string));

                var row = dataTable.NewRow();
                row["ID"] = 146;
                row["Name"] = "1";
                row["Level"] = 1;
                row["SortingPrio"] = 1;
                row["DID"] = 54493;
                row["dossierHeaderId"] = 146;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 443;
                row["Name"] = "1.1";
                row["Level"] = 2;
                row["SortingPrio"] = 2;
                row["DID"] = 54495;
                row["dossierHeaderId"] = 443;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 774;
                row["Name"] = "1.1.1";
                row["Level"] = 3;
                row["SortingPrio"] = 4;
                row["DID"] = 54496;
                row["dossierHeaderId"] = 774;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 123;
                row["Name"] = "2";
                row["Level"] = 1;
                row["SortingPrio"] = 5;
                row["DID"] = 54497;
                row["dossierHeaderId"] = 123;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);

                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the resultant dossier header.
        /// </summary>
        /// <value>
        /// The resultant dossier header.
        /// </value>
        public static DataSet ResultantDossierHeader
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
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Level", typeof(int));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DID", typeof(long));
                dataTable.Columns.Add("dossierHeaderId", typeof(long));
                dataTable.Columns.Add("AlertName", typeof(string));
                dataTable.Columns.Add("NewResults", typeof(string));

                var row = dataTable.NewRow();
                row["ID"] = 146;
                row["Name"] = "1";
                row["Level"] = 1;
                row["SortingPrio"] = 1;
                row["DID"] = 54493;
                row["dossierHeaderId"] = 146;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 443;
                row["Name"] = "1.1";
                row["Level"] = 2;
                row["SortingPrio"] = 2;
                row["DID"] = 54495;
                row["dossierHeaderId"] = 443;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 123;
                row["Name"] = "2";
                row["Level"] = 1;
                row["SortingPrio"] = 5;
                row["DID"] = 54497;
                row["dossierHeaderId"] = 123;
                row["AlertName"] = "";
                row["NewResults"] = "";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        #endregion

    }
}