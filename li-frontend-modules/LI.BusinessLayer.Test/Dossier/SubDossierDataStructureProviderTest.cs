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
    /// Sub dossier data structure provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubDossierDataStructureProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubDossierDataStructureProvider _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SubDossierDataStructureProvider(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Test "PrepareSubDossierDataStructure" method with new sub-dossier.
        /// Expectation: Result should return dossier document structure with new sub-dossier.
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments, "sub-dossier1");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.AreEqual("sub-dossier1", actual.ElementAt(3).HeaderName);
            Assert.AreEqual(SubDossierOperation.Create, actual.ElementAt(3).Operation);
            Assert.AreEqual(1, actual.ElementAt(3).Level);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to plug new sub-dossier on parent sub dossier.
        /// Expectation: Result should return dossier document structure, sub dossier is created in parent sub dossier and re-arrange sorting priority. 
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureWithParentDossierDocumentIdTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1,
                ParentDossierDocumentId = 273396
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments, "sub-dossier1");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.AreEqual("sub-dossier1", actual.ElementAt(6).HeaderName);
            Assert.AreEqual(SubDossierOperation.Create, actual.ElementAt(6).Operation);
            Assert.AreEqual(2, actual.ElementAt(6).Level);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to add sub-dossier on first level after note.
        /// Expectation: Result should be matched with expectation, sub dossier is added after note and rearrange sorting priority. 
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureWithNoteTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierNoteData, "sub-dossier1");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("sub-dossier1", actual.ElementAt(1).HeaderName);
            Assert.AreEqual(SubDossierOperation.Create, actual.ElementAt(1).Operation);
            Assert.AreEqual(1, actual.ElementAt(1).Level);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to add sub-dossier on parent sub-dossier.
        /// Expectation: Result should be matched with expectation, sub dossier is added in sub dossier.  
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureWithParentSubDossierTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1,
                ParentDossierDocumentId = 273397
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, SubDossierData, "sub-dossier1");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("sub-dossier1", actual.ElementAt(1).HeaderName);
            Assert.AreEqual(SubDossierOperation.Create, actual.ElementAt(1).Operation);
            Assert.AreEqual(2, actual.ElementAt(1).Level);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to add sub-dossier with empty dossier data.
        /// Expectation: Result should be matched with expectation, sub dossier is added on first level and re-arrange sorting priority. 
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureWithNullDossierDataTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, null, "sub-dossier1");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("sub-dossier1", actual.ElementAt(0).HeaderName);
            Assert.AreEqual(SubDossierOperation.Create, actual.ElementAt(0).Operation);
            Assert.AreEqual(1, actual.ElementAt(0).Level);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to add sub-dossier when max sub dossier level is reached.
        /// Expectation: Result should be matched with expectation, sub dossier is added and rearrange sorting priority. 
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureWithMaxLevelTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1,
                ParentDossierDocumentId = 273350
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, SubDossierMaxLevelData, "sub-dossier1");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual("sub-dossier1", actual.ElementAt(4).HeaderName);
            Assert.AreEqual(SubDossierOperation.Create, actual.ElementAt(4).Operation);
            Assert.AreEqual(4, actual.ElementAt(4).Level);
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
                        HeaderName = "Test",
                        Level = 0,
                        DossierItemId = "6388",
                        DocumentType = DossierDocumentType.Note,
                        DossierDocumentId = 273398
                    },
                    new DossierData
                    {
                        SortingPriority = 2,
                        HeaderName = "2885547 - Title",
                        Level = 0,
                        DossierItemId = "2885547",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 273390
                    },
                    new DossierData
                    {
                        SortingPriority = 3,
                        HeaderName = "2864873 - Title",
                        Level = 0,
                        DossierItemId = "2864873",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 273391
                    },
                    new DossierData
                    {
                        SortingPriority = 4,
                        HeaderName = "sd2",
                        Level = 1,
                        DossierItemId = "3068",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 273397
                    },
                    new DossierData
                    {
                        SortingPriority = 5,
                        HeaderName = "2886825 - Title",
                        Level = 0,
                        DossierItemId = "2886825",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 273400
                    },
                    new DossierData
                    {
                        SortingPriority = 6,
                        HeaderName = "sd1",
                        Level = 1,
                        DossierItemId = "3069",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 273396
                    },
                    new DossierData
                    {
                        SortingPriority = 7,

                        HeaderName = "sd1",
                        Level = 2,
                        DossierItemId = "3070",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 273401
                    }
                };

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <value>
        /// The dossier note data.
        /// </value>
        private static ICollection<DossierData> DossierNoteData => new List<DossierData>
                {
                    new DossierData
                    {
                        SortingPriority = 1,
                        HeaderName = "Test",
                        Level = 0,
                        DossierItemId = "6388",
                        DocumentType = DossierDocumentType.Note,
                        DossierDocumentId = 273398
                    }
                };

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        private static ICollection<DossierData> SubDossierData => new List<DossierData>
        {
            new DossierData
            {
                SortingPriority = 1,
                HeaderName = "sd2",
                Level = 1,
                DossierItemId = "3068",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273397
            }
        };

        /// <summary>
        /// Gets the sub dossier maximum level data.
        /// </summary>
        /// <value>
        /// The sub dossier maximum level data.
        /// </value>
        private static ICollection<DossierData> SubDossierMaxLevelData => new List<DossierData>
        {
            new DossierData
            {
                SortingPriority = 1,
                HeaderName = "sd2",
                Level = 1,
                DossierItemId = "3068",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273397
            },
            new DossierData
            {
                SortingPriority = 2,
                HeaderName = "sd3",
                Level = 2,
                DossierItemId = "3067",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273398
            },
            new DossierData
            {
                SortingPriority = 3,
                HeaderName = "sd4",
                Level = 3,
                DossierItemId = "3069",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273399
            },
            new DossierData
            {
            SortingPriority = 4,
            HeaderName = "sd5",
            Level = 4,
            DossierItemId = "3070",
            DocumentType = DossierDocumentType.Header,
            DossierDocumentId = 273350
            }
        };

        #endregion
    }
}
