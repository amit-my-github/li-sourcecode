using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{

    /// <summary>
    /// Awareness sent provider class
    /// </summary>
    [TestClass]
    public class AwarenessSentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessSentProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new AwarenessSentProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockAwarenessSentRepository.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Method for verifying result when no data available. 
        /// Expectation: Expected Items from list should be 0. 
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsNullableTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.SentAlerts.Count);
            Assert.AreEqual(0, actual.TotalAwarenessSent);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alerts sent. 
        /// Expectation: Expected result list should not be null. 
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsAwarenessTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(MostRecentAwarenessSentDataSet);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(NewAlertsSent).Returns(AlertsSent);

            //Act
            var response = _target.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), 10);

            //Assert
            var actual = response.SentAlerts;
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.AreEqual(new DateTime(2017, 05, 18, 17, 17, 13), actual.ElementAt(0).TimeSent);
            Assert.AreEqual("bc063522-dad0-4ff5-a884-bde6f95ae1f3", actual.ElementAt(0).ViewId);
            Assert.AreEqual(1, actual.ElementAt(0).Count);
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual.ElementAt(1).TimeSent);
            Assert.AreEqual("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75", actual.ElementAt(1).ViewId);
            Assert.AreEqual(3, actual.ElementAt(1).Count);
            Assert.AreEqual(new DateTime(2017, 05, 15, 12, 08, 10), actual.ElementAt(2).TimeSent);
            Assert.AreEqual("f847fcb7-504f-4dff-80f6-58ec49a7b917", actual.ElementAt(2).ViewId);
            Assert.AreEqual(6, actual.ElementAt(2).Count);
            Assert.AreEqual(new DateTime(2017, 05, 14, 07, 08, 10), actual.ElementAt(3).TimeSent);
            Assert.AreEqual("e72b8000-6819-4c60-8d9a-52b63d2d571c", actual.ElementAt(3).ViewId);
            Assert.AreEqual(1, actual.ElementAt(3).Count);
            Assert.AreEqual(new DateTime(2017, 05, 11, 13, 08, 25), actual.ElementAt(4).TimeSent);
            Assert.AreEqual("040740b4-b963-47f2-a9f8-f3317f1bcf7e", actual.ElementAt(4).ViewId);
            Assert.AreEqual(2, actual.ElementAt(4).Count);
            Assert.AreEqual(new DateTime(2017, 05, 11, 12, 57, 18), actual.ElementAt(5).TimeSent);
            Assert.AreEqual("9774af96-8ecc-4023-881b-a8edc9557c47", actual.ElementAt(5).ViewId);
            Assert.AreEqual(5, actual.ElementAt(5).Count);
            Assert.AreEqual(new DateTime(2017, 05, 10, 12, 51, 59), actual.ElementAt(6).TimeSent);
            Assert.AreEqual("221629f9-33da-4014-a7d1-fa1b251e0cd4", actual.ElementAt(6).ViewId);
            Assert.AreEqual(6, actual.ElementAt(6).Count);
            Assert.AreEqual(new DateTime(2017, 04, 13, 13, 40, 25), actual.ElementAt(7).TimeSent);
            Assert.AreEqual("07434a30-ab12-4cb0-8344-c96e1d99cba3", actual.ElementAt(7).ViewId);
            Assert.AreEqual(7, actual.ElementAt(7).Count);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alerts sent for new alerts. 
        /// Expectation: Expected result list should not be null.
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsForNewAwarenessTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(MostRecentAwarenessSentDataSet);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(NewAlertsSent).Returns((SolrResult)null);

            //Act
            var response = _target.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>());
            var actual = response.SentAlerts;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual(new DateTime(2017, 05, 18, 17, 17, 13), actual.ElementAt(0).TimeSent);
            Assert.AreEqual("bc063522-dad0-4ff5-a884-bde6f95ae1f3", actual.ElementAt(0).ViewId);
            Assert.AreEqual(1, actual.ElementAt(0).Count);
            Assert.AreEqual(new DateTime(2017, 05, 11, 13, 08, 25), actual.ElementAt(1).TimeSent);
            Assert.AreEqual("040740b4-b963-47f2-a9f8-f3317f1bcf7e", actual.ElementAt(1).ViewId);
            Assert.AreEqual(2, actual.ElementAt(1).Count);
            Assert.AreEqual(new DateTime(2017, 05, 11, 12, 57, 18), actual.ElementAt(2).TimeSent);
            Assert.AreEqual("9774af96-8ecc-4023-881b-a8edc9557c47", actual.ElementAt(2).ViewId);
            Assert.AreEqual(5, actual.ElementAt(2).Count);
            Assert.AreEqual(new DateTime(2017, 05, 10, 12, 51, 59), actual.ElementAt(3).TimeSent);
            Assert.AreEqual("221629f9-33da-4014-a7d1-fa1b251e0cd4", actual.ElementAt(3).ViewId);
            Assert.AreEqual(6, actual.ElementAt(3).Count);
            Assert.AreEqual(new DateTime(2017, 04, 13, 13, 40, 25), actual.ElementAt(4).TimeSent);
            Assert.AreEqual("07434a30-ab12-4cb0-8344-c96e1d99cba3", actual.ElementAt(4).ViewId);
            Assert.AreEqual(7, actual.ElementAt(4).Count);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alerts sent for old alerts. 
        /// Expectation: Expected result list should not be null. 
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsForOldAwarenessTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlertsSent);

            //Act
            var response = _target.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>());
            var actual = response.SentAlerts;


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual.ElementAt(0).TimeSent);
            Assert.AreEqual("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75", actual.ElementAt(0).ViewId);
            Assert.AreEqual(3, actual.ElementAt(0).Count);
            Assert.AreEqual(new DateTime(2017, 05, 15, 12, 08, 10), actual.ElementAt(1).TimeSent);
            Assert.AreEqual("f847fcb7-504f-4dff-80f6-58ec49a7b917", actual.ElementAt(1).ViewId);
            Assert.AreEqual(6, actual.ElementAt(1).Count);
            Assert.AreEqual(new DateTime(2017, 05, 14, 07, 08, 10), actual.ElementAt(2).TimeSent);
            Assert.AreEqual("e72b8000-6819-4c60-8d9a-52b63d2d571c", actual.ElementAt(2).ViewId);
            Assert.AreEqual(1, actual.ElementAt(2).Count);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alert's most resent document's time checked date for new alerts. 
        /// Expectation: Expected result date should not be null. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessLastTimeCheckedTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlertLastTimeChecked);

            //Act
            var actual = _target.GetAwarenessLastTimeChecked("44910938-8205-4178-a179-c2abf3c1a538");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual);
        }


        /// <summary>
        /// Scenario: Method for verifying the most resent alert's most resent document's time checked date for old alerts. 
        /// Expectation: Expected result date should not be null. 
        /// </summary>
        [TestMethod]
        public void GetOldAwarenessLastTimeCheckedTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlertLastTimeChecked);

            //Act
            var response = _target.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>());
            var actual = response;


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alerts sent for new alerts. 
        /// Expectation: Expected result list should not be null.
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsOldAwarenessTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(MostRecentAwarenessSentDataSet);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var response = _target.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), 10);
            var actual = response.SentAlerts;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual(new DateTime(2017, 05, 18, 17, 17, 13), actual.ElementAt(0).TimeSent);
            Assert.AreEqual("bc063522-dad0-4ff5-a884-bde6f95ae1f3", actual.ElementAt(0).ViewId);
            Assert.AreEqual(new DateTime(2017, 05, 11, 13, 08, 25), actual.ElementAt(1).TimeSent);
            Assert.AreEqual("040740b4-b963-47f2-a9f8-f3317f1bcf7e", actual.ElementAt(1).ViewId);
            Assert.AreEqual(new DateTime(2017, 05, 11, 12, 57, 18), actual.ElementAt(2).TimeSent);
            Assert.AreEqual("9774af96-8ecc-4023-881b-a8edc9557c47", actual.ElementAt(2).ViewId);
            Assert.AreEqual(new DateTime(2017, 05, 10, 12, 51, 59), actual.ElementAt(3).TimeSent);
            Assert.AreEqual("221629f9-33da-4014-a7d1-fa1b251e0cd4", actual.ElementAt(3).ViewId);
            Assert.AreEqual(new DateTime(2017, 04, 13, 13, 40, 25), actual.ElementAt(4).TimeSent);
            Assert.AreEqual("07434a30-ab12-4cb0-8344-c96e1d99cba3", actual.ElementAt(4).ViewId);
        }

        /// <summary>
        /// Scenario: Method for getting unsent view identifier of alert with allowed to create automatic for alert selector process. 
        /// Expectation: Expected view identifier must not empty or null.
        /// </summary>
        [TestMethod]
        public void GetUnsentViewIdOfAlertWithAllowAutoCreateTest()
        {
            //Arrange
            var request = new AwarenessSentRequest { AlertId = 1, UserId = 114907, AllowAutoCreate = true };
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentDTO>())).Returns((string)null);
            _mockAwarenessSentRepository.Setup(x => x.Add(It.IsAny<AwarenessSent>()));

            //Act
            var actualViewId = _target.GetUnsentViewIdOfAlert(request);

            //Assert
            Assert.IsNotNull(actualViewId);
            _mockAwarenessSentRepository.Verify(x => x.Add(It.IsAny<AwarenessSent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method for getting unsent view identifier of alert with not allowed to create automatic for alert selector process. 
        /// Expectation: Expected view identifier must not empty or null.
        /// </summary>
        [TestMethod]
        public void GetUnsentViewIdOfAlertWithoutAllowAutoCreateTest()
        {
            //Arrange
            var request = new AwarenessSentRequest { AlertId = 1, UserId = 114907, AllowAutoCreate = true };
            var expectedViewId = Guid.NewGuid().ToString();
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentDTO>())).Returns(expectedViewId);

            //Act
            var actualViewId = _target.GetUnsentViewIdOfAlert(request);

            //Assert
            Assert.IsNotNull(actualViewId);
            Assert.AreEqual(expectedViewId, actualViewId);
            _mockAwarenessSentRepository.Verify(x => x.Add(It.IsAny<AwarenessSent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method for getting unsent view identifier of alert selector process with invalid alert identifier. 
        /// Expectation: Expected view identifier must be null.
        /// </summary>
        [TestMethod]
        public void GetUnsentViewIdOfAlertWithInvalidParameterTest()
        {
            //Arrange
            var request = new AwarenessSentRequest { AlertId = 0, UserId = 114907, AllowAutoCreate = true };

            //Act
            var actualViewId = _target.GetUnsentViewIdOfAlert(request);

            //Assert
            Assert.IsNull(actualViewId);
            _mockAwarenessSentRepository.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentDTO>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Request with invalid alert identifier
        /// Expectation: Result should be match with expectation. 
        /// </summary>
        [TestMethod]
        public void GetLatestViewIdWithInvalidDataTest()
        {
            //Act
            var actual = _target.GetLatestViewId(1, 0);

            //Assert
            Assert.IsNull(actual);
            _mockAwarenessSentRepository.Verify(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Request with valid information
        /// Expectation: Result should be match with expectation. 
        /// </summary>
        [TestMethod]
        public void GetLatestViewIdTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO
            {
                ViewId = "5e53a88a-1960-4d1d-b5fb-ae715c973c1a",
                TimeSent = new DateTime(2020, 02, 04, 17, 37, 10)
            });

            //Act
            var actual = _target.GetLatestViewId(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("5e53a88a-1960-4d1d-b5fb-ae715c973c1a", actual.ViewId);
            Assert.AreEqual(new DateTime(2020, 02, 04, 17, 37, 10), actual.TimeSent);
            _mockAwarenessSentRepository.Verify(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alert's most resent document's time created date for new dossier type alerts. 
        /// Expectation: Expected result date should be null when not a single document present for the dossier type alert in awareness-box. 
        /// </summary>
        [TestMethod]
        public void GetLastDocumentAddedDateWhenNoDocumentAddedStillTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetLastDocumentAddedDate(13135);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Method for verifying the most resent alert's most resent document's time created date for new dossier type alerts. 
        /// Expectation: Expected result date should not be null when document(s) present for the dossier type alert in awareness-box. 
        /// </summary>
        [TestMethod]
        public void GetLastDocumentAddedDateTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlertLastDocumentAdded);

            //Act
            var actual = _target.GetLastDocumentAddedDate(13135);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual);
        }

        /// <summary>
        /// Scenario: Method for verifying the latest viewId for old alerts. 
        /// Expectation: For old alerts expected view id should be same. 
        /// </summary>
        [TestMethod]
        public void GetLatestViewIdForOldAlertTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlertLatestTimeSent);

            //Act
            var actual = _target.GetLatestViewIdForAlert(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("6e53a88a-1960-4d1d-b5fb-ae715c973c1a", actual);
        }

        /// <summary>
        /// Scenario: Method for verifying the latest viewId for new alerts. 
        /// Expectation: For old alerts expected view id should be same.  
        /// </summary>
        [TestMethod]
        public void GetLatestViewIdForNewAlertTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO
            {
                ViewId = "5e53a88a-1960-4d1d-b5fb-ae715c973c1a",
                TimeSent = new DateTime(2021, 09, 30, 00, 00, 00)
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetLatestViewIdForAlert(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("5e53a88a-1960-4d1d-b5fb-ae715c973c1a", actual);
        }

        /// <summary>
        /// Scenario: Method for verifying the latest viewId for new alerts. 
        /// Expectation: For old alerts expected view id should be same.  
        /// </summary>
        [TestMethod]
        public void GetLatestViewIdForAlertTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO
            {
                ViewId = "5e53a88a-1960-4d1d-b5fb-ae715c973c1a",
                TimeSent = new DateTime(2021, 09, 30, 0, 0, 0)
            });

            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlertTimeSent);

            //Act
            var actual = _target.GetLatestViewIdForAlert(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("5e53a88a-1960-4d1d-b5fb-ae715c973c1a", actual);
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Gets the most recent awareness sent data set.
        /// </summary>
        /// <value>
        /// The most recent awareness sent data set.
        /// </value>
        public static DataSet MostRecentAwarenessSentDataSet
        {
            get
            {
                var response = new DataSet("AwarenessSent")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var awarenessSentDetails = MostRecentAwarenessSentDataTable;
                response.Tables.Add(awarenessSentDetails);
                awarenessSentDetails = TotalAwarenessSentDataTable;
                response.Tables.Add(awarenessSentDetails);
                return response;
            }
        }

        /// <summary>
        /// Gets the most recent awareness sent data table.
        /// </summary>
        /// <value>
        /// The most recent awareness sent data table.
        /// </value>
        private static DataTable MostRecentAwarenessSentDataTable
        {
            get
            {
                var table = new DataTable("AwarenessSentDT")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("ViewId", typeof(string));
                table.Columns.Add("TimeSent", typeof(DateTime));
                var row = table.NewRow();
                row["ViewId"] = "bc063522-dad0-4ff5-a884-bde6f95ae1f3";
                row["TimeSent"] = new DateTime(2017, 05, 18, 17, 17, 13);
                table.Rows.Add(row);
                row = table.NewRow();
                row["ViewId"] = "040740b4-b963-47f2-a9f8-f3317f1bcf7e";
                row["TimeSent"] = new DateTime(2017, 05, 11, 13, 08, 25);
                table.Rows.Add(row);
                row = table.NewRow();
                row["ViewId"] = "9774af96-8ecc-4023-881b-a8edc9557c47";
                row["TimeSent"] = new DateTime(2017, 05, 11, 12, 57, 18);
                table.Rows.Add(row);
                row = table.NewRow();
                row["ViewId"] = "221629f9-33da-4014-a7d1-fa1b251e0cd4";
                row["TimeSent"] = new DateTime(2017, 05, 10, 12, 51, 59);
                table.Rows.Add(row);
                row = table.NewRow();
                row["ViewId"] = "07434a30-ab12-4cb0-8344-c96e1d99cba3";
                row["TimeSent"] = new DateTime(2017, 04, 13, 13, 40, 25);
                table.Rows.Add(row);
                return table;
            }
        }

        /// <summary>
        /// Gets the total awareness sent data table.
        /// </summary>
        /// <value>
        /// The total awareness sent.
        /// </value>
        private static DataTable TotalAwarenessSentDataTable
        {
            get
            {
                var table = new DataTable("TotalAwarenessSentDT")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("TotalCount", typeof(int));
                var row = table.NewRow();
                row["TotalCount"] = 10;
                table.Rows.Add(row);
                return table;
            }
        }

        /// <summary>
        /// Gets the awareness ids.
        /// </summary>
        /// <value>
        /// The awareness ids.
        /// </value>
        private static SolrResult NewAlertsSent => new SolrResult
        {
            NumberFound = 5,
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    AwarenessBoxIndex.ViewId,
                    new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("bc063522-dad0-4ff5-a884-bde6f95ae1f3", 1),
                        new KeyValuePair<string, int>("040740b4-b963-47f2-a9f8-f3317f1bcf7e", 2),
                        new KeyValuePair<string, int>("9774af96-8ecc-4023-881b-a8edc9557c47", 5),
                        new KeyValuePair<string, int>("221629f9-33da-4014-a7d1-fa1b251e0cd4", 6),
                        new KeyValuePair<string, int>("07434a30-ab12-4cb0-8344-c96e1d99cba3", 7)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the alerts sent.
        /// </summary>
        /// <value>
        /// The alerts sent.
        /// </value>
        private static SolrResult AlertsSent
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 8,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.ViewId, "63f2f5fc-7a12-4d2a-9093-7c11d9c79a75"),
                                new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 17, 10, 05, 25))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.ViewId, "f847fcb7-504f-4dff-80f6-58ec49a7b917"),
                                new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 15, 12, 08, 10))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.ViewId, "e72b8000-6819-4c60-8d9a-52b63d2d571c"),
                                new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 14, 07, 08, 10))

                            }
                        }
                    },
                    ExpandedResults = new List<ExpandedResult>
                    {
                        new ExpandedResult
                        {
                            Name = "63f2f5fc-7a12-4d2a-9093-7c11d9c79a75",
                            NumberFound = 2,
                            Documents = new List<SolrDocument>
                            {
                                new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                    {
                                        new DocumentField(AwarenessBoxIndex.ViewId, "63f2f5fc-7a12-4d2a-9093-7c11d9c79a75"),
                                        new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 17, 10, 05, 25))
                                    }
                                }
                            }
                        },
                        new ExpandedResult
                        {
                            Name = "f847fcb7-504f-4dff-80f6-58ec49a7b917",
                            NumberFound = 5,
                            Documents = new List<SolrDocument>
                            {
                                new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                    {
                                        new DocumentField(AwarenessBoxIndex.ViewId, "f847fcb7-504f-4dff-80f6-58ec49a7b917"),
                                        new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 15, 12, 08, 10))
                                    }
                                }
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the alerts sent.
        /// </summary>
        /// <value>
        /// The alerts sent.
        /// </value>
        private static SolrResult AlertLastTimeChecked
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 8,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.TimeChecked, new DateTime(2017, 05, 17, 10, 05, 25))
                            }
                        },
                    }
                };
            }
        }

        /// <summary>
        /// Gets the alert last document added.
        /// </summary>
        /// <value>
        /// The alert last document added.
        /// </value>
        private static SolrResult AlertLastDocumentAdded => new SolrResult
        {
            NumberFound = 8,
            Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.TimeCreated, new DateTime(2017, 05, 17, 10, 05, 25))
                            }
                        },
                    }
        };


        /// <summary>
        /// Gets the alert latest time sent.
        /// </summary>
        /// <value>
        /// The alert latest time sent.
        /// </value>
        private static SolrResult AlertLatestTimeSent => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2021, 09, 29, 0, 0, 0)),
                        new DocumentField(AwarenessBoxIndex.ViewId,"6e53a88a-1960-4d1d-b5fb-ae715c973c1a")
                    }
                },
            }
        };


        /// <summary>
        /// Gets the alert time sent.
        /// </summary>
        /// <value>
        /// The alert time sent.
        /// </value>
        private static SolrResult AlertTimeSent => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2021, 09, 01, 0, 0, 0)),
                        new DocumentField(AwarenessBoxIndex.ViewId,"6e53a88a-1960-4d1d-b5fb-ae715c973c1a")
                    }
                },
            }
        };

        #endregion
    }
}