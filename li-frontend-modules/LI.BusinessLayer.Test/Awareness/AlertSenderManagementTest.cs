using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert sender management test class
    /// </summary>
    [TestClass]
    public class AlertSenderManagementTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSenderManagement _target;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockAwarenessSentRepository.SetupAllProperties();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _target = new AlertSenderManagement(SubSiteCode.LegalIntelligence, _mockAwarenessSentRepository.Object, _mockAlertRepository.Object, _mockSolrSearcher.Object, _mockSharedAlertRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Method for verifying the updation of time sent field.
        /// Expectation: Awareness sent date should be updated in database.
        /// </summary>
        [TestMethod]
        public void UpdateAwarenessDocumentCountTest()
        {
            //Arrange
            const string viewId = "1d260262-9676-4257-92fe-492514383efe";
            _mockAwarenessSentRepository.Setup(x => x.Update(It.IsAny<string>())).Verifiable();

            //Act
            _target.Update(viewId);

            //Assert
            _mockAwarenessSentRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert
        /// Expectation: Expected result should be true
        /// </summary>
        [TestMethod]
        public void CheckAlertEligibilityTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlertsForEligibility(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertData);
            _mockAlertRepository.Setup(x => x.GetAlertsDataForEligibility(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertData);

            //Act
            var actual = _target.CheckAlertEligibility(1, 1, 1);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Update time sent of alert and update alerts sent count for user, who is owner.
        /// Expectation: Result should match all the expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateAwarenessDocumentTest()
        {
            //Arrange
            var request = new UpdateAwarenessDocumentRequest
            {
                UserId = 1,
                AlertId = 1,
                TimeSent = DateTime.Now,
                ViewId = "983ee5fa-1cf4-45a3-ad1c-ace2b70370c2"
            };
            request.Sources.Add("NJ");
            ICollection<ISolrQuery> actualFilterQueries = null;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualFilterQueries = queryBuilder.FilterQueries; }).Returns(AwarenessDocumentsCount);
            _mockAlertRepository.Setup(x => x.UpdateAwarenessSentCount(It.IsAny<int>(), It.IsAny<int>()));
            _mockAwarenessSentRepository.Setup(x => x.UpdateTimeSentOfAwareness(It.IsAny<string>(), It.IsAny<DateTime>()));
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(Alert);

            //Act
            _target.UpdateAwarenessDocument(request);

            //Assert
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
            var actualViewIdQuery = (SolrFieldQuery)actualFilterQueries.ElementAt(1);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual("983ee5fa-1cf4-45a3-ad1c-ace2b70370c2", actualViewIdQuery.FieldValue);
            _mockAlertRepository.Verify(x => x.UpdateAwarenessSentCount(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockAwarenessSentRepository.Verify(x => x.UpdateTimeSentOfAwareness(It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Update time sent of alert and update alerts sent count for shared user.
        /// Expectation: Result should match all the expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateAwarenessDocumentForSharedUserTest()
        {
            //Arrange
            var request = new UpdateAwarenessDocumentRequest
            {
                UserId = 2,
                AlertId = 1,
                TimeSent = DateTime.Now,
                ViewId = "983ee5fa-1cf4-45a3-ad1c-ace2b70370c2"
            };
            request.Sources.Add("NJ");
            ICollection<ISolrQuery> actualFilterQueries = null;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualFilterQueries = queryBuilder.FilterQueries; }).Returns(AwarenessDocumentsCount);
            _mockSharedAlertRepository.Setup(x => x.UpdateAwarenessSentCount(It.IsAny<int>(), It.IsAny<int>()));
            _mockAwarenessSentRepository.Setup(x => x.UpdateTimeSentOfAwareness(It.IsAny<string>(), It.IsAny<DateTime>()));
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(Alert);

            //Act
            _target.UpdateAwarenessDocument(request);

            //Assert
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
            var actualViewIdQuery = (SolrFieldQuery)actualFilterQueries.ElementAt(1);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual("983ee5fa-1cf4-45a3-ad1c-ace2b70370c2", actualViewIdQuery.FieldValue);
            _mockSharedAlertRepository.Verify(x => x.UpdateAwarenessSentCount(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockAwarenessSentRepository.Verify(x => x.UpdateTimeSentOfAwareness(It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to update document time sent and view id based on awareness Id in solr, while updating getting deadlock.
        /// Expectation: UpdateAwarenessDocument method should update bunch of document data in solr.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SqlException))]
        public void UpdateAwarenessDocumentWithDeadlockExceptionTest()
        {
            //Arrange
            var request = new UpdateAwarenessDocumentRequest
            {
                UserId = 1,
                AlertId = 1,
                TimeSent = DateTime.Now,
                ViewId = "983ee5fa-1cf4-45a3-ad1c-ace2b70370c2"
            };
            request.Sources.Add("NJ");

            const string sqlErrorMessage = "Transaction was deadlocked on lock resources with another process and has been chosen as the deadlock victim. Rerun the transaction.";
            var sqlException = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            var messageField = typeof(SqlException).GetField("_message", BindingFlags.NonPublic | BindingFlags.Instance);
            messageField?.SetValue(sqlException, sqlErrorMessage);

            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AwarenessDocumentsCount);
            _mockAlertRepository.Setup(x => x.UpdateAwarenessSentCount(It.IsAny<int>(), It.IsAny<int>()));
            _mockAwarenessSentRepository.SetupSequence(x => x.UpdateTimeSentOfAwareness(It.IsAny<string>(), It.IsAny<DateTime>())).Throws(sqlException).Throws(sqlException);

            //Act
            _target.ThreadSleepTime = 1;
            _target.UpdateAwarenessDocument(request);
        }

        /// <summary>
        /// Scenario: Test method to update document time sent and view id based on awareness Id in solr, while updating getting throw other exception.
        /// Expectation: UpdateAwarenessDocument method should update bunch of document data in solr.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void UpdateAwarenessDocumentWithOtherExceptionTest()
        {
            //Arrange
            var request = new UpdateAwarenessDocumentRequest
            {
                UserId = 1,
                AlertId = 1,
                TimeSent = DateTime.Now,
                ViewId = "983ee5fa-1cf4-45a3-ad1c-ace2b70370c2"
            };
            request.Sources.Add("NJ");

            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AwarenessDocumentsCount);
            _mockAlertRepository.Setup(x => x.UpdateAwarenessSentCount(It.IsAny<int>(), It.IsAny<int>()));
            _mockAwarenessSentRepository.SetupSequence(x => x.UpdateTimeSentOfAwareness(It.IsAny<string>(), It.IsAny<DateTime>())).Throws(new Exception());

            //Act
            _target.UpdateAwarenessDocument(request);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the awareness documents count.
        /// </summary>
        /// <value>
        /// The awareness documents count.
        /// </value>
        private static SolrResult AwarenessDocumentsCount => new SolrResult
        {
            NumberFound = 2
        };

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static DataSet AlertData
        {
            get
            {
                var alertTable = new DataSet("Alert") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Clear();
                    alert.Columns.Add("ID", typeof(int));
                    var alertDataRow = alert.NewRow();
                    alertDataRow["ID"] = 1;
                    alert.Rows.Add(alertDataRow);
                    alertDataRow = alert.NewRow();
                    alertDataRow["ID"] = 3;
                    alert.Rows.Add(alertDataRow);
                    alertTable.Tables.Add(alert);
                }
                return alertTable;
            }
        }

        /// <summary>
        /// Gets the alert.
        /// </summary>
        /// <value>
        /// The alert.
        /// </value>
        private static AlertDTO Alert => new AlertDTO
        {
            UserID = 1
        };

        #endregion
    }
}