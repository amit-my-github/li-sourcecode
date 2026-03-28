using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class RecentlyOpenedDocumentsProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IRecentlyOpenedDocumentsProvider _target;

        /// <summary>
        /// The mock suggestion information provider
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new RecentlyOpenedDocumentsProvider("LI", _mockSolrSearcher.Object, _mockSubSiteInformation.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        /// Scenario: This test method is verifying recent opened documents from usage index.
        /// Expectation: Result should not be null and return last visited documents.
        /// </summary>
        [TestMethod]
        public void GetRecentlyOpenedDocumentsTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetUsageResults).Returns(SolrResults);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GetRecentlyOpenedDocuments(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("15294107", actual.Documents.ElementAt(0).DocumentId);
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.Documents.ElementAt(0).Title);
            Assert.AreEqual("15594160", actual.Documents.ElementAt(1).DocumentId);
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.Documents.ElementAt(1).Title);
            Assert.AreEqual("15594162", actual.Documents.ElementAt(2).DocumentId);
            Assert.AreEqual("Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990", actual.Documents.ElementAt(2).Title);
        }

        /// <summary>
        /// Scenario: This test method is null test conditions when user id and site id are equal to zero.
        /// Expectation: Result should returns empty list.
        /// </summary>
        [TestMethod]
        public void NullableTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetUsageResults).Returns(SolrResults);

            //Act
            var actual = _target.GetRecentlyOpenedDocuments(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Documents.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get usage results.
        /// </summary>
        /// <value>
        /// The get usage results.
        /// </value>
        private static SolrResult GetUsageResults
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AppUsageIndex.DocumentId, "15294107"),
                                new DocumentField(AppUsageIndex.Timestamp,  new DateTime(2023, 01, 01)),
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AppUsageIndex.DocumentId, "15594160"),
                                new DocumentField(AppUsageIndex.Timestamp,  new DateTime(2023, 01, 01)),
                            }
                        },
                         new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(AppUsageIndex.DocumentId, "15594162"),
                                new DocumentField(AppUsageIndex.Timestamp, new DateTime(2023, 01, 01)),
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <value>
        /// The solr results.
        /// </value>
        private static SolrResult SolrResults
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "15294107"),
                                new DocumentField(SearchIndex.PrimaryTitle, "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "15594160"),
                                new DocumentField(SearchIndex.PrimaryTitle, "Belastingwetten - pocketeditie 2018 - druk: 1")

                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            { new DocumentField(SearchIndex.Id, "15594162"), new DocumentField(SearchIndex.PrimaryTitle, "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990") }
                        }
                    }
                };
            }
        }

        #endregion

    }
}