using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Homepage awareness preview provider test class
    /// </summary>
    [TestClass]
    public class HomepageAwarenessPreviewProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageAwarenessPreviewProvider _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert search information parser
        /// </summary>
        private Mock<IAlertSearchInformationParser> _mockAlertSearchInformationParser;

        /// <summary>
        /// The mock breadcrumb text generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbTextGenerator;

        /// <summary>
        /// The mock awareness last send date provider
        /// </summary>
        private Mock<IAwarenessLastSendDateProvider> _mockAwarenessLastSendDateProvider;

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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertSearchInformationParser = new Mock<IAlertSearchInformationParser>();
            _mockBreadcrumbTextGenerator = new Mock<IBreadcrumbTextGenerator>();
            _mockAwarenessLastSendDateProvider = new Mock<IAwarenessLastSendDateProvider>();
            _target = new HomepageAwarenessPreviewProvider(SubSiteCode.LegalIntelligence, _mockAlertRepository.Object, _mockSubSiteInformation.Object, _mockAlertSearchInformationParser.Object, _mockAwarenessLastSendDateProvider.Object, _mockBreadcrumbTextGenerator.Object)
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
        /// Scenario: Test get awareness preview for home page 
        /// Expectation: Result should not be null and return alerts with metadata
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAwarenessForHomepagePreviewTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepagePreview(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessDataForHomepagePreview);
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockAlertRepository.Setup(x => x.GetAccessibleAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(AccessibleAlert());
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetDates(It.IsAny<AwarenessLastSendDateRequest>())).Returns(AwarenessLastSendDate);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertSearchInformationParser.SetupSequence(x => x.Parse(It.IsAny<string>(), It.IsAny<string>())).Returns(AlertSearchInformation).Returns(new Dictionary<string, ICollection<string>> { { Core.Common.Constants.AlertSearchInformation.Dossier, new List<string> { "Test Dossier" } } }).Returns(new Dictionary<string, ICollection<string>> { { Core.Common.Constants.AlertSearchInformation.Sources, new List<string> { "Asser (ad) Algemeen deel*" } } });

            //Act
            var actual = _target.GetPreview(1, 1);

            //Assert
            Assert.IsNotNull(actual);

            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(new DateTime(2019, 02, 13, 10, 05, 25), actual.LastAlertSentDate);
            Assert.AreEqual("W", actual.Frequency);
            Assert.AreEqual("This is test alert", actual.Description);
            Assert.AreEqual("Nederland/Rechtspraak", actual.Filters.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test get awareness preview wothout lastsenddate for home page 
        /// Expectation: Result should not be null and return alerts with metadata
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAwarenessForHomepagePreviewWithoutSendDateTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepagePreview(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessDataForHomepagePreview);
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetDates(It.IsAny<AwarenessLastSendDateRequest>())).Returns(new List<AwarenessLastSendDate>());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertSearchInformationParser.SetupSequence(x => x.Parse(It.IsAny<string>(), It.IsAny<string>())).Returns(AlertSearchInformation).Returns(new Dictionary<string, ICollection<string>> { { Core.Common.Constants.AlertSearchInformation.Dossier, new List<string> { "Test Dossier" } } }).Returns(new Dictionary<string, ICollection<string>> { { Core.Common.Constants.AlertSearchInformation.Sources, new List<string> { "Asser (ad) Algemeen deel*" } } });

            //Act
            var actual = _target.GetPreview(1, 1);

            //Assert
            Assert.IsNotNull(actual);

            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual("W", actual.Frequency);
            Assert.IsNull(actual.LastAlertSentDate);
            Assert.AreEqual("This is test alert", actual.Description);
            Assert.AreEqual("Nederland/Rechtspraak", actual.Filters.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test get awareness preview for home page with null
        /// Expectation: Result should be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetAwarenessForHomepagePreviewNullTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepagePreview(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GetPreview(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the awareness data for homepage preview.
        /// </summary>
        /// <value>
        /// The awareness data for homepage preview.
        /// </value>
        private static DataSet AwarenessDataForHomepagePreview
        {
            get
            {
                var alertsData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alerts = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alerts.Clear();
                alerts.Columns.Add("AwarenessId", typeof(int));
                alerts.Columns.Add("SearchInfo", typeof(string));
                alerts.Columns.Add("Type", typeof(int));
                alerts.Columns.Add("Remarks", typeof(string));
                alerts.Columns.Add("Frequency", typeof(string));
                alerts.Columns.Add("SearchType", typeof(string));
                var dataRow = alerts.NewRow();
                dataRow["AwarenessId"] = 1;
                dataRow["SearchType"] = SearchType.Comprehensive;
                dataRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[recht]]></searchtext><DatumPublicatie>EnactmentDate</DatumPublicatie><CSFromDate>03-05-2017</CSFromDate><CSToDate>11-08-2017</CSToDate><Nottext><![CDATA[test]]></Nottext><TitleText><![CDATA[test]]></TitleText><CSAuthorText><![CDATA[TestAuthor]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>score</SortBy><CSToDateChecked>1</CSToDateChecked><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF: 1 | 010_Nederland | 010_Rechtspraak\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
                dataRow["Type"] = 2501;
                dataRow["Remarks"] = "This is test alert";
                dataRow["Frequency"] = "W";
                alerts.Rows.Add(dataRow);
                alertsData.Tables.Add(alerts);
                return alertsData;
            }
        }

        /// <summary>
        /// Gets the awareness last send date.
        /// </summary>
        /// <value>
        /// The awareness last send date.
        /// </value>
        private static ICollection<AwarenessLastSendDate> AwarenessLastSendDate => new List<AwarenessLastSendDate>
        {
            new AwarenessLastSendDate
            {
                AwarenessId = 1,
                LastSendDate = new DateTime(2019, 02, 13, 10, 05, 25)
            }
        };

        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <value>
        /// The alert search information.
        /// </value>
        private static IDictionary<string, ICollection<string>> AlertSearchInformation
        {
            get
            {
                var searchInformation = new Dictionary<string, ICollection<string>>
                {
                    {
                        Core.Common.Constants.AlertSearchInformation.SearchFor, new List<string> {"recht"}
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Criteria, new List<string> { "Search has been done with comprehensive search" }
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.SearchInTitles, new List<string> {"test"}
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Author, new List<string> {"TestAuthor"}
                    }
                };
                return searchInformation;
            }
        }

        /// <summary>
        /// Accessible the alerts.
        /// </summary>
        /// <returns>
        /// Returns accessible alerts data
        /// </returns>
        private static DataSet AccessibleAlert()
        {
            var alertAccessData = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var alerts = new DataTable
            {
                Locale = CultureInfo.InvariantCulture
            };
            alerts.Clear();
            alerts.Columns.Add("AlertId", typeof(int));
            var dataRow = alerts.NewRow();
            dataRow["AlertId"] = 1;
            alerts.Rows.Add(dataRow);
            alertAccessData.Tables.Add(alerts);
            return alertAccessData;
        }

        #endregion
    }
}
