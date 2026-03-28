using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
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
    /// Awareness last send date provider test class
    /// </summary>
    [TestClass]
    public class AwarenessLastSendDateProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessLastSendDateProvider _target;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AwarenessLastSendDateProvider(subSiteCode, _mockAwarenessSentRepository.Object, _mockSolrSearcher.Object, _mockAlertRepository.Object)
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
        /// Scenario: Test method for getting alerts last send date. 
        /// Expectation: List of alert last send date information
        /// </summary>
        [TestMethod]
        public void GetDatesTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessLastSentDate(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(AwarenessSentData);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AwarenessSentSolr);
            _mockAlertRepository.Setup(x => x.GetAccessibleAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(AccessibleAlerts());
            var request = new AwarenessLastSendDateRequest
            {
                UserId = 1
            };
            request.AwarenessIds.AddRange(new List<int> { 1, 2, 3, 4, 5, 6 });

            //Act
            var actual = _target.GetDates(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0).AwarenessId);
            Assert.AreEqual(new DateTime(2017, 05, 18, 17, 17, 13), actual.ElementAt(0).LastSendDate);
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual.ElementAt(1).LastSendDate);
            Assert.AreEqual(new DateTime(2018, 05, 11, 12, 57, 18), actual.ElementAt(2).LastSendDate);
            Assert.AreEqual(new DateTime(2017, 05, 14, 07, 08, 10), actual.ElementAt(3).LastSendDate);
        }

        /// <summary>
        /// Scenario: Test method when passing null. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDatesNullTest()
        {
            //Arrange
            var request = new AwarenessLastSendDateRequest
            {
                UserId = 1
            };

            //Act
            var actual = _target.GetDates(request);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }


        /// <summary>
        /// Scenario: Test method when userId is zero. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDatesWithInvalidUserIdTest()
        {
            //Arrange
            var request = new AwarenessLastSendDateRequest();
            request.AwarenessIds.AddRange(new List<int> { 1, 2, 3, 4, 5, 6 });

            //Act
            var actual = _target.GetDates(request);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method when no access to alerts. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDatesNoAccessToAlertsTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAccessibleAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            var request = new AwarenessLastSendDateRequest();
            request.AwarenessIds.AddRange(new List<int> { 1, 2, 3, 4, 5, 6 });

            //Act
            var actual = _target.GetDates(request);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Method to get most resent alert's time checked date with null solr result. 
        /// Expectation: Expected result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetLastCheckDateWithNullTest()
        {
            //Arrange 
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetLastCheckDate(It.IsAny<int>());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Method to get most resent alert's time checked date.
        /// Expectation: Expected result date should not be null. 
        /// </summary>
        [TestMethod]
        public void GetLastCheckDateTest()
        {
            //Arrange 
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTimeCheckedTestData);

            //Act
            var actual = _target.GetLastCheckDate(1);

            //Assert
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the awareness sent data.
        /// </summary>
        /// <value>
        /// The awareness sent data.
        /// </value>
        public static DataSet AwarenessSentData
        {
            get
            {
                var response = new DataSet("AwarenessSent")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var awarenessSentDetails = AwarenessSentDataTable;
                response.Tables.Add(awarenessSentDetails);
                return response;
            }
        }

        /// <summary>
        /// Gets the awareness sent data table.
        /// </summary>
        /// <value>
        /// The awareness sent data table.
        /// </value>
        private static DataTable AwarenessSentDataTable
        {
            get
            {
                var table = new DataTable("AwarenessSentDate")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("AwarenessId", typeof(int));
                table.Columns.Add("TimeSent", typeof(DateTime));
                var row = table.NewRow();
                row["AwarenessId"] = 1;
                row["TimeSent"] = new DateTime(2017, 05, 18, 17, 17, 13);
                table.Rows.Add(row);
                row = table.NewRow();
                row["AwarenessId"] = 2;
                row["TimeSent"] = new DateTime(2016, 05, 11, 13, 08, 25);
                table.Rows.Add(row);
                row = table.NewRow();
                row["AwarenessId"] = 3;
                row["TimeSent"] = new DateTime(2018, 05, 11, 12, 57, 18);
                table.Rows.Add(row);
                return table;
            }
        }

        /// <summary>
        /// Gets the awareness sent solr.
        /// </summary>
        /// <value>
        /// The awareness sent solr.
        /// </value>
        private static SolrResult AwarenessSentSolr
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.AwarenessId, 2),
                                new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 17, 10, 05, 25))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.AwarenessId, 3),
                                new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 15, 12, 08, 10))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AwarenessBoxIndex.AwarenessId, 4),
                                new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 14, 07, 08, 10))
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Accessibles the alerts.
        /// </summary>
        /// <returns>
        /// Returns accessible alerts data
        /// </returns>
        private static DataSet AccessibleAlerts()
        {
            var alertAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AlertId", typeof(int));

            var row = table.NewRow();
            row["AlertId"] = 1;
            table.Rows.Add(row);
            row = table.NewRow();
            row["AlertId"] = 2;
            table.Rows.Add(row);
            row = table.NewRow();
            row["AlertId"] = 3;
            table.Rows.Add(row);
            row = table.NewRow();
            row["AlertId"] = 4;
            table.Rows.Add(row);
            row = table.NewRow();
            row["AlertId"] = 5;
            table.Rows.Add(row);
            alertAccessData.Tables.Add(table);
            return alertAccessData;
        }

        /// <summary>
        /// Results the time checked test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTimeCheckedTestData => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.TimeChecked, new DateTime(2017, 05, 17, 10, 05, 25))
                    }
                }
            }
        };

        #endregion
    }
}