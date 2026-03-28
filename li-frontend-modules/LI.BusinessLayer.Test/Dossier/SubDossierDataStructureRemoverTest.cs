using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Sub dossier data structure remover test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubDossierDataStructureRemoverTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubDossierDataStructureRemover _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SubDossierDataStructureRemover(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Test "PrepareSubDossierDataStructure" method with null request.
        /// Expectation: Result should return empty dossier document structure.
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureWithNullRequestTest()
        {
            //Act
            var actual = _target.PrepareSubDossierDataStructure(null, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method with sub-dossier having documents with attached note and stand alone note.
        /// Expectation: Result should return dossier document structure with update/delete operation.
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureTest()
        {
            //Arrange
            var subDossierRequest = new DeleteSubDossierRequest
            {
                DossierId = 7221,
                DossierDocumentId = 348146,
                UserId = 1
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.AreEqual(DossierDocuments.ElementAt(0).DocumentType, actual.ElementAt(0).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(0).HeaderName, actual.ElementAt(0).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(0).Level, actual.ElementAt(0).Level);
            Assert.AreEqual(DossierDocuments.ElementAt(0).SortingPriority, actual.ElementAt(0).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Update, actual.ElementAt(0).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(1).DocumentType, actual.ElementAt(1).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(1).HeaderName, actual.ElementAt(1).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(1).Level, actual.ElementAt(1).Level);
            Assert.AreEqual(DossierDocuments.ElementAt(1).SortingPriority, actual.ElementAt(1).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Update, actual.ElementAt(1).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(2).DocumentType, actual.ElementAt(2).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(2).HeaderName, actual.ElementAt(2).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(2).Level, actual.ElementAt(2).Level);
            Assert.AreEqual(DossierDocuments.ElementAt(2).SortingPriority, actual.ElementAt(2).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Delete, actual.ElementAt(2).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(3).DocumentType, actual.ElementAt(3).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(3).HeaderName, actual.ElementAt(3).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(3).Level, actual.ElementAt(3).Level);
            Assert.AreEqual(SubDossierOperation.Delete, actual.ElementAt(3).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(4).DocumentType, actual.ElementAt(4).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(4).HeaderName, actual.ElementAt(4).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(4).Level, actual.ElementAt(4).Level);
            Assert.AreEqual(3, actual.ElementAt(4).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Delete, actual.ElementAt(4).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(5).DocumentType, actual.ElementAt(5).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(5).HeaderName, actual.ElementAt(5).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(5).Level, actual.ElementAt(5).Level);
            Assert.AreEqual(3, actual.ElementAt(5).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Delete, actual.ElementAt(5).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(6).DocumentType, actual.ElementAt(6).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(6).HeaderName, actual.ElementAt(6).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(6).Level, actual.ElementAt(6).Level);
            Assert.AreEqual(3, actual.ElementAt(6).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Delete, actual.ElementAt(6).Operation);
            Assert.AreEqual(DossierDocuments.ElementAt(7).DocumentType, actual.ElementAt(7).DocumentType);
            Assert.AreEqual(DossierDocuments.ElementAt(7).HeaderName, actual.ElementAt(7).HeaderName);
            Assert.AreEqual(DossierDocuments.ElementAt(7).Level, actual.ElementAt(7).Level);
            Assert.AreEqual(3, actual.ElementAt(7).SortingPriority);
            Assert.AreEqual(SubDossierOperation.Update, actual.ElementAt(7).Operation);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierData> DossierDocuments => new List<DossierData>
                {
                    new DossierData
                    {
                        SortingPriority = 1,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3196964",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 348116
                    },
                    new DossierData
                    {
                        SortingPriority = 2,
                        HeaderName = "sd3",
                        Level = 1,
                        DossierItemId = "2032",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 348152
                    },
                    new DossierData
                    {
                        SortingPriority = 3,
                        HeaderName = "sd",
                        Level = 1,
                        DossierItemId = "3145",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 348146
                    },
                    new DossierData
                    {
                        SortingPriority = 4,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3196965",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 348149
                    },
                    new DossierData
                    {
                        SortingPriority = 5,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "7035",
                        DocumentType = DossierDocumentType.Note,
                        DossierDocumentId = 348148
                    },
                    new DossierData
                    {
                        SortingPriority = 6,
                        HeaderName = "sd1",
                        Level = 2,
                        DossierItemId = "1538",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 348147
                    },
                    new DossierData
                    {
                        SortingPriority = 7,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3196970",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 348150
                    },
                    new DossierData
                    {
                        SortingPriority = 8,
                        HeaderName = "sdd",
                        Level = 1,
                        DossierItemId = "3476",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 348151
                    }
                };

        #endregion

    }
}
