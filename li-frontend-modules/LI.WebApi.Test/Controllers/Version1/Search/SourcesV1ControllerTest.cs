using LI.Core.Common.Constants;
using LI.WebApi.Controllers.Version1.Search;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Models.Version1.Search.Navigation;
using LI.WebApi.Models.Version1.Search.Source;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version1.Search
{
    /// <summary>
    /// Sources controller test class
    /// </summary>
    [TestClass]
    public class SourcesV1ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SourcesV1Controller _target;

        /// <summary>
        /// The mock sources service
        /// </summary>
        private Mock<ISourcesService> _mockSourcesService;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSourcesService = new Mock<ISourcesService>();
            _target = new SourcesV1Controller
                {
                    SourcesService = _mockSourcesService.Object,

                };
            var apiControllerMockup = new ApiControllerMockup<SourcesV1Controller>(_target, "sources", new Uri("https://localhost/LIWebApi/sources"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.TaxIntelligence);
            apiControllerMockup.Set();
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
        /// Scenario: Test "Get" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetTest()
        {
            //Arrange
            var response = SourceListResponseData;
            _mockSourcesService.Setup(x => x.GetSources(null)).Returns(response);

            //Act
            var actual = _target.Get(null);
            var contentResult = actual as OkNegotiatedContentResult<SourceListResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Sources.Count, contentResult.Content.Sources.Count);
            Assert.AreEqual(response.NavigationGroups.Count, contentResult.Content.NavigationGroups.Count);
        }

        /// <summary>
        /// Scenario: Test "Get" method with code
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourceTest()
        {
            //Arrange
            const string code = "Accountantspraktijk";
            var response = SourcePreviewResponseData;
            _mockSourcesService.Setup(x => x.GetSource(It.IsAny<string>())).Returns(SourcePreviewResponseData);

            //Act
            var actual = _target.GetSourceByCode(code);
            var contentResult = actual as OkNegotiatedContentResult<SourcePreviewResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Title, contentResult.Content.Title);
            Assert.AreEqual(response.DisplayCode, contentResult.Content.DisplayCode);
            Assert.AreEqual(response.PublicationEnd, contentResult.Content.PublicationEnd);
            Assert.AreEqual(response.PublicationStart, contentResult.Content.PublicationStart);
            Assert.AreEqual(response.Publisher, contentResult.Content.Publisher);
            Assert.AreEqual(response.IssueNumber, contentResult.Content.IssueNumber);
            Assert.AreEqual(response.PublicationDate, contentResult.Content.PublicationDate);
            Assert.AreEqual(response.LawAreas.Count, contentResult.Content.LawAreas.Count);
            Assert.AreEqual(response.HierarchyBreadcrumb.Count, contentResult.Content.HierarchyBreadcrumb.Count);
        }
        
        /// <summary>
        /// Scenario: Test "Get" method for unknown source
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourceWithUnknownSourceTest()
        {
            //Arrange
            const string code = "xyz";
            _mockSourcesService.Setup(x => x.GetSource(It.IsAny<string>())).Returns((SourcePreviewResponse)null);

            //Act
            var actual = _target.GetSourceByCode(code);
            var contentResult = actual as NotFoundResult;

            //Assert
            Assert.IsNotNull(contentResult);
        }
        
        #endregion
        
        #region Test Data

        /// <summary>
        /// Gets the source preview response data.
        /// </summary>
        /// <value>
        /// The source preview response data.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseData
        {
            get
            {
                var sourcePreviewResponse = new SourcePreviewResponse
                {
                    Title = "Accountantspraktijk",
                    DisplayCode = "Accountantspraktijk",
                    Publisher = "SDU (NDFR)",
                    PublicationStart = "2004",
                    PublicationEnd = "2007",
                    Summary = null,
                    IssueNumber = "2007/08",
                    PublicationDate = "01-12-2007",
                    LawAreas = new List<string> { "Belastingrecht" },
                    HierarchyBreadcrumb = new List<string> { "Tijdschriften", "Accountantspraktijk" }
                };
                return sourcePreviewResponse;
            }
        }

        /// <summary>
        /// Gets the source list response data.
        /// </summary>
        /// <value>
        /// The source list response data.
        /// </value>
        private static SourceListResponse SourceListResponseData
        {
            get
            {
                var sourceListResponse = new SourceListResponse
                {
                    Count = 2,
                    NavigationGroups = SourceNavigationList,
                    Sources = SourceItems
                };
                return sourceListResponse;
            }
        }

        /// <summary>
        /// Gets the source navigation list.
        /// </summary>
        /// <value>
        /// The source navigation list.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.WebApi.Models.Version1.Search.Navigation.NavigationItem.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.WebApi.Models.Version1.Search.Navigation.NavigationGroup.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "BJu")]
        private static List<NavigationGroup> SourceNavigationList
        {
            get
            {
                return new List<NavigationGroup>
                    {
                        new NavigationGroup
                            {
                                Text = "Publisher",
                                Navigations = new List<NavigationItem>
                                    {
                                        new NavigationItem
                                            {
                                                Count = 2,
                                                Text = "BJu",
                                                Filter = "Publisher:BJu"
                                            }
                                    }
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <value>
        /// The source items.
        /// </value>
        private static List<SourceItem> SourceItems
        {
            get
            {
                return new List<SourceItem>
                    {
                        new SourceItem
                            {
                                DisplayCode = "Accountantspraktijk",
                                Title = "Accountantspraktijk",
                                Publisher = "SDU (NDFR)",
                                IssueNumber = "2007/08",
                                PublicationDate = "01-12-2007",
                            },
                        new SourceItem
                            {
                                DisplayCode = "AM",
                                Title = "Actualiteiten Mededingingsrecht",
                                Publisher = "SDU",
                                IssueNumber = "2007/09",
                                PublicationDate = "01-11-2007",
                            }

                    };
            }
        }

        #endregion
    }
}
