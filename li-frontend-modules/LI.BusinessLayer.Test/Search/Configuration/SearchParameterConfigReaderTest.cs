using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace LI.BusinessLayer.Test.Search.Configuration
{
    /// <summary>
    /// Search parameter configuration reader test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SearchParameterConfigReaderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchParameterConfigReader _target;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _mockDirectoryWrapper;

        /// <summary>
        /// The mock directory information wrapper
        /// </summary>
        private Mock<IDirectoryInfoWrapper> _mockDirectoryInfoWrapper;

        /// <summary>
        /// The mock placeholder provider
        /// </summary>
        private Mock<IPlaceholderProvider> _mockPlaceholderProvider;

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
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockDirectoryWrapper = new Mock<IDirectoryWrapper>();
            _mockDirectoryInfoWrapper = new Mock<IDirectoryInfoWrapper>();
            _mockPlaceholderProvider = new Mock<IPlaceholderProvider>();
            _target = new SearchParameterConfigReader(_mockFileWrapper.Object, _mockDirectoryWrapper.Object, _mockDirectoryInfoWrapper.Object, _mockPlaceholderProvider.Object)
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
        /// Scenario: Test method for "Read".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ReadTest()
        {
            //Arrange
            _mockFileWrapper.SetupSequence(x => x.ReadXml(It.IsAny<string>())).Returns(TestResourceHelper.GetData("SearchParameters.xml")).Returns(TestResourceHelper.GetData("SearchParameters_NoQueryConstructor.xml")).Returns((XDocument)null);
            SetupStructure();
            ArrangeMock();

            //Act
            var actual = _target.Read();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.IsTrue(actual.ContainsKey(SearchParameterConfigReader.DefaultConfig));
            Assert.IsTrue(actual.ContainsKey(SubSiteCode.LegalIntelligence));
            Assert.IsFalse(actual.ContainsKey(SubSiteCode.PublicIntelligence));
            Assert.AreEqual(4, actual[SearchParameterConfigReader.DefaultConfig].Parameters.Count);
            Assert.AreEqual(49, actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.Count);
            Assert.AreEqual(14, actual[SearchParameterConfigReader.DefaultConfig].HighlightParameters.Count);
            Assert.AreEqual(1, actual[SubSiteCode.LegalIntelligence].Parameters.Count);
            Assert.AreEqual(0, actual[SubSiteCode.LegalIntelligence].QueryParameters.Count);
            Assert.AreEqual(0, actual[SubSiteCode.LegalIntelligence].HighlightParameters.Count);
            Assert.AreEqual("defType=lilu&cpb=1", actual[SearchParameterConfigReader.DefaultConfig].Parameters[SearchParameter.FixedSolrQueryParameters]);
            Assert.AreEqual("q", actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(0).Name);
            Assert.AreEqual("all", actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(0).Function);
            Assert.AreEqual(2, actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(0).Languages.Count);
            Assert.AreEqual("_query_:\"{!func}query($scaleQuery)\" AND _query_:\"{!func}product(sum(10,query($scaleQuery)),product(if(exists(query($booksQ)),4,if(exists(query($legislationQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.03,100,15),if(exists(query($rechtspraakQ)),recip(div(max(0,ms(NOW,DateEnactment)),86400000),0.05,300,10),if(exists(query($newsQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.15,300,10),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.05,250,10))))),0.045))\" AND _query_:\"{!func}map(query($lowRankQ),0,0,100,0.00001)\" AND _query_:\"{!func}product(sum(10,query($scaleQuery)),product(if(exists(query($rechtspraakQ)),if(exists(query($annotatedQ)),3,if(exists(query($highCourtQ)),1,-1)),0),0.045))\" AND _query_:\"{!func}product(sum(10,query($scaleQuery)),product(if(exists(query($legislationBoostQ)),if(exists(query($expiredQ)),4,5),0),0.045))\"", actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(0).Value);
            Assert.AreEqual("q", actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(7).Name);
            Assert.AreEqual("simple-search-without-ranking", actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(7).Function);
            Assert.AreEqual("_query_:\"{!lithes v=$userQuery qf=$queryFields name=NL pf=$phraseField q.op=$queryOperator}\"", actual[SearchParameterConfigReader.DefaultConfig].QueryParameters.ElementAt(7).Value);
            Assert.AreEqual("_query_:\"{!lithes v=$userQuery qf=$queryFields name=NL pf=$phraseField q.op=$queryOperator}\"", actual[SearchParameterConfigReader.DefaultConfig].HighlightParameters.ElementAt(3).Value);
            Assert.AreEqual("defType=lilu&cpb=1", actual[SubSiteCode.LegalIntelligence].Parameters[SearchParameter.FixedSolrQueryParameters]);
            Assert.AreEqual("https://solr.test.legalintelligence.com/solr/Legal/", actual[SearchParameterConfigReader.DefaultConfig].Parameters[SearchParameter.SolrCloudSpellcheckUrl]);
            Assert.AreEqual("5", actual[SearchParameterConfigReader.DefaultConfig].Parameters[SearchParameter.SpellcheckMaxWordFrequency]);
            Assert.AreEqual("100", actual[SearchParameterConfigReader.DefaultConfig].Parameters[SearchParameter.SpellcheckMinAlternateFrequency]);
            Assert.AreEqual("notnormalised", actual[SearchParameterConfigReader.DefaultConfig].SpellcheckParameters.ElementAt(3).Value);
            Assert.AreEqual("20", actual[SearchParameterConfigReader.DefaultConfig].SpellcheckParameters.ElementAt(0).Value);
            Assert.AreEqual(11, actual[SearchParameterConfigReader.DefaultConfig].MoreLikeThisParameters.Count);
            Assert.AreEqual("Text_Text_2", actual[SearchParameterConfigReader.DefaultConfig].MoreLikeThisParameters.First().Value);
            Assert.AreEqual("25", actual[SearchParameterConfigReader.DefaultConfig].MoreLikeThisParameters.Last().Value);
        }

        /// <summary>
        /// Scenario: Test method for "Read" when no config exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ReadNoConfigTest()
        {
            //Arrange
            _mockFileWrapper.Setup(x => x.ReadXml(It.IsAny<string>())).Returns((XDocument)null);
            SetupStructure();
            ArrangeMock();

            //Act
            var actual = _target.Read();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Setups the structure.
        /// </summary>
        private static void SetupStructure()
        {
            var basePath = string.Format(CultureInfo.InvariantCulture, "{0}\\Config\\", AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'));
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }
            var liDirPath = basePath + "\\WEBSITE_LI";
            if (!Directory.Exists(liDirPath))
            {
                Directory.CreateDirectory(liDirPath);
            }
            var piDirPath = basePath + "\\WEBSITE_LI";
            if (!Directory.Exists(piDirPath))
            {
                Directory.CreateDirectory(piDirPath);
            }
        }

        /// <summary>
        /// Arranges the mock.
        /// </summary>
        private void ArrangeMock()
        {
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockDirectoryInfoWrapper.Setup(x => x.SetDirectoryInfo(It.IsAny<string>()));
            var liDir = new DirectoryInfoWrapper();
            liDir.SetDirectoryInfo(string.Format(CultureInfo.InvariantCulture, "{0}\\Config\\WEBSITE_LI", AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\')));
            var piDir = new DirectoryInfoWrapper();
            piDir.SetDirectoryInfo(string.Format(CultureInfo.InvariantCulture, "{0}\\Config\\WEBSITE_PI", AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\')));
            _mockDirectoryInfoWrapper.Setup(x => x.GetDirectories()).Returns(new IDirectoryInfoWrapper[] { liDir, piDir });
            _mockPlaceholderProvider.Setup(x => x.GetPlaceholder(It.IsAny<ICollection<string>>())).Returns(GetPlaceholder());
        }

        /// <summary>
        /// Gets the placeholder.
        /// </summary>
        /// <returns>Returns placeholders</returns>
        private static IDictionary<string, string> GetPlaceholder()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"solr.cloud.search.core.url", "https://solr.test.legalintelligence.com/solr/Legal" }
            };
        }

        #endregion
    }
}