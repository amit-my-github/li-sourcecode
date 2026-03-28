using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using FallbackCacheItem = LI.BusinessLayer.Document.FallbackCacheItem;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Fallback status provider test class
    /// </summary>
    [TestClass]
    public class FallbackStatusProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFallbackStatusProvider _target;

        /// <summary>
        /// The mock document fallback repository
        /// </summary>
        private Mock<IDocumentFallbackRepository> _mockDocumentFallbackRepository;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes
        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = "LI";
            _mockDocumentFallbackRepository = new Mock<IDocumentFallbackRepository>();
            _target = new FallbackStatusProvider(subSiteCode, new FallbackCache(MockCustomCacheClient.Object), _mockDocumentFallbackRepository.Object)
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
        /// Scenario: Test method for "GetStatus" when fallback ON at Publisher level.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenFallbackOnForPublisherTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Kluwer";
            _target.Sources.Add("NJ");
            _target.IsKluwerEipEnabledForCompany = true;

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" when fallback ON at Source level.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenFallbackOnForSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.Sources.Add("Rechtspraak.nl");
            _target.IsKluwerEipEnabledForCompany = true;

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" when fallback ON at both level.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenFallbackOnForBothLevelTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Kluwer";
            _target.Sources.Add("Asser (ad) Algemeen deel*");
            _target.IsKluwerEipEnabledForCompany = true;

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" when fallback off for source.
        /// Expectation: Status should be false. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenFallbackOffForSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.Sources.Add("EU Curia");

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" when Kluwer Eip disable for company.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenKluwerEipDisableForCompanyTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns((List<DocumentFallback>)null);
            _target.Publisher = "Kluwer";
            _target.Sources.Add("NJ");
            _target.IsKluwerEipEnabledForCompany = false;

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" for protected content.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusForProtectedContentTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns((List<DocumentFallback>)null);
            _target.Publisher = "SDU";
            _target.Sources.Add("AM");
            _target.DocumentUrl = "https://www.legalintelligence.com/protectedcontent/sdu/12678.pdf";

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalPresentationSource" when is local presentation source is on for publisher.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsLocalPresentationSourceWhenIsLocalPresentationSourceOnForPublisherTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Kluwer";
            _target.Sources.Add("NJ");
            _target.DocumentUrl = "https://www.navigator.nl/#/document/ide6b8506ab61837e438c345a57069ec81";

            //Act
            var actual = _target.IsLocalPresentationSource();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalPresentationSource" when is local presentation source is on for selected source.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsLocalPresentationSourceWhenIsLocalPresentationSourceOnForSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.Sources.Add("AFM");
            _target.DocumentUrl = "https://www.afm.nl/nl-nl/sector/actueel/2023/augustus/boete-nn";

            //Act
            var actual = _target.IsLocalPresentationSource();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalPresentationSource" when fallback off for is local presentation source.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsLocalPresentationSourceWhenIsLocalPresentationSourceOffForSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.Sources.Add("wetten.nl");
            _target.DocumentUrl = "https://wetten.overheid.nl/BWBR0001854#BoekEerste_TiteldeelVI_Artikel63";

            //Act
            var actual = _target.IsLocalPresentationSource();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalPresentationSource" with local content URL.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsLocalPresentationSourceWithLocalContentUrlTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "SDU";
            _target.Sources.Add("JOR");
            _target.DocumentUrl = "http://test.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOR-2018-203";

            //Act
            var actual = _target.IsLocalPresentationSource();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalPresentationSource" with local content URL and Fallback type is ORIGINAL.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsLocalPresentationSourceWithLocalContentUrlAndFallbackOnTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "SDU";
            _target.Sources.Add("AM");
            _target.DocumentUrl = "http://test.legalintelligence.com/documents/local?publisher=SDU&extId=j-AM-2018-203";

            //Act
            var actual = _target.IsLocalPresentationSource();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalPresentationSource" when kluwer EIP is OFF.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsLocalPresentationSourceWhenKluwerEipOffTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns(new List<FallbackCacheItem>());
            _target.Publisher = "Kluwer";
            _target.Sources.Add("NJ");
            _target.IsKluwerEipEnabledForCompany = false;

            //Act
            var actual = _target.IsLocalPresentationSource();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLawBrowserSource" with non law browser source.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsLawBrowserSourceWithNonLawBrowserSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Kluwer";
            _target.Sources.Add("NJF");

            //Act
            var actual = _target.IsLawBrowserSource();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetGetLawBrowserSourcesTest" to get all law browser sources.
        /// Expectation: Returns list of law browser enabled sources. 
        ///</summary>
        [TestMethod]
        public void GetLawBrowserSourcesTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());

            //Act
            var actual = _target.GetLawBrowserSources();

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "IsLawBrowserSource" when is law browser source is on for selected source.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void IsLawBrowserSourceWhenIsLawBrowserSourceOnForSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.Sources.Add("wetten.nl");

            //Act
            var actual = _target.IsLawBrowserSource();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLawBrowserSource" when fallback off for is law browser source.
        /// Expectation: Status should be false. 
        ///</summary>
        [TestMethod]
        public void IsLawBrowserSourceWhenIsLawBrowserSourceOffForSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "SDU";
            _target.Sources.Add("AM");

            //Act
            var actual = _target.IsLawBrowserSource();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for set fallback 'ON' for source 'Rijksoverheid' and publication year is less then and equal to current year.
        /// Expectation: Status should be true. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rijksoverheid")]
        [TestMethod]
        public void GetStatusWhenFallbackOnForRijksoverheidTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.PublicationDate = DateTime.Now.AddYears(-3);
            _target.Sources.Add(SourceName.Rijksoverheid);

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" when fallback ON at Publisher and source with company level.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenFallbackOnForCompanyLevelPublisherWithSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Paris";
            _target.Sources.Add("AJ");
            _target.CompanyId = 2;

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetStatus" when fallback ON at Publisher with company level.
        /// Expectation: Status should be true. 
        ///</summary>
        [TestMethod]
        public void GetStatusWhenFallbackOnForCompanyLevelPublisherTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Rendement";
            _target.CompanyId = 2;

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsEligibleForJurisprudenceViewer" with non Rechtspraak.nl source.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsEligibleForJurisprudenceViewerWithNonJurisprudenceSourceTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Kluwer";
            _target.Sources.Add("NJF");

            //Act
            var actual = _target.IsEligibleForJurisprudenceViewer();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsEligibleForJurisprudenceViewer" when is Rechtspraak.nl source is ON.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsEligibleForJurisprudenceViewerWhenJurisprudenceSourceOnTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetFallbackData());
            _target.Publisher = "Diversen";
            _target.Sources.Add("Rechtspraak.nl");

            //Act
            var actual = _target.IsEligibleForJurisprudenceViewer();

            //Assert
            Assert.AreEqual(true, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the fallback data.
        /// </summary>
        /// <returns>
        /// Returns fallback data
        /// </returns>
        private static ICollection<DocumentFallback> GetFallbackData()
        {
            return new List<DocumentFallback>
            {
                new DocumentFallback
                {
                    Publisher = "Kluwer",
                    PresentationType = PresentationType.LocalContentPresentation
                },
                new DocumentFallback
                {
                    Source = "AFM",
                    Publisher = "Diversen",
                    PresentationType = PresentationType.LocalContentPresentation
                },
                new DocumentFallback
                {
                    Source = "Rechtspraak.nl",
                    Publisher = "Diversen",
                    PresentationType = PresentationType.JurisprudenceViewer
                },
                new DocumentFallback
                {
                    Source = "wetten.nl",
                    Publisher = "Diversen",
                    PresentationType = PresentationType.LawBrowser
                },
                new DocumentFallback
                {
                    Source = "AM",
                    Publisher = "SDU",
                    PresentationType = PresentationType.Original
                },
                new DocumentFallback
                {
                    Source = "Asser (ad) Algemeen deel*",
                    Publisher = "Kluwer",
                    PresentationType = PresentationType.Original
                },
                new DocumentFallback
                {
                    Source = "NJF",
                    Publisher = "Kluwer",
                    PresentationType = PresentationType.Original
                },
                new DocumentFallback
                {
                    Publisher = "Paris",
                    PresentationType = PresentationType.LocalContentPresentation,
                    Source = "AJ",
                    CompanyId = 2
                },
                new DocumentFallback
                {
                    Publisher = "Rendement",
                    PresentationType = PresentationType.LocalContentPresentation,
                    CompanyId = 2
                }
            };
        }

        #endregion
    }
}
