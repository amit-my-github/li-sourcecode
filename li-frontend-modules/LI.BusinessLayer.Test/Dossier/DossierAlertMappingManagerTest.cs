using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier alert mapping manager test class.
    /// </summary>
    [TestClass]
    public class DossierAlertMappingManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierAlertMappingManager _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock dossier alert mapping unit of work
        /// </summary>
        private IDossierAlertMappingUnitOfWork _dossierAlertMappingUnitOfWork;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier header repository
        /// </summary>
        private Mock<IDossierHeaderRepository> _mockDossierHeaderRepository;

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
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierHeaderRepository = new Mock<IDossierHeaderRepository>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _dossierAlertMappingUnitOfWork = new DossierAlertMappingUnitOfWork(_mockAlertRepository.Object, _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockDossierHeaderRepository.Object);
            _target = new DossierAlertMappingManager("LI", _dossierAlertMappingUnitOfWork, _mockDossierAuthorization.Object, _mockAlertAuthorization.Object, _mockSubSiteInformation.Object, _mockDossierLogger.Object)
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
        /// Scenario: Test get alerts with sub dossier with null data request.
        /// Expectation: Returns null if request data is null.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithSubDossierWithNullRequestTest()
        {
            //Act
            var actual = _target.GetDossierAlertMapping(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get alerts with sub dossier method.
        /// Expectation: Returns alerts.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithSubDossierTest()
        {
            //Arrange
            const string subDossierName = "Test";
            var request = new DossierAlertMappingInformationRequest { DossierId = 1250, SubDossierId = 5451, UserId = 1 };
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetMappedAlerts(request.DossierId, request.SubDossierId)).Returns(MappedAlerts);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierName(request.SubDossierId.Value)).Returns(subDossierName);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceData);
            _mockAlertRepository.Setup(x => x.GetAlertsByUserId(request.UserId, 1)).Returns(Alerts);

            //Act
            var actual = _target.GetDossierAlertMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Alerts.Count > 0);
            Assert.AreEqual(1, actual.Alerts.Count);
            Assert.AreEqual(subDossierName, actual.DossierName);
        }

        /// <summary>
        /// Scenario: Test get alerts with sub dossier method.
        /// Expectation: Returns no alerts to be mapped with sub dossier.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithSubDossierWithNoMappedAlertsTest()
        {
            //Arrange
            const string subDossierName = "Test";
            var request = new DossierAlertMappingInformationRequest { DossierId = 1250, SubDossierId = 5451, UserId = 1 };
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetMappedAlerts(request.DossierId, request.SubDossierId)).Returns(MappedAlerts);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierName(request.SubDossierId.Value)).Returns(subDossierName);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceData);

            //Act
            var actual = _target.GetDossierAlertMapping(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Alerts.Count);
            Assert.IsNotNull(actual.LinkedAlerts.Count > 0);
            Assert.AreEqual(1, actual.LinkedAlerts.Count);
            Assert.AreEqual(subDossierName, actual.DossierName);
        }

        /// <summary>
        /// Scenario: Test save method with null data request.
        /// Expectation: Returns null if request data is null.
        /// </summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test save method.
        /// Expectation: Returns success status as a response with sub dossier documents.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            var request = new DossierAlertMappingRequest { MappedBy = 12362, DossierId = 1254 };
            request.LinkedAlerts.AddRange(LinkedAlerts);
            var dossierAlertMappingRequest = new DossierHeaderAlertMapping { AlertID = 1230, DossierID = 6582, DossierHeaderID = 2316, MappedBy = 114788, ConnectedOn = DateTime.Now, ID = 6523 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveMapping(It.IsAny<int>()));
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.IsAlertAlreadyExist(It.IsAny<long>(), It.IsAny<int>())).Returns(false);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.Save(dossierAlertMappingRequest));
            _mockDossierDocRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.DocumentData);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test Save method with invalid authorization.
        /// Expectation: Returns status no access with null sub dossier documents. 
        /// </summary>
        [TestMethod]
        public void SaveWithDossierAuthorizationTest()
        {
            //Arrange
            var request = new DossierAlertMappingRequest { MappedBy = 12362, DossierId = 1254 };
            request.LinkedAlerts.AddRange(LinkedAlerts);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test Save method with invalid authorization.
        /// Expectation: Returns status no access with null sub dossier documents. 
        /// </summary>
        [TestMethod]
        public void SaveWithAlertAuthorizationTest()
        {
            //Arrange
            var request = new DossierAlertMappingRequest { MappedBy = 12362, DossierId = 1254 };
            request.LinkedAlerts.AddRange(LinkedAlerts);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test Save method when alert already exists in data base table.
        /// Expectation: Returns status dossier alert mapping already exists. 
        /// </summary>
        [TestMethod]
        public void SaveWithAlreadyExistAlertTest()
        {
            //Arrange
            var request = new DossierAlertMappingRequest { MappedBy = 12362, DossierId = 1254 };
            request.LinkedAlerts.AddRange(LinkedAlerts);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.IsAlertAlreadyExist(It.IsAny<long>(), It.IsAny<int>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetSubDossiers(It.IsAny<long>())).Returns(SubDossiers);

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DossierHeaderAlertMappingAlreadyExist, actual.Status);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test Save method with no mapped alerts.
        /// Expectation: Returns status success. 
        /// </summary>
        [TestMethod]
        public void SaveWithNoMappedAlertTest()
        {
            //Arrange
            var request = new DossierAlertMappingRequest { MappedBy = 12362, DossierId = 1254 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetMappedAlerts(request.DossierId, request.SubDossierId)).Returns(MappedAlerts);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveMapping(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNull(actual.DocumentData);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveMapping(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying nullable check.
        /// Expectation: Expected response should be invalid. 
        /// </summary>
        [TestMethod]
        public void ValidateNullableAlertDossierMappingTest()
        {
            //Act
            var actual = _target.ValidateAlertDossierMapping(null, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response result should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying dossier authorization.
        /// Expectation: Expected response should be noaccess. 
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessTest()
        {
            //Arrange
            var dossierMapping = new List<DossierAlertMappingDetails>()
            {

                new DossierAlertMappingDetails()
                {
                    DossierName = "Dossier-y",
                    LinkedAlertNewsletterId = 0,
                    DossierId = 1
                }
            };
            _mockDossierRepository.Setup(x => x.GetDossierInformationByUserId(It.IsAny<int>())).Returns(
                new List<DossierDTO>() { new DossierDTO() { Name = "Dossier-x", ID = 1, DossierType = DossierType.Dossier } });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(false);

            //Act
            var actual = _target.ValidateAlertDossierMapping(dossierMapping, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response result should be same");

        }

        /// <summary>
        /// Scenario: Test method is verifying dossier authorization.
        /// Expectation: Expected response should be noaccess. 
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAlertAccessTest()
        {
            //Arrange
            var dossierMapping = new List<DossierAlertMappingDetails>()
            {

                new DossierAlertMappingDetails()
                {
                    DossierName = "Dossier-y",
                    LinkedAlertNewsletterId = 1,
                    DossierId = 1
                }
            };
            _mockDossierRepository.Setup(x => x.GetDossierInformationByUserId(It.IsAny<int>())).Returns(
                new List<DossierDTO>() { new DossierDTO() { Name = "Dossier-x", ID = 1, DossierType = DossierType.Dossier },new DossierDTO()
                {
                    ID = 2,Name = "Dossier-Collection-x",DossierType = DossierType.Collection
                } });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(false);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierHeaderAlertMapping(It.IsAny<int>())).Returns(new DossierHeaderAlertMappingDTO()
            { ID = 1, DossierHeaderID = 1, DossierID = 2, AlertID = 1 }
            );

            //Act
            var actual = _target.ValidateAlertDossierMapping(dossierMapping, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response result should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying and validating dossier alert mapping request.
        /// Expectation: Expected response should be valid. 
        /// </summary>
        [TestMethod]
        public void ValidateAlertDossierMappingTest()
        {
            //Arrange
            var dossierMapping = new List<DossierAlertMappingDetails>()
            {

                new DossierAlertMappingDetails()
                {
                    DossierName = "Dossier-y",
                    LinkedAlertNewsletterId = 1,
                    DossierId = 1
                }
            };
            _mockDossierRepository.Setup(x => x.GetDossierInformationByUserId(It.IsAny<int>())).Returns(
                new List<DossierDTO>() { new DossierDTO() { Name = "Dossier-x", ID = 1, DossierType = DossierType.Dossier },new DossierDTO()
                {
                    ID = 2,Name = "Dossier-Collection-x",DossierType = DossierType.Collection
                } });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierHeaderAlertMapping(It.IsAny<int>())).Returns(new DossierHeaderAlertMappingDTO()
            { ID = 1, DossierHeaderID = 1, DossierID = 2, AlertID = 1 }
            );

            //Act
            var actual = _target.ValidateAlertDossierMapping(dossierMapping, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response result should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying the test of saving mapping request.
        /// Expectation: Expected result should be same. 
        /// </summary>
        [TestMethod]
        public void SaveDossierHeaderAlertMappingTest()
        {
            //Arrange
            var dossierMapping = new List<DossierAlertMappingDetails>()
            {

                new DossierAlertMappingDetails()
                {
                    LinkedAlertNewsletterId = 1,
                    DossierId = 1,
                    SubDossierId = 1,
                }
            };
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.SaveDossierHeaderAlertMapping(It.IsAny<DossierHeaderAlertMapping>())).Returns(true);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            _target.SaveDossierHeaderAlertMapping(dossierMapping, 1, 1);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Test method is verifying the removal of dossier alert header mapping.
        /// Expectation: Expected result should be same. 
        /// </summary>
        [TestMethod]
        public void RemoveDossierHeaderAlertMappingTest()
        {
            //Arrange
            var dossierMapping = new List<DossierAlertMappingDetails>()
            {

                new DossierAlertMappingDetails
                {
                    LinkedAlertNewsletterId = 1,
                    DossierId = 1,
                    SubDossierId = 1,
                    IsDeleted = true
                }
            };
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierHeaderAlertMappingById(It.IsAny<int>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            _target.SaveDossierHeaderAlertMapping(dossierMapping, 1, 1);

            //Assert
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteDossierHeaderAlertMappingById(It.IsAny<int>()), Times.Exactly(1), "Method Call of SaveDossierHeaderAlertMapping should be same");
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of dossier alert header mapping.
        /// Expectation: Expected result should be same. 
        /// </summary>
        [TestMethod]
        public void GetDossierAlertMappingTest()
        {
            //Arrange
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(DossierAlertMapping);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetSubDossierDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(MappedSubDossiers);

            //Act
            var actual = _target.GetDossierAlertMapping(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of dossier alert header mapping.
        /// Expectation: Expected result count should be zero in case no dossier alert mapping exist. 
        /// </summary>
        [TestMethod]
        public void NoDossierAlertMappingExistTest()
        {
            //Arrange
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(new List<DossierHeaderAlertMappingDTO>());

            //Act
            var actual = _target.GetDossierAlertMapping(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the mapped alerts.
        /// </summary>
        /// <value>
        /// The mapped alerts.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> MappedAlerts => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO {DossierAlertMapId = 606, AlertName = "Test", AlertID = 9648, NewResults = null}
        };

        /// <summary>
        /// Gets the mapped sub dossiers.
        /// </summary>
        /// <value>
        /// The mapped sub dossiers.
        /// </value>
        private static ICollection<DossierHeaderDTO> MappedSubDossiers => new List<DossierHeaderDTO>
        {
            new DossierHeaderDTO {ID = 1, Name = "Test", Level= 1 }
        };

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <value>
        /// The dossier alert mapping.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMapping => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO {ID = 1, DossierHeaderID = 1, SortingPriority = 1, DossierID = 1, HeaderDocumentId = 1}
        };

        /// <summary>
        /// Gets the legal intelligence data.
        /// </summary>
        /// <value>
        /// The legal intelligence data.
        /// </value>
        private static SiteInformationDTO LegalIntelligenceData
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        private static DataSet Alerts
        {
            get
            {
                var data = new DataSet("Alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("Id", typeof(int));
                alert.Columns.Add("name", typeof(string));
                var row = alert.NewRow();
                row["Id"] = 1457;
                row["name"] = "Rainbow";
                alert.Rows.Add(row);
                data.Tables.Add(alert);
                return data;
            }
        }

        /// <summary>
        /// Gets the linked alerts.
        /// </summary>
        /// <value>
        /// The linked alerts.
        /// </value>
        private static ICollection<DossierLinkedAlert> LinkedAlerts
        {
            get
            {
                var dossierLinkedAlert = new List<DossierLinkedAlert>
                {
                    new DossierLinkedAlert {DossierAlertMapId = 0, AlertId = 9948, AlertName = "Testing", NewResults = null, Deleted = false},
                    new DossierLinkedAlert {DossierAlertMapId = 666, AlertId = 9968, AlertName = "Water", NewResults = null, Deleted = true}
                };
                dossierLinkedAlert.ElementAt(0).AlertInfo.AddRange(null);
                dossierLinkedAlert.ElementAt(1).AlertInfo.AddRange(null);
                return dossierLinkedAlert;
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
                var data = new DataSet("SubDossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subDossier = new DataTable("SubDossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subDossier.Clear();
                subDossier.Columns.Add("ID", typeof(long));
                subDossier.Columns.Add("DossierHeaderID", typeof(long));
                subDossier.Columns.Add("SubDossierName", typeof(string));
                subDossier.Columns.Add("LinkedAlertCount", typeof(int));
                var row = subDossier.NewRow();
                row["ID"] = 1457;
                row["DossierHeaderID"] = 1657;
                row["SubDossierName"] = "Law";
                row["LinkedAlertCount"] = 10;
                subDossier.Rows.Add(row);
                data.Tables.Add(subDossier);
                return data;
            }
        }

        #endregion

    }
}