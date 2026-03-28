using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert Writer test class
    /// </summary>
    [TestClass]
    public class AlertWriterDossierMapperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertWriterDossierMapper _target;

        /// <summary>
        /// The mock dossier alert mapping manager
        /// </summary>
        private Mock<IDossierAlertMappingManager> _mockDossierAlertMappingManager;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock dossier management
        /// </summary>
        private Mock<IDossierManagement> _mockDossierManagement;

        /// <summary>
        /// The mock sub dossier management
        /// </summary>
        private Mock<ISubDossierManagement> _mockSubDossierManagement;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>

        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockDossierAlertMappingManager = new Mock<IDossierAlertMappingManager>();
            _mockDossierManagement = new Mock<IDossierManagement>();
            _mockSubDossierManagement = new Mock<ISubDossierManagement>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertWriterDossierMapper(subSiteCode, _mockDossierAlertMappingManager.Object, _mockDossierManagement.Object, _mockSubDossierManagement.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockDossierLogger.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test method is verifying a process of un authorize newsletter alert request.
        /// Expectation: Expected result should be no access.
        /// </summary>
        [TestMethod]
        public void AlertDossierMappingTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                IsNewsletter = true,
                UserId = 1,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Lokale bekendmakingen - Dordrecht - 2-4-2019",
                    SortBy = TextSearchSortOrder.RelevanceDesc,
                    BreadCrumb = "Alle dossiers > test1606 > zoekterm:Lokale bekendmakingen - Dordrecht - 2-4-2019 > tag1 > -tag2 > Overheidspublicaties",
                    DossierId = 1
                },
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                    LinkedAlertNewsletterId = 1
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.Valid);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse
            {
                DossierId = 1,
                Status = ResponseStatus.Success
            });

            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying a dossier creation process.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [TestMethod]
        public void CleanupDossierHeaderAlertMappingTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Id = 1001,
                Name = "Alert-1",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Basic,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails> { new DossierAlertMappingDetails { LinkedAlertNewsletterId = 1, DossierId = 1 } }
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierHeaderAlertMappingIds(It.IsAny<ICollection<int>>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierHeaderAlertMappingIds(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteDossierHeaderAlertMappingIds(It.IsAny<ICollection<int>>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying a dossier creation process.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [TestMethod]
        public void SaveAlertDossierCreationTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                IsNewsletter = true,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.Valid);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse
            {
                DossierId = 1,
                Status = ResponseStatus.Success
            });

            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying saving of dossier alert mapping.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [TestMethod]
        public void SaveDossierHeaderAlertMappingTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                IsNewsletter = true,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.SaveDossierHeaderAlertMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.SaveDossierHeaderAlertMapping(request.MappedAlertDossiers, request.UserId, 1);

            //Assert
            _mockDossierAlertMappingManager.Verify(x => x.SaveDossierHeaderAlertMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method is verifying a dossier sub creation process.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SaveAlertSubDossierCreationTest()
        {
            //Arrange

            var request = new SaveAlertRequest
            {
                Name = "Alert-2",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails>(),
                IsNewsletter = true
            };
            request.Filters.AddRange(new List<string> { string.Concat(CustomNavigations.DossierTags, ":", "789$$741"), string.Concat("-", CustomNavigations.DossierTags, ":", "781") });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                    LinkedAlertNewsletterId = 1,
                    SubDossierName = "SubDossier-y"
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.Valid);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse
            {
                DossierId = 1,
                Status = ResponseStatus.Success
            });
            _mockSubDossierManagement.Setup(x => x.CreateSubDossier(It.IsAny<CreateSubDossierRequest>())).Returns(new CreateSubDossierResponse
            {
                Status = ResponseStatus.Success,
                DossierDocumentId = 1,
                DossierHeaderId = 1
            });


            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response status should be same");
        }


        /// <summary>
        /// Scenario: Test method is verifying a process of unauthorized newsletter alert request.
        /// Expectation: Expected result should be no access.
        /// </summary>
        [TestMethod]
        public void SaveAlertDossierUnauthorizedTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                IsNewsletter = true,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                    LinkedAlertNewsletterId = 1
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.NoAccess);

            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }


        /// <summary>
        /// Scenario: Test method is verifying a dossier creation process.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [TestMethod]
        public void SaveAlertMaxDossiersReachedTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                IsNewsletter = true,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.Valid);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse
            {
                Status = ResponseStatus.MaxDossiersReached
            });


            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxDossiersReached, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario:Test method is verifying a sub dossier duplication name process.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SaveAlertSubDossierCreationDuplicateDossierNameTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                Name = "Alert-2",
                Frequency = "D",
                IsEmail = true,
                SearchType = SearchType.Dossier,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                MappedAlertDossiers = new List<DossierAlertMappingDetails>(),
                IsNewsletter = true
            };
            request.Filters.AddRange(new List<string> { string.Concat(CustomNavigations.DossierTags, ":", "789$$741"), string.Concat("-", CustomNavigations.DossierTags, ":", "781") });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                    LinkedAlertNewsletterId = 1,
                    SubDossierName = "SubDosiser-y"
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.Valid);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse
            {
                DossierId = 1,
                Status = ResponseStatus.Success
            });
            _mockSubDossierManagement.Setup(x => x.CreateSubDossier(It.IsAny<CreateSubDossierRequest>())).Returns(new CreateSubDossierResponse
            {
                Status = ResponseStatus.DuplicateDossierName,

            });

            //Act
            var actual = _target.ProcessDossierMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDossierName, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying logging of deletion of dossier alert mapping.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [TestMethod]
        public void LogDeleteDossierAlertMappingTest()
        {
            //Arrange
            var dossierHeaderAlertMappings = new List<DossierHeaderAlertMappingDTO>
            {
                new DossierHeaderAlertMappingDTO { DossierID = 1, DossierHeaderID = 1, AlertID = 1 },
                new DossierHeaderAlertMappingDTO { DossierID = 2, DossierHeaderID = 2, AlertID = 2 }
            };
            const int alertId = 1;
            const int userId = 1;
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            _target.LogDeleteDossierAlertMapping(dossierHeaderAlertMappings, alertId, userId);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier alert mapping list.
        /// </summary>
        /// <value>
        /// The dossier alert mapping list.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMappingList => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO { DossierID = 1, DossierHeaderID = 1, AlertID = 1 },
            new DossierHeaderAlertMappingDTO { DossierID = 2, DossierHeaderID = 2, AlertID = 2 }
        };

        #endregion
    }
}
