using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search.Lexicon;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Lexicon
{
    /// <summary>
    /// Jel dictionary provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    [TestClass]
    public class JelDictionaryProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IJelDictionaryProvider _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _target = new JelDictionaryProvider(SubSiteCode.DefaultSubSiteCode, _mockCompanyRepository.Object, _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object)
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
        /// Scenario: Test method for testing Get the dictionaries method.
        /// Expectation: response should not be null
        /// </summary>
        [TestMethod]
        public void GetDictionariesTest()
        {
            //Arrange
            const int userId = 345657;
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(342);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Source", new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Juridisch-Economisch Lexicon NL-EN", 52)
                        }
                    }
                }

            });

            //Act
            var actual = _target.GetDictionaries(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for testing Get the dictionaries for English Dutch source method.
        /// Expectation: response should not be null
        /// </summary>
        [TestMethod]
        public void GetDictionariesForEnglishDutchSourceTest()
        {
            //Arrange
            const int userId = 345657;
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(342);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Source", new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Juridisch-Economisch Lexicon EN-NL", 5),
                            new KeyValuePair<string, int>("Juridisch-Economisch Lexicon NL-EN", 2),
                            new KeyValuePair<string, int>("Juridisch-Economisch Lexicon NL-DE (Wolters Kluwer)", 2)
                        }
                    },
                    {
                        "AccessCode", new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("KLU_JUR_LEX_EN", 5),
                            new KeyValuePair<string, int>("KLU_Jur_Lex", 2)
                        }
                    }
                }

            });

            //Act
            var actual = _target.GetDictionaries(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to test Get the dictionaries for empty sources method.
        /// </summary>
        [TestMethod]
        public void GetDictionariesForEmptySourcesTest()
        {
            //Arrange
            const int userId = 345657;
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(342);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()));

            //Act
            var actual = _target.GetDictionaries(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion
    }
}
