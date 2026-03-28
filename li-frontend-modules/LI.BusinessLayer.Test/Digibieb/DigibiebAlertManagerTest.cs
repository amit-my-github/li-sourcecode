using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Language;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Digibieb alert manager test class
    /// </summary>
    [TestClass]
    public class DigibiebAlertManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DigibiebAlertManager _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock alert filter generator
        /// </summary>
        private Mock<IAlertFilterGenerator> _mockAlertFilterGenerator;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock search information XML generator
        /// </summary>
        private Mock<ISearchInfoXmlGenerator> _mockSearchInfoXmlGenerator;

        /// <summary>
        /// The mock language repository
        /// </summary>
        private Mock<ILanguageRepository> _mockLanguageRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock breadcrumb text generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbTextGenerator;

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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAlertFilterGenerator = new Mock<IAlertFilterGenerator>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockSearchInfoXmlGenerator = new Mock<ISearchInfoXmlGenerator>();
            _mockLanguageRepository = new Mock<ILanguageRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockBreadcrumbTextGenerator = new Mock<IBreadcrumbTextGenerator>();
            _target = new DigibiebAlertManager(SubSiteCode.LegalIntelligence, _mockAlertRepository.Object, _mockSubSiteInformation.Object, _mockAlertFilterGenerator.Object, _mockAlertAuthorization.Object, _mockSearchInfoXmlGenerator.Object, _mockLanguageRepository.Object, _mockLogger.Object, _mockBreadcrumbTextGenerator.Object)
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
        /// Scenario: Test method is verifying save digibieb alert method.
        /// Expectation: Response should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveDigibiebAlertTest()
        {
            //Arrange
            Data.Entity.Alert expectedData = null;
            bool isEdit = true;
            var requestData = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Library,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation { SearchText = "vermogensrecht", SortBy = TextSearchSortOrder.RelevanceDesc }
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:(Kluwer)]]></fq></query></filterqueries>");
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertRepository.Setup(x => x.SaveLibraryAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Callback((Data.Entity.Alert data, bool b) => { expectedData = data; isEdit = b; }).Verifiable();
            _mockSearchInfoXmlGenerator.Setup(x => x.Generate(It.IsAny<string>())).Returns("<all><SearchText><![CDATA[vermogensrecht]]></SearchText><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy></all>");
            _mockLanguageRepository.Setup(x => x.GetLanguageId(It.IsAny<string>())).Returns(1);

            //Act
            var actual = _target.SaveLibraryAlert(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(false, isEdit, "Expected bool value should be same");
            Assert.AreEqual(1, expectedData.LanguageId);
            Assert.IsNotNull(expectedData);
            Assert.IsNotNull(expectedData.SearchInfo);
            Assert.IsNotNull(expectedData.FilterQueries);
            Assert.AreEqual("<all><SearchText><![CDATA[vermogensrecht]]></SearchText><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy></all>", expectedData.SearchInfo);
            Assert.AreEqual("<filterqueries><query><fq><![CDATA[Publisher:(Kluwer)]]></fq></query></filterqueries>", expectedData.FilterQueries);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockAlertRepository.Verify(x => x.SaveLibraryAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: User trying to tampered edit digibieb alert.
        /// Expectation: Response should be NoAccess.
        /// </summary>
        [TestMethod]
        public void EditDigibiebAlertWithAuthorizeTest()
        {
            //Arrange
            var requestData = new SaveAlertRequest
            {
                Id = 1,
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Library,
                UserId = 1,
                IsSeparateCc = false,
                IsEdit = true,
                SearchInformation = new SearchInformation { SearchText = "*", SortBy = TextSearchSortOrder.RelevanceDesc }
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:(Kluwer)]]></fq></query></filterqueries>");
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveLibraryAlert(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method is verfying edit alert method.
        /// Expectation: Response should be Success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void EditDigibiebAlertTest()
        {
            //Arrange
            var requestData = new SaveAlertRequest
            {
                Id = 1,
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Library,
                UserId = 1,
                IsSeparateCc = false,
                IsEdit = true,
                SearchInformation = new SearchInformation { SearchText = "*", SortBy = TextSearchSortOrder.RelevanceDesc }
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:(Kluwer)]]></fq></query></filterqueries>");
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.SaveLibraryAlert(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying alert max limit reached functionality.
        /// Expectation: Response should be max limit reached.
        /// </summary>
        [TestMethod]
        public void AlertMaxLimitReachedTest()
        {
            //Arrange
            var maxAlertCount = ConfigurationParameter.MaxAllowedAlerts;
            var requestData = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Library,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation
                {
                    SearchText = "*",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                }
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:(Kluwer)]]></fq></query></filterqueries>");
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(maxAlertCount + 1);
            _mockSearchInfoXmlGenerator.Setup(x => x.Generate(It.IsAny<string>())).Returns("<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>");

            //Act
            var actual = _target.SaveLibraryAlert(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying library remove functionality.
        /// Expectation: Response should be notFound.
        /// </summary>
        [TestMethod]
        public void RemoveLibraryAlertsNullTest()
        {
            //Act
            var actual = _target.RemoveLibraryAlerts(null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NotFound, actual, "Response status should be Notfound");
        }

        /// <summary>
        /// Scenario: Test method is verifying library remove functionality when no access.
        /// Expectation: Response should be NoAccess.
        /// </summary>
        [TestMethod]
        public void RemoveLibraryAlertsNoAccessTest()
        {
            //Arrange
            var request = new DeleteDigibiebAlertRequest
            {
                UserId = 1
            };
            request.AlertIds.AddRange(new List<int> { 1 });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.RemoveLibraryAlerts(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be NoAccess");
        }

        /// <summary>
        /// Scenario: Test method is verifying library remove functionality when their is no access.
        /// Expectation: Response should be notFound.
        /// </summary>
        [TestMethod]
        public void RemoveLibraryAlertsTest()
        {
            //Arrange
            var request = new DeleteDigibiebAlertRequest
            {
                UserId = 1
            };
            request.AlertIds.AddRange(new List<int> { 1 });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.RemoveLibraryAlerts(request);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status should be Success");
        }


        /// <summary>
        /// Scenario: Test method is verifying save digibieb alert method along with filters.
        /// Expectation: Response should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveDigibiebAlertWithFiltersTest()
        {
            //Arrange
            Data.Entity.Alert expectedData = null;
            bool isEdit = true;
            var requestData = new SaveAlertRequest
            {
                Name = "Test",
                Remarks = "Test-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Library,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation { SearchText = "druk", SortBy = TextSearchSortOrder.RelevanceDesc }
            };
            requestData.Filters.AddRange(new List<string> { "RecentlyAdded:RAWB$$RAMB" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:BJu]]></fq></query><query><fq><![CDATA[RecentlyAdded:RAWB$$RAMB]]></fq></query></filterqueries>");
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockAlertRepository.Setup(x => x.SaveLibraryAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Callback((Data.Entity.Alert data, bool b) => { expectedData = data; isEdit = b; }).Verifiable();
            _mockSearchInfoXmlGenerator.Setup(x => x.Generate(It.IsAny<string>())).Returns("<all><SearchText><![CDATA[druk]]></SearchText><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy><BreadCrumb><![CDATA[BJu, Last week (7 days) , Last month (30 days)]]></BreadCrumb></all>");
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Last week (7 days) , Last month (30 days)");
            _mockLanguageRepository.Setup(x => x.GetLanguageId(It.IsAny<string>())).Returns(1);

            //Act
            var actual = _target.SaveLibraryAlert(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(false, isEdit, "Expected bool value should be same");
            Assert.AreEqual(1, expectedData.LanguageId);
            Assert.IsNotNull(expectedData);
            Assert.IsNotNull(expectedData.SearchInfo);
            Assert.IsNotNull(expectedData.FilterQueries);
            Assert.AreEqual("<all><SearchText><![CDATA[druk]]></SearchText><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy><BreadCrumb><![CDATA[BJu, Last week (7 days) , Last month (30 days)]]></BreadCrumb></all>", expectedData.SearchInfo);
            Assert.AreEqual("<filterqueries><query><fq><![CDATA[Publisher:BJu]]></fq></query><query><fq><![CDATA[RecentlyAdded:RAWB$$RAMB]]></fq></query></filterqueries>", expectedData.FilterQueries);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockAlertRepository.Verify(x => x.SaveLibraryAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

    }
}
