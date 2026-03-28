using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.CustomFilter
{
    /// <summary>
    /// Advance filter parser test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AdvanceFilterParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAdvanceFilterParser _target;
        
        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _target = new AdvanceFilterParser(subSiteCode, new NavigationSelectionParser(subSiteCode, _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            })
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
        /// Scenario: Test method for "GetQuery".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetQueryTest()
        {
            //Arrange
            var advanceFilters = new List<AdvanceFilter>
            {
                new AdvanceFilter(),
                new AdvanceFilter(),
                new AdvanceFilter(),
                new AdvanceFilter()
            };
            advanceFilters[0].Filters.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", "IssuingInstitution_HF:0|003_Rechtbanken", "Source_HF:0|200_Tijdschriften$$0|500_Naslagwerken" });
            advanceFilters[1].Filters.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|010_Nederland|020_Wet- en regelgeving" });
            advanceFilters[2].Filters.AddRange(new List<string> { "Source:EU Curia" });
            advanceFilters[3].Filters.AddRange(new List<string> { "Source:ARO" });
            
            //Act
            var actual = _target.GetQuery(advanceFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("((Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\") AND IssuingInstitution_HF:(\"0|003_Rechtbanken\") AND Source_HF:(\"0|200_Tijdschriften\" OR \"0|500_Naslagwerken\")) OR Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\" OR \"1|010_Nederland|020_Wet\\- en regelgeving\") OR Source:(\"EU Curia\") OR Source:(\"ARO\"))", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetQuery" with null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetQueryWithNullTest()
        {
            //Act
            var actual = _target.GetQuery(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}