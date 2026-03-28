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
    /// Sub dossier data structure updater test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubDossierDataStructureUpdaterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubDossierDataStructureUpdater _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SubDossierDataStructureUpdater(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Test "PrepareSubDossierDataStructure" method to move sub-dossier at root level top.
        /// Expectation: Selected sub-dossier document moved to root level top. 
        /// </summary>
        [TestMethod]
        public void MoveSubDossierAtRootLevelTop()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282164,
                DossierId = 7160,
                IsReorderSubDossier = true,
                ParentDossierDocumentId = 0,
                Position = MoveSubDossierPosition.Before,
                ReferenceId = 0,
                UserId = 113720
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocumentType.General, actual.ElementAt(0).DocumentType);
            Assert.AreEqual(0, actual.ElementAt(0).Level);
            Assert.AreEqual(1, actual.ElementAt(0).SortingPriority);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(1).DocumentType);
            Assert.AreEqual(1, actual.ElementAt(1).Level);
            Assert.AreEqual(2, actual.ElementAt(1).SortingPriority);
            Assert.AreEqual(282164, actual.ElementAt(1).DossierDocumentId);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to move sub-dossier at root level except top.
        /// Expectation: Selected sub-dossier document moved at root level except top. 
        /// </summary>
        [TestMethod]
        public void MoveSubDossierAtRootLevelExceptTop()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282164,
                DossierId = 7160,
                IsReorderSubDossier = true,
                ParentDossierDocumentId = 0,
                Position = MoveSubDossierPosition.After,
                ReferenceId = 282166,
                UserId = 113720
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(1).DocumentType);
            Assert.AreEqual(1, actual.ElementAt(1).Level);
            Assert.AreEqual(2, actual.ElementAt(1).SortingPriority);
            Assert.AreEqual(282166, actual.ElementAt(1).DossierDocumentId);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(3).DocumentType);
            Assert.AreEqual(1, actual.ElementAt(3).Level);
            Assert.AreEqual(4, actual.ElementAt(3).SortingPriority);
            Assert.AreEqual(282164, actual.ElementAt(3).DossierDocumentId);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to move sub-dossier at same level top except root level.
        /// Expectation: Selected sub-dossier document moved at same level top except root level.
        /// </summary>
        [TestMethod]
        public void MoveSubDossierAtSameLevelTopExceptRootLevelTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282171,
                DossierId = 7160,
                IsReorderSubDossier = true,
                ParentDossierDocumentId = 282164,
                Position = MoveSubDossierPosition.First,
                ReferenceId = 0,
                UserId = 113720
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocumentType.General, actual.ElementAt(6).DocumentType);
            Assert.AreEqual(0, actual.ElementAt(6).Level);
            Assert.AreEqual(7, actual.ElementAt(6).SortingPriority);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(7).DocumentType);
            Assert.AreEqual(2, actual.ElementAt(7).Level);
            Assert.AreEqual(8, actual.ElementAt(7).SortingPriority);
            Assert.AreEqual(282171, actual.ElementAt(7).DossierDocumentId);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to move sub-dossier at same level bottom except root level.
        /// Expectation: Selected sub-dossier document moved at same level bottom except root level
        /// </summary>
        [TestMethod]
        public void MoveSubDossierAtSameLevelBottomExceptRootLevelTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282173,
                DossierId = 7160,
                IsReorderSubDossier = true,
                ParentDossierDocumentId = 282164,
                Position = MoveSubDossierPosition.After,
                ReferenceId = 282171,
                UserId = 113720
            };
            
            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(9).DocumentType);
            Assert.AreEqual(2, actual.ElementAt(9).Level);
            Assert.AreEqual(10, actual.ElementAt(9).SortingPriority);
            Assert.AreEqual(282171, actual.ElementAt(9).DossierDocumentId);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(11).DocumentType);
            Assert.AreEqual(2, actual.ElementAt(11).Level);
            Assert.AreEqual(12, actual.ElementAt(11).SortingPriority);
            Assert.AreEqual(282173, actual.ElementAt(11).DossierDocumentId);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to move sub-dossier between two different level except root level top.
        /// Expectation: Selected sub-dossier document moved between two different level except root level top.
        /// </summary>
        [TestMethod]
        public void MoveBetweenTwoDifferentLevelExceptRootLevelTopTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282171,
                DossierId = 7160,
                IsReorderSubDossier = true,
                ParentDossierDocumentId = 282166,
                Position = MoveSubDossierPosition.Last,
                ReferenceId = 282166,
                UserId = 113720
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(1).DocumentType);
            Assert.AreEqual(1, actual.ElementAt(1).Level);
            Assert.AreEqual(2, actual.ElementAt(1).SortingPriority);
            Assert.AreEqual(282166, actual.ElementAt(1).DossierDocumentId);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(3).DocumentType);
            Assert.AreEqual(2, actual.ElementAt(3).Level);
            Assert.AreEqual(4, actual.ElementAt(3).SortingPriority);
            Assert.AreEqual(282171, actual.ElementAt(3).DossierDocumentId);
        }

        /// <summary>
        /// Scenario: Test "PrepareSubDossierDataStructure" method to move sub-dossier.
        /// Expectation: Selected sub-dossier document moved at last.
        /// </summary>
        [TestMethod]
        public void PrepareSubDossierDataStructureTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282166,
                DossierId = 7160,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 282164,
                Position = MoveSubDossierPosition.Last,
                ReferenceId = 282164,
                UserId = 113720
            };

            //Act
            var actual = _target.PrepareSubDossierDataStructure(subDossierRequest, DossierDocuments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(3).DocumentType);
            Assert.AreEqual(1, actual.ElementAt(3).Level);
            Assert.AreEqual(4, actual.ElementAt(3).SortingPriority);
            Assert.AreEqual(282164, actual.ElementAt(3).DossierDocumentId);
            Assert.AreEqual(DossierDocumentType.Header, actual.ElementAt(13).DocumentType);
            Assert.AreEqual(2, actual.ElementAt(13).Level);
            Assert.AreEqual(14, actual.ElementAt(13).SortingPriority);
            Assert.AreEqual(282166, actual.ElementAt(13).DossierDocumentId);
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
                        DossierItemId = "2896853",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282167
                    },
                    new DossierData
                    {
                        SortingPriority = 2,
                        HeaderName = "3",
                        Level = 1,
                        DossierItemId = "306",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282166
                    },
                    new DossierData
                    {
                        SortingPriority = 3,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3128364",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282170
                    },
                    new DossierData
                    {
                        SortingPriority = 4,
                        HeaderName = "2",
                        Level = 1,
                        DossierItemId = "305",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282165
                    },
                    new DossierData
                    {
                        SortingPriority = 5,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3128363",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282169
                    },
                    new DossierData
                    {
                        SortingPriority = 6,
                        HeaderName = "1",
                        Level = 1,
                        DossierItemId = "146",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282164
                    },
                    new DossierData
                    {
                        SortingPriority = 7,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3110431",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282168
                    },
                    new DossierData
                    {
                        SortingPriority = 8,
                        HeaderName = "1.3",
                        Level = 2,
                        DossierItemId = "1171",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282173
                    },
                    new DossierData
                    {
                        SortingPriority = 9,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "2933432",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282176
                    },
                    new DossierData
                    {
                        SortingPriority = 10,
                        HeaderName = "1.1.1",
                        Level = 3,
                        DossierItemId = "774",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282194
                    },
                    new DossierData
                    {
                        SortingPriority = 11,
                        HeaderName = "1.2",
                        Level = 2,
                        DossierItemId = "1141",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282172
                    },
                    new DossierData
                    {
                        SortingPriority = 12,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "2930193",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282175
                    },
                    new DossierData
                    {
                        SortingPriority = 13,
                        HeaderName = "1.1",
                        Level = 2,
                        DossierItemId = "443",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282171
                    },
                    new DossierData
                    {
                        SortingPriority = 14,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "2982310",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 282174
                    },
                    new DossierData
                    {
                        SortingPriority = 15,
                        HeaderName = "3",
                        Level = 2,
                        DossierItemId = "244",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 282203
                    }
                };

        #endregion
    }
}
