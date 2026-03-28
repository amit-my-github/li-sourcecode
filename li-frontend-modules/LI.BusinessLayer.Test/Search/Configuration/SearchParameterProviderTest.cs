using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Configuration
{
    /// <summary>
    /// Search parameter provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SearchParameterProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchParameterProvider _target;

        /// <summary>
        /// The mock search parameter configuration reader
        /// </summary>
        private Mock<ISearchParameterConfigReader> _mockSearchParameterConfigReader;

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
            _mockSearchParameterConfigReader = new Mock<ISearchParameterConfigReader>();
            _target = new SearchParameterProvider(_mockSearchParameterConfigReader.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            var pt = new PrivateType(typeof(SearchParameterProvider));
            pt.SetStaticFieldOrProperty("_config", null);
            _mockSearchParameterConfigReader.Setup(x => x.Read()).Returns(GetConfigData(false));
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
        /// Scenario: Test method for "GetKey".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetKeyTest()
        {
            //Arrange
            const string key = "FixedSolrQueryParameters";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string defaultValue = "test";

            //Act
            var actual = _target.GetKey(key, subSiteCode, defaultValue);

            //Assert
            Assert.AreEqual("defType=lilu&cpb=1", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetKey" when subsite file is not exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetKeyWhenSubSiteFileNotExistTest()
        {
            //Arrange
            const string key = "FixedSolrQueryParameters";
            const string subSiteCode = SubSiteCode.PublicIntelligence;
            const string defaultValue = "test";

            //Act
            var actual = _target.GetKey(key, subSiteCode, defaultValue);

            //Assert
            Assert.AreEqual("defType=lilu&cpb=1", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetKey" when key not exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetKeyWhenKeyNotExistTest()
        {
            //Arrange
            const string key = "FixedSolrQueryParameters1";
            const string subSiteCode = SubSiteCode.PublicIntelligence;
            const string defaultValue = "test";

            //Act
            var actual = _target.GetKey(key, subSiteCode, defaultValue);

            //Assert
            Assert.AreEqual("test", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetKey".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetKeyOfIntTypeTest()
        {
            //Arrange
            const string key = "key1";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const int defaultValue = 20;

            //Act
            var actual = _target.GetKey(key, subSiteCode, defaultValue);

            //Assert
            Assert.AreEqual(23, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetKey".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetKeyOfBooleanTypeTest()
        {
            //Arrange
            const string key = "key2";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const bool defaultValue = false;

            //Act
            var actual = _target.GetKey(key, subSiteCode, defaultValue);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetKey".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetKeyOfBooleanTypeWithIntValueTest()
        {
            //Arrange
            const string key = "key3";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const bool defaultValue = false;

            //Act
            var actual = _target.GetKey(key, subSiteCode, defaultValue);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "recht",
                Language = CultureCode.DutchNetherlands
            };

            //Act
            var actual = _target.GetQueryConstructor(applicationParameter, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\"", actual.Query);
            Assert.AreEqual(1, actual.QueryParameters.Count);
            Assert.AreEqual(0, actual.HighlightParameters.Count);
            Assert.AreEqual("userQuery", actual.QueryParameters.ElementAt(0).Key);
            Assert.AreEqual("recht", actual.QueryParameters.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor" when simple search
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorSimpleSearchTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.PublicIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "recht",
                Language = CultureCode.DutchNetherlands
            };

            //Act
            var actual = _target.GetQueryConstructor(applicationParameter, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("_query_:\"{!func}scale(query($scaleQuery),0,35)\" AND _query_:\"{!func}if(exists(query($booksQ)),4,if(exists(query($legislationQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.03,100,15),if(exists(query($rechtspraakQ)),recip(div(max(0,ms(NOW,DateEnactment)),86400000),0.05,300,10),if(exists(query($newsQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.15,300,10),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.05,250,10)))))\" AND _query_:\"{!func}map(query($lowRankQ),0,0,100,0.00001)\" AND _query_:\"{!func}if(exists(query($rechtspraakQ)),if(exists(query($annotatedQ)),3,if(exists(query($highCourtQ)),1,-1)),0)\" AND _query_:\"{!func}if(exists(query($legislationBoostQ)),if(exists(query($expiredQ)),4,5),0)\" AND _query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField boost=0.0 q.op=$queryOperator}\"", actual.Query);
            Assert.AreEqual(10, actual.QueryParameters.Count);
            Assert.AreEqual("{!lithes v=$userQuery qf=$queryFieldsNL name=NL pf=$phraseField}", GetParameter(actual.QueryParameters, "scaleQuery"));
            Assert.AreEqual("scale(query($scaleQuery),0,35)", GetParameter(actual.QueryParameters, "textQueryWeightFunction"));
            Assert.AreEqual("sum(5,div(100.0,sum(div(max(0,ms(NOW,DatePublication)),86400000),10.0)))", GetParameter(actual.QueryParameters, "dateBoostFunction"));
            Assert.AreEqual("sum(10,product(sub(10,div(100,sum(div(max(0,ms(NOW,DatePublication)),86400000),10))),sub(max(CitationBoostFactor,UsageBoostFactor),1)))", GetParameter(actual.QueryParameters, "bibliometricBoostFunction"));
            Assert.AreEqual("recht", GetParameter(actual.QueryParameters, "userQuery"));
            Assert.AreEqual(null, GetParameter(actual.QueryParameters, "authorQuery"));
            Assert.AreEqual(null, GetParameter(actual.QueryParameters, "titleQuery"));
            Assert.AreEqual(null, GetParameter(actual.QueryParameters, "notQuery"));
            Assert.AreEqual(null, GetParameter(actual.QueryParameters, "userAdvanceQuery"));
            Assert.AreEqual("AND", GetParameter(actual.QueryParameters, "queryOperator"));
            Assert.AreEqual("Authors_Search", GetParameter(actual.QueryParameters, "authorField"));
            Assert.AreEqual("Text_Plain_3", GetParameter(actual.QueryParameters, "plainTextField"));
            Assert.AreEqual("Text_Text_2 Title_Text_2^1.2 Summary_Text_2^1.1", GetParameter(actual.QueryParameters, "queryFieldsNL"));
            Assert.AreEqual(1, actual.HighlightParameters.Count);
            Assert.AreEqual("_query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField q.op=$queryOperator}\"", GetParameter(actual.HighlightParameters, "hl.q"));
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor" when advance search
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorAdvanceSearchTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.PublicIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "*",
                TitleQuery = "auto",
                AuthorQuery = "jems",
                NotQuery = "van ECLI:NL:PHR:2017:73",
                BooleanWildcardSearch = true,
                QueryOperator = "OR",
                Language = CultureCode.DutchNetherlands
            };

            //Act
            var actual = _target.GetQueryConstructor(applicationParameter, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("_query_:\"{!func}scale(query($scaleQuery),0,35)\" AND _query_:\"{!func}if(exists(query($booksQ)),4,if(exists(query($legislationQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.03,100,15),if(exists(query($rechtspraakQ)),recip(div(max(0,ms(NOW,DateEnactment)),86400000),0.05,300,10),if(exists(query($newsQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.15,300,10),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.05,250,10)))))\" AND _query_:\"{!func}map(query($lowRankQ),0,0,100,0.00001)\" AND _query_:\"{!func}if(exists(query($rechtspraakQ)),if(exists(query($annotatedQ)),3,if(exists(query($highCourtQ)),1,-1)),0)\" AND _query_:\"{!func}if(exists(query($legislationBoostQ)),if(exists(query($expiredQ)),4,5),0)\" AND _query_:\"{!lucene v=$userAdvanceQuery df=$plainTextField pf=$phraseField q.op=$queryOperator}\" AND _query_:\"{!lucene v=$titleQuery df=Title_Text_2 pf=$phraseField q.op=AND}\" AND _query_:\"{!lucene df=$authorField q.op=AND v=$authorQuery}\"", actual.Query);
            Assert.AreEqual(15, actual.QueryParameters.Count);
            Assert.AreEqual("{!lucene df=$plainTextField q.op=OR v=$notQuery}", GetParameter(actual.QueryParameters, "fq"));
            Assert.AreEqual("*:*", GetParameter(actual.QueryParameters, "userAdvanceQuery"));
            Assert.AreEqual("*:*", GetParameter(actual.QueryParameters, "userQuery"));
            Assert.AreEqual("\"jems\"*", GetParameter(actual.QueryParameters, "authorQuery"));
            Assert.AreEqual("auto", GetParameter(actual.QueryParameters, "titleQuery"));
            Assert.AreEqual("(*:* NOT (van ECLI\\:NL\\:PHR\\:2017\\:73))", GetParameter(actual.QueryParameters, "notQuery"));
            Assert.AreEqual("OR", GetParameter(actual.QueryParameters, "queryOperator"));
            Assert.AreEqual("Authors_Search", GetParameter(actual.QueryParameters, "authorField"));
            Assert.AreEqual("Text_Plain_3", GetParameter(actual.QueryParameters, "plainTextField"));
            Assert.AreEqual("Text_Text_2 Title_Text_2^1.2 Summary_Text_2^1.1", GetParameter(actual.QueryParameters, "queryFieldsNL"));
            Assert.AreEqual(1, actual.HighlightParameters.Count);
            Assert.AreEqual("_query_:\"{!lucene v=$userAdvanceQuery df=$plainTextField pf=$phraseField q.op=$queryOperator}\"", GetParameter(actual.HighlightParameters, "hl.q"));
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor" when config is not exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorNoConfigTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockSearchParameterConfigReader.Setup(x => x.Read()).Returns(new Dictionary<string, SearchParameterData>(StringComparer.OrdinalIgnoreCase));

            //Act
            var actual = _target.GetQueryConstructor(null, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Query);
            Assert.AreEqual(0, actual.QueryParameters.Count);
            Assert.AreEqual(0, actual.HighlightParameters.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor" to get spellcheck suggestions
        /// Expectation: Result should be match with expected result for defined spellcheck parameters. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorSpellcheckTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.PublicIntelligence;

            //Act
            var actual = _target.GetQueryConstructor(new ApplicationParameter{ Language = CultureCode.DutchNetherlands }, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.SpellcheckParameters.Count);
            Assert.AreEqual("notnormalised", GetParameter(actual.SpellcheckParameters, "spellcheck.dictionary"));
            Assert.AreEqual("20", GetParameter(actual.SpellcheckParameters, "spellcheck.count"));
        }

        /// <summary>
        /// Scenario: Test method for "GetPersonalFilterQuery" when advance search
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPersonalFilterQueryTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.PublicIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "vogel",
                NotQuery = "kip",
                BooleanWildcardSearch = true,
                QueryOperator = "OR",
                Language = CultureCode.DutchNetherlands
            };
            const string parameterSuffix = "1";

            //Act
            var actual = _target.GetPersonalFilterQuery(applicationParameter, parameterSuffix, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("(_query_:\"{!lucene v=$userAdvanceQuery_1 df=$plainTextField pf=$phraseField q.op=$queryOperator_1}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_1}\")", actual.Query);
            Assert.AreEqual(3, actual.QueryParameters.Count);
            Assert.AreEqual("vogel", GetParameter(actual.QueryParameters, "userAdvanceQuery_1"));
            Assert.AreEqual("(*:* NOT (kip))", GetParameter(actual.QueryParameters, "notQuery_1"));
            Assert.AreEqual("OR", GetParameter(actual.QueryParameters, "queryOperator_1"));
        }

        /// <summary>
        /// Scenario: Test method for "GetPersonalFilterQuery" without not query
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPersonalFilterQueryWithoutNotQueryTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.PublicIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "vogel",
                Language = CultureCode.DutchNetherlands
            };
            const string parameterSuffix = "1";

            //Act
            var actual = _target.GetPersonalFilterQuery(applicationParameter, parameterSuffix, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("(_query_:\"{!lithes qf=$queryFieldsNL pf=$phraseField q.op=$queryOperator_1 v=$userQuery_1}\")", actual.Query);
            Assert.AreEqual(2, actual.QueryParameters.Count);
            Assert.AreEqual("vogel", GetParameter(actual.QueryParameters, "userQuery_1"));
            Assert.AreEqual("AND", GetParameter(actual.QueryParameters, "queryOperator_1"));
        }

        /// <summary>
        /// Scenario: Test method for "GetPersonalFilterQuery" when config is not exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPersonalFilterQueryNoConfigTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string parameterSuffix = "1";
            _mockSearchParameterConfigReader.Setup(x => x.Read()).Returns(new Dictionary<string, SearchParameterData>(StringComparer.OrdinalIgnoreCase));

            //Act
            var actual = _target.GetPersonalFilterQuery(null, parameterSuffix, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Query);
            Assert.AreEqual(0, actual.QueryParameters.Count);
            Assert.AreEqual(0, actual.HighlightParameters.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorWithoutRankingQueryTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.TaxIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "recht",
                QueryWithoutRanking = true,
                Language = CultureCode.DutchNetherlands
            };

            //Act
            var actual = _target.GetQueryConstructor(applicationParameter, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("_query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField q.op=$queryOperator}\"", actual.Query);
            Assert.AreEqual(6, actual.QueryParameters.Count);
            Assert.AreEqual("userQuery", actual.QueryParameters.ElementAt(0).Key);
            Assert.AreEqual("recht", actual.QueryParameters.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method when request for more like this parameters and config does not exists.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMoreLikeThisQueryConstructorWhenNoConfigTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockSearchParameterConfigReader.Setup(x => x.Read()).Returns(new Dictionary<string, SearchParameterData>(StringComparer.OrdinalIgnoreCase));

            //Act
            var actual = _target.GetMoreLikeThisQueryConstructor(subSiteCode, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.MoreLikeThisParameters.Count);
        }

        /// <summary>
        /// Scenario: Test method when request for more like this parameters when requested subsite config doesn't exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMoreLikeThisQueryConstructorWithDefaultConfigTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.PublicIntelligence;

            //Act
            var actual = _target.GetMoreLikeThisQueryConstructor(subSiteCode, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.MoreLikeThisParameters.Count);
            Assert.AreEqual("Text_Text_2", GetParameter(actual.MoreLikeThisParameters, "mlt.fl"));
            Assert.AreEqual("list", GetParameter(actual.MoreLikeThisParameters, "mlt.interestingTerms"));
            Assert.AreEqual("1", GetParameter(actual.MoreLikeThisParameters, "mlt.mintf"));
            Assert.AreEqual("20", GetParameter(actual.MoreLikeThisParameters, "mlt.maxqt"));
            Assert.AreEqual("false", GetParameter(actual.MoreLikeThisParameters, "mlt.match.include"));
            Assert.AreEqual("2", GetParameter(actual.MoreLikeThisParameters, "mlt.mindf"));
            Assert.AreEqual("10000", GetParameter(actual.MoreLikeThisParameters, "mlt.maxdf"));
            Assert.AreEqual("2", GetParameter(actual.MoreLikeThisParameters, "mlt.minwl"));
            Assert.AreEqual("25", GetParameter(actual.MoreLikeThisParameters, "mlt.maxwl"));
        }

        /// <summary>
        /// Scenario: Test method when request for more like this parameters when requested subsite config exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMoreLikeThisQueryConstructorWithRelatedSubSiteConfigTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.TaxIntelligence;
            _mockSearchParameterConfigReader.Setup(x => x.Read()).Returns(GetConfigData(true));

            //Act
            var actual = _target.GetMoreLikeThisQueryConstructor(subSiteCode, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.MoreLikeThisParameters.Count);
            Assert.AreEqual("Text_Text_2", GetParameter(actual.MoreLikeThisParameters, "mlt.fl"));
            Assert.AreEqual("list", GetParameter(actual.MoreLikeThisParameters, "mlt.interestingTerms"));
            Assert.AreEqual("1", GetParameter(actual.MoreLikeThisParameters, "mlt.mintf"));
            Assert.AreEqual("25", GetParameter(actual.MoreLikeThisParameters, "mlt.maxqt"));
            Assert.AreEqual("false", GetParameter(actual.MoreLikeThisParameters, "mlt.match.include"));
            Assert.AreEqual("2", GetParameter(actual.MoreLikeThisParameters, "mlt.mindf"));
            Assert.AreEqual("10000", GetParameter(actual.MoreLikeThisParameters, "mlt.maxdf"));
            Assert.AreEqual("2", GetParameter(actual.MoreLikeThisParameters, "mlt.minwl"));
            Assert.AreEqual("25", GetParameter(actual.MoreLikeThisParameters, "mlt.maxwl"));
        }
        
        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor" for BoostWithoutFilter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorForBoostWithoutFilterTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.TaxIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "recht",
                IsBoostWithoutFilter = true,
                Language = CultureCode.DutchNetherlands
            };

            //Act
            var actual = _target.GetQueryConstructor(applicationParameter, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("_query_:\"{!func}scale(query($scaleQuery),0,35)\"", actual.Query);
            Assert.AreEqual(7, actual.QueryParameters.Count);
            Assert.AreEqual("userQuery", actual.QueryParameters.ElementAt(0).Key);
            Assert.AreEqual("recht", actual.QueryParameters.ElementAt(0).Value);
            Assert.AreEqual("scaleQuery", actual.QueryParameters.ElementAt(6).Key);
        }

        /// <summary>
        /// Scenario: Test method for "GetQueryConstructor" for BoostWithFilter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryConstructorForBoostWithFilterTest()
        {
            //Arrange
            const string subSiteCode = SubSiteCode.TaxIntelligence;
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = "recht",
                IsBoostWithFilter = true,
                Language = CultureCode.DutchNetherlands
            };

            //Act
            var actual = _target.GetQueryConstructor(applicationParameter, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("_query_:\"{!func}scale(query($scaleQuery),0,35)\" AND _query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField boost=0.0 q.op=$queryOperator}\"", actual.Query);
            Assert.AreEqual(7, actual.QueryParameters.Count);
            Assert.AreEqual("userQuery", actual.QueryParameters.ElementAt(0).Key);
            Assert.AreEqual("recht", actual.QueryParameters.ElementAt(0).Value);
            Assert.AreEqual("scaleQuery", actual.QueryParameters.ElementAt(6).Key);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the parameter.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <param name="name">The name.</param>
        /// <returns>Returns value</returns>
        private static string GetParameter(ICollection<KeyValuePair<string, string>> parameters, string name)
        {
            return parameters.Where(x => string.Equals(x.Key, name, StringComparison.Ordinal)).Select(x => x.Value).FirstOrDefault();
        }

        /// <summary>
        /// Gets the configuration data.
        /// </summary>
        /// <returns>Returns data</returns>
        private static IDictionary<string, SearchParameterData> GetConfigData(bool isMoreLikeThisSpecificSubSiteRequest)
        {
            var testData = new Dictionary<string, SearchParameterData>(StringComparer.OrdinalIgnoreCase);
            if (isMoreLikeThisSpecificSubSiteRequest)
            {
                testData.Add(SubSiteCode.TaxIntelligence, MoreLikeThisParameterForSpecificSubSite);
            }
            else
            {
                testData.Add(SearchParameterConfigReader.DefaultConfig, DefaultSearchParameterData);
                testData.Add(SubSiteCode.LegalIntelligence, SearchParameterDataForSpecificSubSite);   
            }
            return testData;
        }

        /// <summary>
        /// Gets the more like this parameter for specific sub site.
        /// </summary>
        /// <value>Returns search parameter data when there is specific sub site configuration file exist and having more like this parameters.</value>
        private static SearchParameterData MoreLikeThisParameterForSpecificSubSite
        {
            get
            {
                var moreLikeThisDataForSpecificSubSite = new SearchParameterData();
                AddMoreLikeThisParameters(moreLikeThisDataForSpecificSubSite, false);
                return moreLikeThisDataForSpecificSubSite;
            }
        }

        /// <summary>
        /// Gets the search parameter data for specific sub site.
        /// </summary>
        /// <value>
        /// The search parameter data for specific sub site.
        /// </value>
        private static SearchParameterData SearchParameterDataForSpecificSubSite
        {
            get
            {
                var liData = new SearchParameterData();
                liData.Parameters.Add("FixedSolrQueryParameters", "defType=lilu&cpb=1");
                liData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "all",
                    Value = "_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\""
                });
                liData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "userQuery",
                    Value = "{app.userQuery}"
                });
                liData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "userQuery",
                    Value = "{app.userQuery}"
                });
                return liData;
            }
        }
        
        /// <summary>
        /// Gets the default search parameter data.
        /// </summary>
        /// <value>Return default search parameter data.</value>
        private static SearchParameterData DefaultSearchParameterData
        {
            get
            {
                var defaultData = new SearchParameterData();
                defaultData.Parameters.Add("FixedSolrQueryParameters", "defType=lilu&cpb=1");
                defaultData.Parameters.Add("key1", "23");
                defaultData.Parameters.Add("key2", "true");
                defaultData.Parameters.Add("key3", "1");
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "all",
                    Value = "_query_:\"{!func}scale(query($scaleQuery),0,35)\" AND _query_:\"{!func}if(exists(query($booksQ)),4,if(exists(query($legislationQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.03,100,15),if(exists(query($rechtspraakQ)),recip(div(max(0,ms(NOW,DateEnactment)),86400000),0.05,300,10),if(exists(query($newsQ)),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.15,300,10),recip(div(max(0,ms(NOW,DatePublication)),86400000),0.05,250,10)))))\" AND _query_:\"{!func}map(query($lowRankQ),0,0,100,0.00001)\" AND _query_:\"{!func}if(exists(query($rechtspraakQ)),if(exists(query($annotatedQ)),3,if(exists(query($highCourtQ)),1,-1)),0)\" AND _query_:\"{!func}if(exists(query($legislationBoostQ)),if(exists(query($expiredQ)),4,5),0)\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "simple-search",
                    Value = "AND _query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField boost=0.0 q.op=$queryOperator}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "simple-search-without-ranking",
                    Value = "_query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField q.op=$queryOperator}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "boost-without-filter",
                    Value = "_query_:\"{!func}scale(query($scaleQuery),0,35)\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "boost-with-filter",
                    Value = "_query_:\"{!func}scale(query($scaleQuery),0,35)\" AND _query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField boost=0.0 q.op=$queryOperator}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "advanced-search",
                    Value = "AND _query_:\"{!lucene v=$userAdvanceQuery df=$plainTextField pf=$phraseField q.op=$queryOperator}\" "
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "fq",
                    Function = "not-search",
                    Value = "{!lucene df=$plainTextField q.op=OR v=$notQuery}"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "author-search",
                    Value = "AND _query_:\"{!lucene df=$authorField q.op=AND v=$authorQuery}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "q",
                    Function = "title-search",
                    Value = "AND _query_:\"{!lucene v=$titleQuery df=Title_Text_2 pf=$phraseField q.op=AND}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "fq",
                    Function = "personalfilter-simple-search",
                    Value = "_query_:\"{!lithes qf=$queryFieldsNL pf=$phraseField q.op={dynamic:$queryOperator} v={dynamic:$userQuery}}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "fq",
                    Function = "personalfilter-advanced-search",
                    Value = "_query_:\"{!lucene v={dynamic:$userAdvanceQuery} df=$plainTextField pf=$phraseField q.op={dynamic:$queryOperator}}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "fq",
                    Function = "personalfilter-not-search",
                    Value = "_query_:\"{!lucene df=$plainTextField q.op=OR v={dynamic:$notQuery}}\""
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "userQuery",
                    Value = "{app.userQuery}"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "userAdvanceQuery",
                    Value = "{app.userQuery}",
                    Escape = true
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "authorQuery",
                    Value = "\"{app.authorQuery}\"*"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "titleQuery",
                    Value = "{app.titleQuery}",
                    Escape = true
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "notQuery",
                    Value = "(*:* NOT ({app.notQuery}))",
                    Escape = true
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "queryOperator",
                    Value = "{app.queryOperator}"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "queryFieldsNL",
                    Value = "Text_Text_2 Title_Text_2^1.2 Summary_Text_2^1.1"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "authorField",
                    Value = "Authors_Search"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "plainTextField",
                    Value = "Text_Plain_3"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "phraseField",
                    Value = "Text_Plain_3"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "scaleQuery",
                    Value = "{!lithes v=$userQuery qf=$queryFieldsNL name=NL pf=$phraseField}"
                });
                defaultData.HighlightParameters.Add(new QueryParameterV2
                {
                    Name = "hl.q",
                    Value = "_query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField q.op=$queryOperator}\"",
                    Function = "simple-search"
                });
                defaultData.HighlightParameters.Add(new QueryParameterV2
                {
                    Name = "hl.q",
                    Value = "_query_:\"{!lucene v=$userAdvanceQuery df=$plainTextField pf=$phraseField q.op=$queryOperator}\"",
                    Function = "advanced-search"
                });
                defaultData.SpellcheckParameters.Add(new QueryParameterV2
                {
                    Name = "spellcheck.dictionary",
                    Value = "notnormalised"
                });
                defaultData.SpellcheckParameters.Add(new QueryParameterV2
                {
                    Name = "spellcheck.count",
                    Value = "20"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "textQueryWeightFunction",
                    Value = "scale(query($scaleQuery),0,35)"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "dateBoostFunction",
                    Value = "sum(5,div(100.0,sum(div(max(0,ms(NOW,DatePublication)),86400000),10.0)))"
                });
                defaultData.QueryParameters.Add(new QueryParameterV2
                {
                    Name = "bibliometricBoostFunction",
                    Value = "sum(10,product(sub(10,div(100,sum(div(max(0,ms(NOW,DatePublication)),86400000),10))),sub(max(CitationBoostFactor,UsageBoostFactor),1)))"
                });
                AddMoreLikeThisParameters(defaultData, true);
                return defaultData;
            }
        }

        /// <summary>
        /// Adds the more like this parameters.
        /// </summary>
        /// <param name="searchParameterData">The search parameter data.</param>
        /// <param name="isDefaultConfig">if request to get parameters from default config than set to <c>true</c> otherwise <c>false</c>.</param>
        private static void AddMoreLikeThisParameters(SearchParameterData searchParameterData, bool isDefaultConfig)
        {
            if (searchParameterData != null)
            {
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.fl",
                    Value = "Text_Text_2"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.interestingTerms",
                    Value = "list"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.mintf",
                    Value = "1"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.maxqt",
                    Value = isDefaultConfig ? "20" : "25"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.match.include",
                    Value = "false"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.mindf",
                    Value = "2"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.maxdf",
                    Value = "10000"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.minwl",
                    Value = "2"
                });
                searchParameterData.MoreLikeThisParameters.Add(new QueryParameterV2
                {
                    Name = "mlt.maxwl",
                    Value = "25"
                });
            }
        }

        #endregion
    }
}