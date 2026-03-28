using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Dossier tag navigation provider test class.
    /// </summary>
    [TestClass]
    public class DossierTagNavigationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierTagNavigationProvider _target;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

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
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _target = new DossierTagNavigationProvider(subSiteCode, _mockDossierDocTagRepository.Object)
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

        #region Test Methods

        /// <summary>
        /// Scenario: To get the tag navigation according to the documents passed but passes null as argument or zero as dossier id.
        /// Expectation: Result should not be null and returns zero as navigation count.
        ///</summary>
        [TestMethod]
        public void GetTagNavigationsNullTest()
        {
            //Act
            var actual = _target.GetTagNavigations(null, new List<long>());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: To get the tag navigation according to the documents passed.
        /// Expectation: Result should not be null and returns tags for navigations
        ///</summary>
        [TestMethod]
        public void GetTagNavigationsTest()
        {
            //Arrange
            var dossierTagNavigationRequest = new DossierTagNavigationRequest { DossierId = 4284, SearchText = "recht" };
            dossierTagNavigationRequest.Documents.AddRange(new List<string> { "78957", "478494", "78419" });
            dossierTagNavigationRequest.Filters.AddRange(new List<string> { string.Concat("/*Test Tag1, Test Tag 2*/", CustomNavigations.DossierTags, ":", "7894$$7879") });
            dossierTagNavigationRequest.PendingNotes.AddRange(new List<string> { "7897897", "789694" });
            var clickedTagIds = new List<long> { 741, 785 };
            _mockDossierDocTagRepository.Setup(x => x.GetDocumentTags(It.IsAny<long>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>(), It.IsAny<bool>())).Returns(DocumentTags);

            //Act
            var actual = _target.GetTagNavigations(dossierTagNavigationRequest, clickedTagIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: To get the tag navigation according to the documents passed and have negative document tags.
        /// Expectation: Result should not be null and returns tags for navigations
        ///</summary>
        [TestMethod]
        public void GetTagNavigationsWithNegativeFilteredTagsTest()
        {
            //Arrange
            var dossierTagNavigationRequest = new DossierTagNavigationRequest { DossierId = 4284, SearchText = "recht" };
            dossierTagNavigationRequest.Documents.AddRange(new List<string> { "78957", "478494", "78419" });
            dossierTagNavigationRequest.Filters.AddRange(new List<string> { string.Concat("/*-Test Tag1, -Test Tag 2*/", CustomNavigations.DossierTags, ":", "-7894$$-7879") });
            dossierTagNavigationRequest.PendingNotes.AddRange(new List<string> { "7897897", "789694" });
            var clickedTagIds = new List<long> { 741, 785 };
            _mockDossierDocTagRepository.Setup(x => x.GetDocumentTags(It.IsAny<long>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>(), It.IsAny<bool>())).Returns(DocumentTags);

            //Act
            var actual = _target.GetTagNavigations(dossierTagNavigationRequest, clickedTagIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.NavigationItems);
            Assert.AreEqual(2, actual.NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: When no dossier document tag filter is applied.
        /// Expectation: Result should not be null and return 0 count as included and excluded tags.
        ///</summary>
        [TestMethod]
        public void ParseTagsSelectionNullTest()
        {
            //Act
            var actual = _target.ParseTagsSelectionFilter(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ExcludedTags.Count);
            Assert.AreEqual(0, actual.IncludedTags.Count);
        }

        /// <summary>
        /// Scenario: When multiple dossier document tag filters are applied.
        /// Expectation: Result should not be null and return list of included tags.
        ///</summary>
        [TestMethod]
        public void ParseMultipleTagsSelectionTest()
        {
            //Arrange
            var filterTags = new List<string>
            {
                string.Concat("/*Test Tag1, Test Tag2*/", CustomNavigations.DossierTags,":","789$$741")
            };

            //Act
            var actual = _target.ParseTagsSelectionFilter(filterTags);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ExcludedTags.Count);
            var includedTags = actual.IncludedTags.ToList();
            Assert.IsNotNull(includedTags);
            Assert.AreEqual(1, includedTags.Count);
            var includedTagIds = includedTags[0].ToList();
            Assert.IsNotNull(includedTagIds);
            Assert.AreEqual(2, includedTagIds.Count);
            Assert.AreEqual(789, includedTagIds[0]);
            Assert.AreEqual(741, includedTagIds[1]);
        }

        /// <summary>
        /// Scenario: When dossier document tag filters are applied.
        /// Expectation: Result should not be null and return list of included tags.
        ///</summary>
        [TestMethod]
        public void ParseTagsSelectionFilterTest()
        {
            //Arrange
            var filterTags = new List<string>
            {
                string.Concat("/*Test Tag1*/", CustomNavigations.DossierTags, ":", "789"),
                string.Concat("/*Test Tag2*/", CustomNavigations.DossierTags, ":", "741")
            };

            //Act
            var actual = _target.ParseTagsSelectionFilter(filterTags);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ExcludedTags.Count);
            var includedTags = actual.IncludedTags.ToList();
            Assert.IsNotNull(includedTags);
            Assert.AreEqual(2, includedTags.Count);
            var includedTagIds1 = includedTags[0].ToList();
            Assert.IsNotNull(includedTagIds1);
            Assert.AreEqual(1, includedTagIds1.Count);
            Assert.AreEqual(789, includedTagIds1[0]);
            var includedTagIds2 = includedTags[1].ToList();
            Assert.IsNotNull(includedTagIds2);
            Assert.AreEqual(1, includedTagIds2.Count);
            Assert.AreEqual(741, includedTagIds2[0]);
        }

        /// <summary>
        /// Scenario: When negative dossier document tag filter is applied.
        /// Expectation: Result should not be null and return excluded tag.
        ///</summary>
        [TestMethod]
        public void ParseNegativeTagsSelectionTest()
        {
            //Arrange
            var filterTags = new List<string>
            {
                string.Concat("/*-Test Tag*/", "-", CustomNavigations.DossierTags, ":", "789")
            };

            //Act
            var actual = _target.ParseTagsSelectionFilter(filterTags);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ExcludedTags.Count);
            Assert.AreEqual(789, actual.ExcludedTags.ElementAt(0));
            Assert.AreEqual(0, actual.IncludedTags.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document tags.
        /// </summary>
        /// <value>
        /// The document tags.
        /// </value>
        private static DataSet DocumentTags
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("TagName", typeof(string));
                dataTable.Columns.Add("TagCounts", typeof(int));

                var row = dataTable.NewRow();
                row["ID"] = 1234;
                row["TagName"] = "Tag3";
                row["TagCounts"] = 2;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 1236;
                row["TagName"] = "Tag5";
                row["TagCounts"] = 1;
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        #endregion
    }
}
