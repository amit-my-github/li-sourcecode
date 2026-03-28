using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Library alert provider test class
    /// </summary>
    [TestClass]
    public class LibraryAlertProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private LibraryAlertProvider _target;

        /// <summary>
        /// The mock awareness last send date provider
        /// </summary>
        private Mock<IAwarenessLastSendDateProvider> _mockAwarenessLastSendDateProvider;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert provider
        /// </summary>
        private Mock<IAlertProvider> _mockAlertProvider;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAwarenessLastSendDateProvider = new Mock<IAwarenessLastSendDateProvider>();
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockAlertProvider = new Mock<IAlertProvider>();
            _target = new LibraryAlertProvider(SubSiteCode.LegalIntelligence, _mockAwarenessLastSendDateProvider.Object, _mockAlertProvider.Object, _mockAwarenessSentProvider.Object, _mockAlertRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method is verifying library alerts.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertsNullTest()
        {
            //Act
            var actual = _target.GetLibraryAlerts(null);

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.AreEqual(0, actual.Count, "Alert count should be zero");
            Assert.AreEqual(0, actual.Alerts.Count, "Alert count should be zero");
        }

        /// <summary>
        /// Scenario: Test method is verifying library alerts methods.
        /// Expectation: Response should be alert items.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetLibraryAlertsTest()
        {
            //Arrange
            var digibiebAlertListRequest = new DigibiebAlertListRequest
            {
                PageNumber = 1,
                UserId = 1,
                SearchText = string.Empty
            };
            var alerts = new List<AlertData>();
            alerts.AddRange(from DataRow dataRow in GetAlertsData().Tables[0].Rows
                            select new AlertData
                            {
                                Id = dataRow.Field<int>("Id"),
                                Name = dataRow.Field<string>("Name"),
                                SearchType = dataRow.Field<string>("SearchType"),
                                TotalEmailSent = dataRow.Field<int>("AlertsSent"),
                                SearchText = string.Empty,
                                Shared = dataRow.Field<int>("Shared"),
                                DateCreated = dataRow.Field<DateTime>("DateCreated")
                            });
            AlertResponse alertResponse = new AlertResponse
            {
                Count = 1
            };
            alertResponse.Alerts.AddRange(alerts);
            var lastSendDate = new List<AwarenessLastSendDate> { new AwarenessLastSendDate { AwarenessId = 1, LastSendDate = new DateTime(2019, 09, 01) } };
            _mockAlertProvider.Setup(x => x.GetLibraryAlert(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(alertResponse);
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetDates(It.IsAny<AwarenessLastSendDateRequest>())).Returns(lastSendDate);

            //Act
            var actual = _target.GetLibraryAlerts(digibiebAlertListRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.AreEqual(1, actual.Count, "Result count should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying library alerts methods when no data is available.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertsNoDataTest()
        {
            //Arrange
            var digibiebAlertListRequest = new DigibiebAlertListRequest
            {
                PageNumber = 1,
                UserId = 1,
                SearchText = string.Empty
            };
            AlertResponse alertResponse = new AlertResponse
            {
                Count = 0
            };
            _mockAlertProvider.Setup(x => x.GetLibraryAlert(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(alertResponse);

            //Act
            var actual = _target.GetLibraryAlerts(digibiebAlertListRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.AreEqual(0, actual.Count, "Alert count should be zero");
            Assert.AreEqual(0, actual.Alerts.Count, "Alert count should be zero");
        }

        /// <summary>
        /// Scenario: Test method is verifying library alerts information null test.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertInformationNullTest()
        {
            //Arrange          
            _mockAlertRepository.Setup(x => x.GetEditAlertInformation(It.IsAny<int>(), It.IsAny<int>())).Returns((AlertDTO)null);

            //Act
            var actual = _target.GetLibraryAlertInformation(1, 1);

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test method is verifying library alerts information test.
        /// Expectation: Response should contain library alert information.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertInformationTest()
        {
            //Arrange          
            _mockAlertRepository.Setup(x => x.GetEditAlertInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(new AlertDTO { Name = "Alert-1", SendAlertEmail = true });

            //Act
            var actual = _target.GetLibraryAlertInformation(1, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.AreEqual("Alert-1", actual.Name, "Alert name should be same");
            Assert.AreEqual(true, actual.IsEmail, "IsEmail value should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying result when no data available. 
        /// Expectation: Expected Items from list should be 0. 
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsNullableTest()
        {
            //Arrange
            _mockAwarenessSentProvider.Setup(x => x.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentResponse());

            //Act
            var actual = _target.GetLibraryAlertsSentDetails(1, 1, 1, 12);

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
            var responseData = new AwarenessSentResponse
            {
                TotalAwarenessSent = 1
            };
            responseData.SentAlerts.Add(new SentAlert { ViewId = "bc063522-dad0-4ff5-a884-bde6f95ae1f3", TimeSent = new DateTime(2017, 05, 18, 17, 17, 13) });
            _mockAwarenessSentProvider.Setup(x => x.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(responseData);

            //Act
            var actual = _target.GetLibraryAlertsSentDetails(1, 1, 1, 12);
            var alertResponse = responseData.SentAlerts;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.SentAlerts.Count);
            Assert.AreEqual(new DateTime(2017, 05, 18, 17, 17, 13), alertResponse.ElementAt(0).TimeSent);
            Assert.AreEqual("bc063522-dad0-4ff5-a884-bde6f95ae1f3", alertResponse.ElementAt(0).ViewId);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alerts data.
        /// </summary>
        /// <returns>
        /// Returns alerts data.
        /// </returns>
        private static DataSet GetAlertsData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var alertTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            alertTable.Columns.Add("Id", typeof(int));
            alertTable.Columns.Add("Name", typeof(string));
            alertTable.Columns.Add("SearchType", typeof(string));
            alertTable.Columns.Add("Shared", typeof(int));
            alertTable.Columns.Add("AlertsSent", typeof(int));
            alertTable.Columns.Add("SearchInfo", typeof(string));
            alertTable.Columns.Add("FilterQueries", typeof(string));
            alertTable.Columns.Add("DateCreated", typeof(DateTime));
            var alertRow = alertTable.NewRow();
            alertRow["Id"] = "1";
            alertRow["Name"] = "Test Alert";
            alertRow["SearchType"] = "basic search";
            alertRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[*cmp]]></searchtext><Nottext><![CDATA[rd]]></Nottext><TitleText><![CDATA[*tlt]]></TitleText><CSAuthorText><![CDATA[*aut]]></CSAuthorText><IsExtended>False</IsExtended><SortBy>score</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Officiële publicaties > Kamerstukken > Rijksoverheid]]></BreadCrumb><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 020_Verdragen\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 010_Rechtspraak\",\"IssuingInstitution_HF:0 | 002_Gerechtshoven\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 015_Europa | 100_Overig\",\"Annotated:/*Niet geannoteerd*/False\",\"LawArea:Grondrechten\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
            alertRow["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query><query><fq><![CDATA[PublicationYearGroup:2010-heden]]></fq></query><query><fq><![CDATA[Source_HF:0|200_Tijdschriften]]></fq></query><query><nofq><![CDATA[Source:NJ]]></nofq></query></filterqueries>";
            alertRow["Shared"] = "10";
            alertRow["AlertsSent"] = "3";
            alertRow["DateCreated"] = "2010-01-01 00:00:00.000";
            alertTable.Rows.Add(alertRow);
            alertTable.TableName = "AlertDataTable";
            data.Tables.Add(alertTable);

            var countTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            countTable.Columns.Add("Count", typeof(int));
            var countRow = countTable.NewRow();
            countRow["Count"] = 1;
            countTable.Rows.Add(countRow);
            alertTable.TableName = "AlertCountTable";
            data.Tables.Add(countTable);

            return data;
        }

        #endregion
    }
}

