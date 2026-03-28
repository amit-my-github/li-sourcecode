using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Language;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search.SourceSearch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert Writer test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AlertWriterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertWriter _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock awareness widget-manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock dossier alert mapping manager
        /// </summary>
        private Mock<IDossierAlertMappingManager> _mockDossierAlertMappingManager;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The save alert unit of work
        /// </summary>
        private ISaveAlertUnitOfWork _saveAlertUnitOfWork;

        /// <summary>
        /// a alert filter generator
        /// </summary>
        private Mock<IAlertFilterGenerator> _alertFilterGenerator;

        /// <summary>
        /// The mock dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

        /// <summary>
        /// The mock dossier management
        /// </summary>
        private Mock<IDossierManagement> _mockDossierManagement;

        /// <summary>
        /// The mock sub dossier management
        /// </summary>
        private Mock<ISubDossierManagement> _mockSubDossierManagement;

        /// <summary>
        /// The mock search information XML generator
        /// </summary>
        private Mock<ISearchInfoXmlGenerator> _mockSearchInfoXmlGenerator;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock custom filter manager
        /// </summary>
        private Mock<ICustomFilterManager> _mockCustomFilterManager;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock alert writer request authorization
        /// </summary>
        private Mock<IAlertWriterRequestAuthorization> _mockAlertWriterRequestAuthorization;

        /// <summary>
        /// The mock alert writer dossier mapper
        /// </summary>
        private Mock<IAlertWriterDossierMapper> _mockAlertWriterDossierMapper;

        /// <summary>
        /// The mock language repository
        /// </summary>
        private Mock<ILanguageRepository> _mockLanguageRepository;

        /// <summary>
        /// The mock log
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockLog;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockDossierAlertMappingManager = new Mock<IDossierAlertMappingManager>();
            _alertFilterGenerator = new Mock<IAlertFilterGenerator>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _mockDossierManagement = new Mock<IDossierManagement>();
            _mockSubDossierManagement = new Mock<ISubDossierManagement>();
            _mockSearchInfoXmlGenerator = new Mock<ISearchInfoXmlGenerator>();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockCustomFilterManager = new Mock<ICustomFilterManager>();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockSourceInformationProvider.SetupGet(x => x.Sources).Returns(new List<string>());
            _mockAlertWriterRequestAuthorization = new Mock<IAlertWriterRequestAuthorization>();
            _mockAlertWriterDossierMapper = new Mock<IAlertWriterDossierMapper>();
            _mockLanguageRepository = new Mock<ILanguageRepository>();
            _mockLog = new Mock<BusinessLayer.Logging.ILogger>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _saveAlertUnitOfWork = new SaveAlertUnitOfWork(_mockAlertRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockAlertPreSelectionProfileMappingRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockHomepageAwarenessRepository.Object, _mockDossierRepository.Object, _mockLanguageRepository.Object);
            _target = new AlertWriter(subSiteCode, _saveAlertUnitOfWork, _alertFilterGenerator.Object, _mockAwarenessWidgetManager.Object, _mockDossierTagNavigationProvider.Object, _mockSearchInfoXmlGenerator.Object, _mockSubSiteInformation.Object, _mockCustomFilterManager.Object, _mockSourceInformationProvider.Object, _mockCustomFilterAuthorization.Object, _mockAlertWriterRequestAuthorization.Object, _mockAlertWriterDossierMapper.Object, _mockLog.Object)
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
        /// Scenario: Test method is verifying save alert request nullable test.
        /// Expectation: Expected result should be successful.
        /// </summary>
        [TestMethod]
        public void ProcessRequestNullableTest()
        {
            //Act
            var actual = _target.ProcessRequest(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying basic search alert save process.
        /// Expectation: Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveBasicSearchAlertTest()
        {
            //Arrange 
            Data.Entity.Alert alert = null;
            bool isEdit = true;
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc,
                    BreadCrumb = "Alle resultaten > Kluwer > Algemeen > Boeken"
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Algemeen", "Source_HF:0|550_Boeken" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                    LinkedAlertNewsletterId = 1
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Callback(
                (Data.Entity.Alert a, bool b) => { alert = a; isEdit = b; });
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _alertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:Kluwer]]></fq></query><query><fq><![CDATA[LawArea:Algemeen]]></fq></query><query><fq><![CDATA[Source_HF:0|550_Boeken]]></fq></query></filterqueries>");
            _mockSearchInfoXmlGenerator.SetupGet(x => x.Breadcrumb).Returns(request.SearchInformation.BreadCrumb);
            _mockSearchInfoXmlGenerator.SetupGet(x => x.SortBy).Returns(request.SearchInformation.SortBy);
            _mockSearchInfoXmlGenerator.SetupGet(x => x.SearchText).Returns(request.SearchInformation.SearchText);
            _mockSearchInfoXmlGenerator.Setup(x => x.Generate(It.IsAny<string>())).Returns("<all><searchtext><![CDATA[Recht]]></searchtext><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy><BreadCrumb><![CDATA[Alle resultaten > Kluwer > Algemeen > Boeken]]></BreadCrumb></all>");
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLanguageRepository.Setup(x => x.GetLanguageId(It.IsAny<string>())).Returns(1);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            Assert.AreEqual(false, isEdit, "Expected bool value should be same");
            Assert.AreEqual("<all><searchtext><![CDATA[Recht]]></searchtext><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy><BreadCrumb><![CDATA[Alle resultaten > Kluwer > Algemeen > Boeken]]></BreadCrumb></all>", alert.SearchInfo, "SearchInfo should be same");
            Assert.AreEqual(1, alert.LanguageId);
            Assert.AreEqual("<filterqueries><query><fq><![CDATA[Publisher:Kluwer]]></fq></query><query><fq><![CDATA[LawArea:Algemeen]]></fq></query><query><fq><![CDATA[Source_HF:0|550_Boeken]]></fq></query></filterqueries>", alert.FilterQueries, "Filter value should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Test method is verifying SourceAndCatalog alert save process.
        /// Expectation: Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveSourceAndCatalogAlertTest()
        {
            //Arrange 
            Data.Entity.Alert alert = null;
            bool isEdit = true;
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.SourceAndCatalog,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = SourceSortOrder.PublicationDate
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            request.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Algemeen", "Source_HF:0|550_Boeken" });
            var dossierMapping = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierName = "Dossier-x",
                    LinkedAlertNewsletterId = 1
                }
            };
            request.MappedAlertDossiers.AddRange(dossierMapping);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Callback(
                (Data.Entity.Alert a, bool b) => { alert = a; isEdit = b; });
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _alertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[Publisher:Kluwer]]></fq></query><query><fq><![CDATA[LawArea:Algemeen]]></fq></query><query><fq><![CDATA[Source_HF:0|550_Boeken]]></fq></query></filterqueries>");
            _mockSearchInfoXmlGenerator.SetupGet(x => x.Breadcrumb).Returns(request.SearchInformation.BreadCrumb);
            _mockSearchInfoXmlGenerator.SetupGet(x => x.SortBy).Returns(request.SearchInformation.SortBy);
            _mockSearchInfoXmlGenerator.SetupGet(x => x.SearchText).Returns(request.SearchInformation.SearchText);
            _mockSearchInfoXmlGenerator.Setup(x => x.Generate(It.IsAny<string>())).Returns("<all><searchtext><![CDATA[Recht]]></searchtext><SortBy><![CDATA[PUBLICATIONDATE]]></SortBy></all>");
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLanguageRepository.Setup(x => x.GetLanguageId(It.IsAny<string>())).Returns(1);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            Assert.AreEqual(false, isEdit, "Expected bool value should be same");
            Assert.AreEqual("<all><searchtext><![CDATA[Recht]]></searchtext><SortBy><![CDATA[PUBLICATIONDATE]]></SortBy></all>", alert.SearchInfo, "SearchInfo should be same");
            Assert.AreEqual(1, alert.LanguageId);
            Assert.AreEqual("<filterqueries><query><fq><![CDATA[Publisher:Kluwer]]></fq></query><query><fq><![CDATA[LawArea:Algemeen]]></fq></query><query><fq><![CDATA[Source_HF:0|550_Boeken]]></fq></query></filterqueries>", alert.FilterQueries, "Filter value should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying max pinned awareness status.
        /// Expectation: Expectation: Expected result should be MaxPinnedAwarenessOnHomepage status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MaxPinnedAwarenessOnHomepageTest()
        {

            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                IsShowOnHomepage = true
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:696$$697$$190", "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockAwarenessWidgetManager.Setup(x => x.AddAwarenessOnPersonalHomepage(It.IsAny<AddAwarenessOnHomepageRequest>())).Returns(ResponseStatus.MaxAwarenessForHomepageLimitReached);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success + "_" + ResponseStatus.MaxAwarenessForHomepageLimitReached, actual, "Status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying max pinned awareness and  edit name.
        /// Expectation: Expectation: Expected result should success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MaxPinnedAwarenessOnHomepageEditTest()
        {

            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                IsShowOnHomepage = true
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:696$$697$$190", "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockHomepageAwarenessRepository.Setup(x => x.IsPinnedAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockAwarenessWidgetManager.Setup(x => x.AddAwarenessOnPersonalHomepage(It.IsAny<AddAwarenessOnHomepageRequest>())).Returns(ResponseStatus.MaxAwarenessForHomepageLimitReached);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");

        }

        /// <summary>
        /// Scenario: Test method is verifying source search alert save process.
        /// Expectation: Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveSourceSearchAlertTest()
        {

            //Arrange 
            Data.Entity.Alert alert = null;
            bool isEdit = true;
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.DocumentBrowserWithBron,
                SearchInformation = new SearchInformation
                {
                    BreadCrumb = "Alle resultaten > Algemeen > -Tijdschriften > NJF > 2020-2030"
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                Sources = { "NJF" }
            };
            request.Filters.AddRange(new List<string> { "-Source_HF:2|200_Tijdschriften|250_NJF|180_2020-2030", "LawArea:Algemeen" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Callback(
                (Data.Entity.Alert a, bool b) => { alert = a; isEdit = b; });
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(new List<SourceItem> { new SourceItem { Id = 5 } });
            _mockSearchInfoXmlGenerator.SetupGet(x => x.PublicationTitleIds).Returns("5");
            _mockSearchInfoXmlGenerator.SetupGet(x => x.DisplayCode).Returns("ñNJFñ");
            _mockSearchInfoXmlGenerator.SetupGet(x => x.Breadcrumb).Returns("Alle resultaten > Algemeen > -Tijdschriften > NJF > 2020-2030");
            _mockSourceInformationProvider.SetupGet(x => x.UserId).Returns(request.UserId);
            _mockSearchInfoXmlGenerator.Setup(x => x.Generate(It.IsAny<string>())).Returns("<all><PBSelectedNodes><![CDATA[5]]></PBSelectedNodes><PBBron><![CDATA[ñNJFñ]]></PBBron><BreadCrumb><![CDATA[Alle resultaten > Algemeen > -Tijdschriften > NJF > 2020-2030]]></BreadCrumb></all>");
            _alertFilterGenerator.Setup(x => x.GenerateAlertFilter(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>())).Returns("<filterqueries><query><fq><![CDATA[-Source_HF:2|200_Tijdschriften|250_NJF|180_2020-2030]]></fq></query><query><fq><![CDATA[LawArea:Algemeen]]></fq></query></filterqueries>");
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLanguageRepository.Setup(x => x.GetLanguageId(It.IsAny<string>())).Returns(1);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            Assert.AreEqual(1, _mockSourceInformationProvider.Object.UserId, "User Id should be same");
            Assert.AreEqual(false, isEdit, "Bool variable should be same");
            Assert.AreEqual("<all><PBSelectedNodes><![CDATA[5]]></PBSelectedNodes><PBBron><![CDATA[ñNJFñ]]></PBBron><BreadCrumb><![CDATA[Alle resultaten > Algemeen > -Tijdschriften > NJF > 2020-2030]]></BreadCrumb></all>", alert.SearchInfo, "SearchInfo value should be same");
            Assert.AreEqual("<filterqueries><query><fq><![CDATA[-Source_HF:2|200_Tijdschriften|250_NJF|180_2020-2030]]></fq></query><query><fq><![CDATA[LawArea:Algemeen]]></fq></query></filterqueries>", alert.FilterQueries, "Filter value should be same");
            Assert.AreEqual(1, alert.LanguageId);
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying parliament history search alert save process.
        /// Expectation: Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveParliamentHistorySearchAlertTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.ParliamentHistory,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc,
                    DocumentId = "1",
                    SpecialFeatureName = "xyz"
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                Sources = { "ABC" }
            };
            request.Filters.AddRange(new List<string> { "CustomFilters:1" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(new List<SourceItem> { new SourceItem { Id = 1 } });
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying dossier search alert save process.
        /// Expectation: Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveDossierSearchAlertTest()
        {

            //Arrange 
            var tags = new TagSelection
            {
                IncludedTags = { new List<long> { 789, 741 }, new List<long> { 782 } },
                ExcludedTags = { 781 }
            };
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Dossier,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht"
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                Sources = { "ABC" },
                DossierId = 1,
                SubDossierId = 1
            };
            request.Filters.AddRange(new List<string> { string.Concat(CustomNavigations.DossierTags, ":", "789$$741"), string.Concat("-", CustomNavigations.DossierTags, ":", "781") });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(new List<SourceItem> { new SourceItem { Id = 1 } });
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<List<string>>())).Returns(tags);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying comprehensive search alert save process.
        /// Expectation: Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveComprehensiveSearchAlertTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Comprehensive,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                Sources = { "ABC" }
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(new List<SourceItem> { new SourceItem { Id = 1 } });
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test is verifying alert max limit reach condition.
        /// Expectation: Returns status should be MaxLimitReached.
        /// </summary>
        [TestMethod]
        public void SaveAlertMaxLimitReachedTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(1001);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.MaxLimitReached);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test is verifying save alert alert max limit reach condition.
        /// Expectation: Returns status should be MaxLimitReached.
        /// </summary>
        [TestMethod]
        public void SaveAlertTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(0);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            Assert.AreEqual(ResponseStatus.Failure, actual, "Response status should be same");
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test is verifying dossier authorization access condition.
        /// Expectation: Returns status should be no access.
        /// </summary>
        [TestMethod]
        public void SaveAlertAuthorizeDossierAccessTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Dossier,
                UserId = 1,
                SearchInformation = new SearchInformation { DossierId = 1 }
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);

            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.NoAccess);
            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying edit search profile no access condition test.
        /// Expectation:Expected result status should be No Access.
        /// </summary>
        [TestMethod]
        public void SaveAlertEditSearchProfileNoAccessConditionTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                UserId = 1,
                IsEditSearchProfile = true
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.NoAccess);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying edit mode no access condition test.
        /// Expectation: Expected result status should be No Access.
        /// </summary>
        [TestMethod]
        public void SaveAlertEditModeNoAccessConditionTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                UserId = 1,
                IsEdit = true
            };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.NoAccess);


            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying a process of un authorize newsletter alert request.
        /// Expectation: Expected result should be no access.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAlertNewsletterAlertDossierMappingTest()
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
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse
            {
                DossierId = 1,
                Status = ResponseStatus.Success
            });
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);


            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying a dossier creation process.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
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
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status should be same");
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method is verifying a dossier sub creation process.
        /// Expectation: Expected result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAlertSubDossierCreationTest()
        {
            //Arrange
            var tags = new TagSelection
            {
                IncludedTags = { new List<long> { 789, 741 } },
                ExcludedTags = { 781 }
            };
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
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockDossierAlertMappingManager.Setup(x => x.ValidateAlertDossierMapping(It.IsAny<ICollection<DossierAlertMappingDetails>>(), It.IsAny<int>())).Returns(ResponseStatus.Valid);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<List<string>>())).Returns(tags);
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
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), DossierAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying to save alert with do not attach it to personal homepage.
        /// Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAlertWithDoNotShowOnPersonalHomepageOnTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockAlertRepository.Setup(x => x.GetAlertId(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierHeaderAlertMappingId(It.IsAny<int>())).Returns(1);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>())).Returns(DossierAlertMappingList);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying a save alert request when edit mode is on.
        /// Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAlertEditModeOnTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Id = 2345,
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                IsEdit = true
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockAlertRepository.Setup(x => x.GetAlertId(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Never);
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying a save alert request when edit mode is on.
        /// Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAlertEditSearchProfileModeOnTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                SearchInformation = new SearchInformation
                {
                    SearchText = "Recht",
                    SortBy = TextSearchSortOrder.RelevanceDesc
                },
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                UserId = 1,
                IsEditSearchProfile = true
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockAlertRepository.Setup(x => x.GetAlertId(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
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
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), DossierAuthorizationMode.Access)).Returns(true);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.NoAccess);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying a edit search profile condition test.
        /// Expectation: Expected result should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAlertEditSearchProfileTest()
        {
            //Arrange
            var alertInformation = new AlertDTO
            {
                SearchType = SearchType.Basic,
                Name = "Alert-x"
            };
            var request = new SaveAlertRequest
            {
                ExcludedFilters = new List<string> { "IssuingInstitution_HF:0|000_Europese Parlement" },
                Name = "Alert-1",
                Frequency = "D",
                IsEditSearchProfile = true,
                SearchType = SearchType.Basic,
                UserId = 1,
                SearchInformation = new SearchInformation()
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInformation);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);


            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status should be same");
            _mockLanguageRepository.Verify(x => x.GetLanguageId(It.IsAny<string>()), Times.Once);
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying a edit search profile.
        /// Expectation: Expected response should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void EditSearchProfileTest()
        {
            //Arrange
            var alertInformation = new AlertDTO
            {
                SearchType = SearchType.Basic,
                Name = "Alert-x"
            };
            var request = new SaveAlertRequest()
            {
                ExcludedFilters = new List<string> { "IssuingInstitution_HF:0|000_Europese Parlement" },
                Name = "Alert-x",
                Frequency = "D",
                IsEditSearchProfile = true,
                SearchType = SearchType.Basic,
                UserId = 1,
                SearchInformation = new SearchInformation()
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInformation);
            _mockAlertRepository.Setup(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>())).Returns(1).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(new AlertDTO { IsSeparateCC = true, CopyTo = "test@comx.com", NoAlertToOwner = false, SendAlertEmail = true, Frequency = "N" });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status should be same");
            _mockAlertRepository.Verify(x => x.SaveAlert(It.IsAny<Data.Entity.Alert>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying a dossier creation process.
        /// Expectation: Expected result should be valid.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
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
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockAlertWriterDossierMapper.Setup(x => x.ProcessDossierMapping(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.MaxDossiersReached);
            _mockAlertWriterRequestAuthorization.Setup(x => x.AuthorizeRequest(It.IsAny<SaveAlertRequest>())).Returns(ResponseStatus.Valid);

            //Act
            var actual = _target.ProcessRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxDossiersReached, actual, "Response status should be same");
        }

        #endregion

        #region  Test Data

        /// <summary>
        /// Gets the site information DTO.
        /// </summary>
        /// <value>
        /// The site information DTO.
        /// </value>
        private static SiteInformationDTO SubSiteInformation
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
        /// Gets the custom filters.
        /// </summary>
        /// <value>
        /// The custom filters.
        /// </value>
        private static DataSet CustomFilters
        {
            get
            {
                var response = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var customfilter = new DataTable { Locale = CultureInfo.InvariantCulture })
                {
                    customfilter.Columns.Add("ID", typeof(int));
                    customfilter.Columns.Add("Name", typeof(string));
                    customfilter.Columns.Add("ProfileData", typeof(string));
                    customfilter.Columns.Add("TextFilterData", typeof(string));
                    var customFilterRow = customfilter.NewRow();
                    customFilterRow["ID"] = 1;
                    customFilterRow["Name"] = "CustomFilter1";
                    customFilterRow["ProfileData"] = "[{\"Filters\":[\"Source:NJ\",\"Jurisdiction_HF:1|010_Nederland|010_Rechtspraak\"]}]";
                    customFilterRow["TextFilterData"] = @"{""1"":{""SearchText"":""recht"",""NotText"":""auto"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false}}";
                    customfilter.Rows.Add(customFilterRow);
                    response.Tables.Add(customfilter);
                }
                return response;
            }
        }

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
