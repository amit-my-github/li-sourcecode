using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Field;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature document information provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureDocumentInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureDocumentInformationProvider _target;
        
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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _target = new SpecialFeatureDocumentInformationProvider(subSiteCode, MockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object)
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
        /// Scenario: Test "ResetTest" method to reset important properties and instances.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange
            _target.CompanyId = 729;
            _target.UserId = 114907;

            //Act
            _target.Reset();

            //Assert
            Assert.AreEqual(0, _target.UserId);
            Assert.AreEqual(0, _target.CompanyId);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentInformation" method with null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetDocumentInformationWithNullTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;

            //Act
            var actual = _target.GetDocumentInformation(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentInformation" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetDocumentInformationTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 2;
            _target.UserId = 11109;
            const string documentId = "12345678";
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetDocument());

            //Act
            var actual = _target.GetDocumentInformation(documentId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Fields.Count);
            Assert.AreEqual("12345678", actual.GetValue<string>(SearchIndex.Id));
            Assert.AreEqual(2, actual.GetValue<string[]>(SearchIndex.SpecialFeatures).Count());
        }

        /// <summary>
        /// Scenario: Test "GetDocumentIdByLawId" method with null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ByLaw")]
        [TestMethod]
        public void GetDocumentIdByLawIdWithNullTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 2;
            _target.UserId = 11109;

            //Act
            var actual = _target.GetDocumentIdByLawId(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentIdByLawId" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ByLaw")]
        [TestMethod]
        public void GetDocumentIdByLawIdTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 2;
            _target.UserId = 11109;
            const string lawId = "BWBR0001840";
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetLawDocument());

            //Act
            var actual = _target.GetDocumentIdByLawId(lawId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("14340722", actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns document</returns>
        private static SolrResult GetDocument()
        {
            return new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "12345678"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0001840"}),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.PrimaryTitle, "Grondwet"),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"23456", "34562"}),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}",
                                "ECLI|fq=SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592"
                            })
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the law document.
        /// </summary>
        /// <returns>Returns document</returns>
        private static SolrResult GetLawDocument()
        {
            return new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340722")
                        }
                    }
                }
            };
        }

        #endregion
    }
}
