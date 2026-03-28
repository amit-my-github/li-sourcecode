using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Search;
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
    /// Custom filter provider test class
    /// </summary>
    [TestClass]
    public class CustomFilterProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterProvider _target;

        /// <summary>
        /// The mock subsite information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock preselection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock preselection profile group repository
        /// </summary>
        private Mock<IPreSelectionProfileGroupRepository> _mockPreSelectionProfileGroupRepository;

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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfileGroupRepository = new Mock<IPreSelectionProfileGroupRepository>();
            _target = new CustomFilterProvider(SubSiteCode.LegalIntelligence, _mockSubSiteInformation.Object, _mockPreSelectionProfilesRepository.Object, _mockPreSelectionProfileGroupRepository.Object)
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
        /// Scenario: Test get filters.
        /// Expectation: It should return custom filters.
        /// </summary>
        [TestMethod]
        public void GetFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForNavigation(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetCustomFilterGroups(It.IsAny<ICollection<int>>())).Returns(new List<PreselectionProfileGroup> {new PreselectionProfileGroup {ID = 1, Name = "Group1", SortingPrio = 1}});

            //Act
            var actual = _target.GetFilters(2,3) as List<CustomFilterSearchNavigation>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual[1].Filters);
            Assert.AreEqual(2, actual[1].Filters.Count);
            Assert.AreEqual("CustomFilter1", actual[0].Name);
            Assert.AreEqual("Group1", actual[1].Name);
            Assert.IsTrue(actual[1].IsGroup.HasValue && actual[1].IsGroup.Value);
            Assert.AreEqual(2, actual[1].Filters[0].Id);
            Assert.AreEqual("CustomFilter2", actual[1].Filters[0].Name);
            
        }

        /// <summary>
        /// Scenario: Test get filters without groups.
        /// Expectation: It should return custom filters without groups.
        /// </summary>
        [TestMethod]
        public void GetFiltersWithoutGroupTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForNavigation(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CustomFiltersWithoutGroupData);

            //Act
            var actual = _target.GetFilters(2,3) as List<CustomFilterSearchNavigation>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CustomFilter1", actual[0].Name);
            Assert.IsTrue(actual.All(x => x.Filters.Count == 0));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the custom filter data.
        /// </summary>
        /// <value>
        /// The custom filter data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public static DataSet CustomFilterData
        {
            get
            {
                var response = new DataSet { Locale = CultureInfo.InvariantCulture };
                var customfilter = new DataTable { Locale = CultureInfo.InvariantCulture };
                customfilter.Columns.Add("ID", typeof(int));
                customfilter.Columns.Add("Name", typeof(string));
                customfilter.Columns.Add("SortingPrio", typeof(int));
                customfilter.Columns.Add("GroupID", typeof(int));
                
                var customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 1;
                customFilterRow["Name"] = "CustomFilter1";
                customFilterRow["SortingPrio"] = 1;
                customFilterRow["GroupID"] = DBNull.Value;
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 2;
                customFilterRow["Name"] = "CustomFilter2";
                customFilterRow["SortingPrio"] = 2;
                customFilterRow["GroupID"] = 1;
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 3;
                customFilterRow["Name"] = "CustomFilter3";
                customFilterRow["SortingPrio"] = 4;
                customFilterRow["GroupID"] = DBNull.Value;
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 4;
                customFilterRow["Name"] = "CustomFilter4";
                customFilterRow["SortingPrio"] = 3;
                customFilterRow["GroupID"] = DBNull.Value;
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 5;
                customFilterRow["Name"] = "CustomFilter5";
                customFilterRow["SortingPrio"] = 5;
                customFilterRow["GroupID"] = 1;
                customfilter.Rows.Add(customFilterRow);

                response.Tables.Add(customfilter);
                return response;
            }
        }

        /// <summary>
        /// Gets the custom filters without group data.
        /// </summary>
        /// <value>
        /// The custom filters without group data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet CustomFiltersWithoutGroupData
        {
            get
            {
                var response = new DataSet { Locale = CultureInfo.InvariantCulture };
                var customfilter = new DataTable { Locale = CultureInfo.InvariantCulture };
                customfilter.Columns.Add("ID", typeof(int));
                customfilter.Columns.Add("Name", typeof(string));
                customfilter.Columns.Add("SortingPrio", typeof(int));
                customfilter.Columns.Add("GroupID", typeof(int));

                var customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 1;
                customFilterRow["Name"] = "CustomFilter1";
                customFilterRow["SortingPrio"] = 1;
                customFilterRow["GroupID"] = DBNull.Value;
                customfilter.Rows.Add(customFilterRow);
                
                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 2;
                customFilterRow["Name"] = "CustomFilter2";
                customFilterRow["SortingPrio"] = 2;
                customFilterRow["GroupID"] = DBNull.Value;
                customfilter.Rows.Add(customFilterRow);

                customFilterRow = customfilter.NewRow();
                customFilterRow["ID"] = 3;
                customFilterRow["Name"] = "CustomFilter3";
                customFilterRow["SortingPrio"] = 3;
                customFilterRow["GroupID"] = DBNull.Value;
                customfilter.Rows.Add(customFilterRow);
                
                response.Tables.Add(customfilter);
                return response;
            }
        }

        #endregion
    }
}