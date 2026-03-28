using System;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert selector dossier manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertSelectorDossierManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSelectorDossierManager _target;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _target = new AlertSelectorDossierManager("LI", _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierHeaderAlertMappingRepository.Object)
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
        /// Scenario: Method for verifying the dossier type collection. 
        /// Expectation: Result should be match with expected. 
        /// </summary>
        [TestMethod]
        public void IsDossierTypeCollectionTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.IsDossierTypeCollection(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test get dossier alert mapping method when request to get all mapped dossiers and sub-dossier mapped with alert.
        /// Expectation: Returns mapped dossiers and sub-dossiers which mapped with alert. 
        /// </summary>
        [TestMethod]
        public void GetDossierAlertMappingTest()
        {
            //Arrange
            const int alertId = 111;
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(DossierAlertMapping);

            //Act
            var actualDossierAlertMapping = _target.GetDossierAlertMapping(alertId);

            //Assert
            Assert.IsNotNull(actualDossierAlertMapping);
            Assert.AreEqual(2, actualDossierAlertMapping.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying add documents to solr.
        /// Expectation: UpdateAwarenessBox method should add bunch of documents in solr.
        /// </summary>
        [TestMethod]
        public void FillDossierDocumentWithAlertDocumentTest()
        {
            //Arrange
            var documents = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "1"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "2"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "3",
                    ResultDocumentType = ResultDocumentType.Catalog
                }
            };
            const int totalResults = 3;
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<long>())).Returns(new List<string> { "1" });
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(1);
            _mockDossierDocRepository.Setup(x => x.GetMinimumSortingPriorityForDossier(It.IsAny<long>())).Returns(1);
            _mockDossierDocRepository.Setup(x => x.AddDossierDocument(It.IsAny<Data.Entity.DossierDoc>()));
            _mockDossierDocRepository.Setup(x => x.GetDocumentsByDossierId(It.IsAny<long>())).Returns(DossierDocuments);
            _mockDossierDocRepository.Setup(x => x.UpdateDossierSortingPriority(It.IsAny<List<Data.Entity.DossierDoc>>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultCount(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.FillDossierDocumentWithAlertDocument(DossierAlertMapping, documents, totalResults, SearchType.Dossier);

            //Assert
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultCount(It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce);
        }



        /// <summary>
        /// Scenario: Test method for verifying add documents to solr.
        /// Expectation: UpdateAwarenessBox method should add bunch of documents in solr.
        /// </summary>
        [TestMethod]
        public void FillDossierDocumentWithAlertDocumentDuplicateTest()
        {
            //Arrange
            var documents = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "1"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "2"
                }
            };
            const int totalResults = 2;
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<long>())).Returns(new List<string> { "2" });
            _mockDossierDocRepository.SetupSequence(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(1).Returns(5001);
            _mockDossierDocRepository.Setup(x => x.GetMinimumSortingPriorityForDossier(It.IsAny<long>())).Returns(1);
            _mockDossierDocRepository.Setup(x => x.AddDossierDocument(It.IsAny<Data.Entity.DossierDoc>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.GetDocumentsByDossierId(It.IsAny<long>())).Returns(DossierDocument);
            _mockDossierDocRepository.Setup(x => x.UpdateDossierSortingPriority(It.IsAny<List<Data.Entity.DossierDoc>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultCount(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.FillDossierDocumentWithAlertDocument(DossierAlertMapping, documents, totalResults, SearchType.Dossier);

            //Assert
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultCount(It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: This test method is verifying the process of adding source and catalog documents to dossier.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SourceAndCatalogDossierDocumentTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<long>())).Returns(new List<string>());
            _mockDossierDocRepository.SetupSequence(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierDocRepository.Setup(x => x.GetMinimumSortingPriorityForDossier(It.IsAny<long>())).Returns(0);
            _mockDossierDocRepository.Setup(x => x.AddDossierDocument(It.IsAny<Data.Entity.DossierDoc>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.GetDocumentsByDossierId(It.IsAny<long>())).Returns(SourceAndCatalogDossierDocument);
            _mockDossierDocRepository.Setup(x => x.UpdateDossierSortingPriority(It.IsAny<List<Data.Entity.DossierDoc>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultCount(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.FillDossierDocumentWithAlertDocument(DossierSourceAndSourceAlertMapping, SourceAndCatalogDocuments, 3, SearchType.SourceAndCatalog);

            //Assert
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultCount(It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <value>
        /// The dossier alert mapping.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMapping
        {
            get
            {
                var dossierHeaderAlertMapping = new List<DossierHeaderAlertMappingDTO>
                {
                    new DossierHeaderAlertMappingDTO {ID = 111, DossierID = 4504, DossierHeaderID = 101},
                    new DossierHeaderAlertMappingDTO {ID = 111, DossierID = 4504, DossierHeaderID = null, SortingPriority = 1, HeaderDocumentId = 1}
                };
                return dossierHeaderAlertMapping;
            }
        }

        /// <summary>
        /// Gets the dossier document.
        /// </summary>
        /// <value>
        /// The dossier document.
        /// </value>
        private static DataSet DossierDocument
        {
            get
            {
                var documents = new DataSet("Documents")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var document = new DataTable("Document")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                document.Clear();
                document.Columns.Add("ID", typeof(long));
                document.Columns.Add("DocumentID", typeof(string));
                document.Columns.Add("DossierHeaderID", typeof(long));
                document.Columns.Add("SortingPrio", typeof(int));
                var dataRow = document.NewRow();
                dataRow["ID"] = 1;
                dataRow["DocumentID"] = "1";
                dataRow["SortingPrio"] = -2;
                document.Rows.Add(dataRow);
                documents.Tables.Add(document);
                return documents;
            }
        }

        /// <summary>
        /// Gets the source and catalog dossier document.
        /// </summary>
        /// <value>
        /// The source and catalog dossier document.
        /// </value>
        private static DataSet SourceAndCatalogDossierDocument
        {
            get
            {
                var documents = new DataSet("Documents")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var document = new DataTable("Document")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                document.Clear();
                document.Columns.Add("ID", typeof(long));
                document.Columns.Add("DocumentID", typeof(string));
                document.Columns.Add("DossierHeaderID", typeof(long));
                document.Columns.Add("SortingPrio", typeof(int));
                var dataRow = document.NewRow();
                dataRow["ID"] = 1;
                dataRow["DocumentID"] = "123456";
                dataRow["SortingPrio"] = -5000;
                document.Rows.Add(dataRow);
                documents.Tables.Add(document);
                dataRow = document.NewRow();
                dataRow["ID"] = 2;
                dataRow["DocumentID"] = "Source-25";
                dataRow["SortingPrio"] = -4999;
                document.Rows.Add(dataRow);
                dataRow = document.NewRow();
                dataRow["ID"] = 3;
                dataRow["DocumentID"] = "Source-26";
                dataRow["SortingPrio"] = -4998;
                document.Rows.Add(dataRow);
                dataRow = document.NewRow();
                dataRow["ID"] = 4;
                dataRow["DocumentID"] = "Source-27";
                dataRow["SortingPrio"] = -4997;
                document.Rows.Add(dataRow);
                return documents;
            }
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static DataSet DossierDocuments
        {
            get
            {
                var documents = new DataSet("Documents")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var document = new DataTable("Document")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                document.Clear();
                document.Columns.Add("ID", typeof(long));
                document.Columns.Add("DocumentID", typeof(string));
                document.Columns.Add("DossierHeaderID", typeof(long));
                document.Columns.Add("SortingPrio", typeof(int));
                for (var i = 0; i < 52; i++)
                {
                    var dataRow = document.NewRow();
                    dataRow["ID"] = i;
                    dataRow["DocumentID"] = i.ToString(CultureInfo.InvariantCulture);
                    dataRow["DossierHeaderID"] = i;
                    dataRow["SortingPrio"] = -i;
                    document.Rows.Add(dataRow);
                }
                documents.Tables.Add(document);
                return documents;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <value>
        /// The dossier alert mapping.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierSourceAndSourceAlertMapping
        {
            get
            {
                var dossierHeaderAlertMapping = new List<DossierHeaderAlertMappingDTO>
                {
                    new DossierHeaderAlertMappingDTO {ID = 1917, DossierID = 8654, DossierHeaderID = null}
                };
                return dossierHeaderAlertMapping;
            }
        }

        /// <summary>
        /// Gets the source and catalog documents.
        /// </summary>
        /// <value>
        /// The source and catalog documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> SourceAndCatalogDocuments
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Timestamp = new DateTime(2021, 01, 01),
                        Id = "source-25",
                        ResultDocumentType = ResultDocumentType.Source
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Timestamp = new DateTime(2021, 01, 01),
                        Id = "source-26",
                        ResultDocumentType = ResultDocumentType.Source
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Timestamp = new DateTime(2021, 01, 01),
                        Id = "source-27",
                        ResultDocumentType = ResultDocumentType.Source
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Timestamp = new DateTime(2021, 01, 01),
                        Id = "123456",
                        ResultDocumentType = ResultDocumentType.Catalog
                    }
                };
                return documents;
            }
        }

        #endregion

    }
}
