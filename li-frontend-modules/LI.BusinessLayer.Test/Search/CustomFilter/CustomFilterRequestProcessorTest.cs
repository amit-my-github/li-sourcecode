using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.CustomFilter
{
    /// <summary>
    /// Customfilter request processor test class
    /// </summary>
    [TestClass]
    public class CustomFilterRequestProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterRequestProcessor _target;

        /// <summary>
        /// The mock subsite information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock preselection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock advance filter parser
        /// </summary>
        private Mock<IAdvanceFilterParser> _mockAdvanceFilterParser;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAdvanceFilterParser = new Mock<IAdvanceFilterParser>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new CustomFilterRequestProcessor(SubSiteCode.LegalIntelligence, _mockAdvanceFilterParser.Object, _mockPreSelectionProfilesRepository.Object, _mockCompanyRepository.Object, _mockSubSiteInformation.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test process for customfilter request.
        /// Expectation: It should return custom filters.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true });
            var queryConstructor1 = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_1}\")"
            };
            queryConstructor1.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_1", "recht auto"));
            queryConstructor1.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_1", "AND"));
            queryConstructor1.QueryParameters.Add(new KeyValuePair<string, string>("notQuery_1", "(*:* NOT (india))"));

            var queryConstructor2 = new QueryConstructor
            {
                Query = "(_query_:\"{!lucene v=$userQuery_2 df=$plainTextField q.op=$queryOperator_2}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_2}\")"
            };
            queryConstructor2.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_2", "vogel"));
            queryConstructor2.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_2", "OR"));
            queryConstructor2.QueryParameters.Add(new KeyValuePair<string, string>("notQuery_2", "(*:* NOT (kip))"));

            var queryConstructor3 = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_3 v=$userQuery_3}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_3}\")"
            };
            queryConstructor3.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_3", "recht"));
            queryConstructor3.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_3", "AND"));
            queryConstructor3.QueryParameters.Add(new KeyValuePair<string, string>("notQuery_3", "(*:* NOT (auto))"));
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor1).Returns(queryConstructor2).Returns(queryConstructor3);
            _mockAdvanceFilterParser.Setup(x => x.GetQuery(It.IsAny<ICollection<AdvanceFilter>>())).Returns(new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery("Source", "NJ"), new SolrFieldQuery("Jurisdiction_HF", "1|010_Nederland|010_Rechtspraak")}, QueryOperator.And));
            var customFilterIds = new List<int> { 1, 2, 3, 4 };
            var expectedQuery = "(((Source:(\"NJ\") AND Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\")) AND ((_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_1}\") OR (_query_:\"{!lucene v=$userQuery_2 df=$plainTextField q.op=$queryOperator_2}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_2}\"))) OR (Source:(\"NJ\") AND Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\")) OR (Source:(\"NJ\") AND Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\")) OR (Source:(\"NJ\") AND Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\")) OR (_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_3 v=$userQuery_3}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_3}\") OR (Source:(\"NJ\") AND Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\")))";

            //Act
            _target.Process(customFilterIds);

            //Assert
            Assert.IsNotNull(_target.FilterQuery);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(6, _target.AppliedCustomFilters.Count);
            Assert.AreEqual(9, _target.QueryParameters.Count);
            Assert.AreEqual(expectedQuery, QuerySerializer.Serialize(_target.FilterQuery));
            Assert.IsNotNull(_target.QueryFields);
            Assert.AreEqual(6, _target.QueryFields.Count);
            Assert.IsTrue(_target.QueryFields.Any(item => item.Contains("LawArea:")));
        }

        /// <summary>
        /// Scenario: Test process for unauthorized customfilterId.
        /// Expectation: It should return no applied filters and no applied custom filters.
        /// </summary>
        [TestMethod]
        public void ProcessForUnauthorizedCustomFilterIdTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true });
            var customFilterIds = new List<int> { 1 };

            //Act
            _target.Process(customFilterIds);

            //Assert
            Assert.IsNull(_target.FilterQuery);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAdvanceFilterQuery" method.
        /// Expectation: Result should be not null.
        /// </summary>
        [TestMethod]
        public void GetAdvanceFilterQueryTest()
        {
            //Arrange
            var advanceFilters = new List<AdvanceFilter>
            {
                new AdvanceFilter()
            };
            advanceFilters[0].Filters.AddRange(new List<string> { "Source:ARO" });
            _mockAdvanceFilterParser.Setup(x => x.GetQuery(It.IsAny<ICollection<AdvanceFilter>>())).Returns(new SolrFieldQuery("Source", "ARO"));

            //Act
            var actual = _target.GetAdvanceFilterQuery(advanceFilters);

            //Arrange
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetAdvanceFilterQuery" method with null.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAdvanceFilterQueryWithNullTest()
        {
            //Act
            var actual = _target.GetAdvanceFilterQuery(null);

            //Arrange
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "Process" method with past preselection profile data.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessWithPastPreSelectionProfileDataTest()
        {
            //Arrange
            const string pastProfileData = "<PastProfiles><PreselectionProfileData><MetaFilterData><![CDATA[[{\"Filters\":[\"Source:Rechtspraak.nl\"]}]]]></MetaFilterData><TextFilterData><![CDATA[{\"1\":{\"SearchText\":\"wet\",\"NotText\":\"\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false}}]]></TextFilterData></PreselectionProfileData></PastProfiles>";
            const bool isExternalCustomFilterUsed = true;
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true });
            _target.KeyPrefix = "ALERT";
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_ALERT1 v=$userQuery_ALERT1}\")"
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_ALERT1", "wet"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_ALERT1", "AND"));
            MockSearchConfigurationManager.Setup(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);
            _mockAdvanceFilterParser.Setup(x => x.GetQuery(It.IsAny<ICollection<AdvanceFilter>>())).Returns(new SolrFieldQuery("Source", "Rechtspraak.nl"));
            const string expectedQuery = "((Source:(\"Rechtspraak.nl\") AND (_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_ALERT1 v=$userQuery_ALERT1}\")) OR AccessCode:(\"Internal_0_NW\"))";

            //Act
            _target.Process(pastProfileData, isExternalCustomFilterUsed);

            //Assert
            Assert.IsNotNull(_target.FilterQuery);
            Assert.AreEqual(2, _target.QueryParameters.Count);
            Assert.AreEqual(expectedQuery, QuerySerializer.Serialize(_target.FilterQuery));
        }

        /// <summary>
        /// Scenario: Test "Process" method with past preselection profile data (only meta filter data).
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessWithPastPreSelectionProfileDataOnlyMetaFilterDataTest()
        {
            //Arrange
            const string pastProfileData = "<PastProfiles><PreselectionProfileData><MetaFilterData><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Beschikking\"]}]]]></MetaFilterData></PreselectionProfileData></PastProfiles>";
            const bool isExternalCustomFilterUsed = false;
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true });
            _mockAdvanceFilterParser.Setup(x => x.GetQuery(It.IsAny<ICollection<AdvanceFilter>>())).Returns(new SolrFieldQuery("Jurisdiction_HF", "2|010_Nederland|010_Rechtspraak|250_Beschikking"));
            _target.KeyPrefix = "ALERT";
            const string expectedQuery = "Jurisdiction_HF:(\"2|010_Nederland|010_Rechtspraak|250_Beschikking\")";

            //Act
            _target.Process(pastProfileData, isExternalCustomFilterUsed);

            //Assert
            Assert.IsNotNull(_target.FilterQuery);
            Assert.AreEqual(0, _target.QueryParameters.Count);
            Assert.AreEqual(expectedQuery, QuerySerializer.Serialize(_target.FilterQuery));
        }

        /// <summary>
        /// Scenario: Test "Process" method with past preselection profile data (only TextFilterData).
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessWithPastPreSelectionProfileDataOnlyTextFilterDataTest()
        {
            //Arrange
            const string pastProfileData = "<PastProfiles><PreselectionProfileData><TextFilterData><![CDATA[{\"1\":{\"SearchText\":\"Rechtspraak\",\"NotText\":null,\"ThesaurusOption\":null,\"IsExtendedSearch\":false}}]]></TextFilterData></PreselectionProfileData></PastProfiles>";
            const bool isExternalCustomFilterUsed = false;
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true });
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\")"
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_1", "Rechtspraak"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_1", "AND"));
            MockSearchConfigurationManager.Setup(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);
            _target.KeyPrefix = "ALERT";
            const string expectedQuery = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\")";

            //Act
            _target.Process(pastProfileData, isExternalCustomFilterUsed);

            //Assert
            Assert.IsNotNull(_target.FilterQuery);
            Assert.AreEqual(2, _target.QueryParameters.Count);
            Assert.AreEqual(expectedQuery, QuerySerializer.Serialize(_target.FilterQuery));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <value>
        /// The custom filters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "The system.data namespace (ADONET) does not contain unmanaged resources.")]
        public static DataSet CustomFilters
        {
            get
            {
                var response = new DataSet { Locale = CultureInfo.InvariantCulture };
                var customfilter = new DataTable { Locale = CultureInfo.InvariantCulture };
                customfilter.Columns.Add("ID", typeof(int));
                customfilter.Columns.Add("Name", typeof(string));
                customfilter.Columns.Add("ProfileData", typeof(string));
                customfilter.Columns.Add("TextFilterData", typeof(string));
                
                var customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 1;
                customFilterRow["Name"] = "CustomFilter1";
                customFilterRow["ProfileData"] = "[{\"Filters\":[\"Source:NJ\",\"Jurisdiction_HF:1|010_Nederland|010_Rechtspraak\"]}]";
                customFilterRow["TextFilterData"] = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}";
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 2;
                customFilterRow["Name"] = "CustomFilter2";
                customFilterRow["ProfileData"] = "[{\"Filters\":[\"LawArea:Algemeen\"]}]";
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 3;
                customFilterRow["Name"] = "CustomFilter3";
                customFilterRow["ProfileData"] = "[{\"Filters\":[\"Source:MvV\"]}]";
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 4;
                customFilterRow["Name"] = "CustomFilter4";
                customFilterRow["ProfileData"] = "[{\"Filters\":[\"Source:ArA\"]}]";
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 5;
                customFilterRow["Name"] = "CustomFilter5";
                customFilterRow["TextFilterData"] = @"{""1"":{""SearchText"":""recht"",""NotText"":""auto"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false}}";
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 6;
                customFilterRow["Name"] = "CustomFilter6";
                customFilterRow["ProfileData"] = "[{\"Filters\":[\"Source:Accountantspraktijk\"]}]";
                customfilter.Rows.Add(customFilterRow);

                response.Tables.Add(customfilter);
                return response;
            }
        }

        #endregion
    }
}