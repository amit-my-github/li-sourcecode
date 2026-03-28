using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient;
using LI.SolrClient.Configuration;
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
    /// Law conversion provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LawConversionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILawConversionProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock law conversion service client
        /// </summary>
        private Mock<ILawConversionServiceClient> _mockLawConversionServiceClient;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockLawConversionServiceClient = new Mock<ILawConversionServiceClient>();
            _target = new LawConversionProvider(subSiteCode, _mockSolrSearcher.Object, _mockLawConversionServiceClient.Object)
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
        /// Scenario: Test "GetLawConversionTable" method with null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionTableWithNullTest()
        {
            //Act
            var actual = _target.GetLawConversionTable(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionTable" method with null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionTableTest()
        {
            //Arrange
            var request = new LawConversionRequest
            {
                DocumentId = "12345",
                UserId = 111
            };
            _mockLawConversionServiceClient.Setup(x => x.GetDataBySearchNumber(It.IsAny<string>())).Returns(new LawConversionApiResponse
            {
                NumberOfResults = 2,
                Results = new List<LawConversionApiResponseItem>
                {
                    new LawConversionApiResponseItem
                    {
                        Subject = "Overgangsrecht",
                        Comment = "Komt te vervallen",
                        FromSearchNumber = "BWBR0027431/5/5A",
                        FromLabel = "Art. 5.5a Chw",
                        FromLawName = "Crisis- en herstelwet",
                        FromType = LawConversionType.Law,
                        ToSearchNumber = "BWBR0027435/5",
                        ToLabel = "Art. 5",
                        ToLawName = "Omgevingswet",
                        ToType = LawConversionType.Law,
                        CreationDate = new DateTime(2022,9,15,13,30,30)
                    },
                    new LawConversionApiResponseItem
                    {
                        Subject = "Overgangsrecht",
                        Comment = "Komt te vervallen",
                        FromSearchNumber = "BWBR0027431/5/5A",
                        FromLabel = "Art. 5.5a Chw",
                        FromLawName = "Crisis- en herstelwet",
                        FromType = LawConversionType.Law,
                        ToSearchNumber = "BWBR0027437/10",
                        ToLabel = "Art. 10",
                        ToLawName = "Omgevingswet",
                        ToType = LawConversionType.Decree,
                        CreationDate = new DateTime(2022,9,15,13,30,30)
                    }
                }
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0027431/5/5A"}),
                            new DocumentField(SearchIndex.Id, "53633773")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0027437/10"}),
                            new DocumentField(SearchIndex.Id, "314242424")
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetLawConversionTable(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.LawConversions.Count);
            Assert.AreEqual("Transponeringstabel: Crisis- en herstelwet - Omgevingswet", actual.LawConversionText);
            Assert.AreEqual("Art. 5.5a Chw", actual.LawConversions.ElementAt(0).FromLabel);
            Assert.AreEqual("Art. 5", actual.LawConversions.ElementAt(0).ToLabel);
            Assert.AreEqual("documents/53633773", actual.LawConversions.ElementAt(0).FromUrl);
            Assert.AreEqual(null, actual.LawConversions.ElementAt(0).ToUrl);
            Assert.AreEqual("Art. 5.5a Chw", actual.LawConversions.ElementAt(1).FromLabel);
            Assert.AreEqual(null, actual.LawConversions.ElementAt(1).ToLabel);
            Assert.AreEqual("Art. 10", actual.LawConversions.ElementAt(1).ArticleAMvb);
            Assert.AreEqual("documents/53633773", actual.LawConversions.ElementAt(1).FromUrl);
            Assert.AreEqual("documents/314242424", actual.LawConversions.ElementAt(1).ToUrl);
            Assert.AreEqual("Omgevingswet", actual.ToLawName);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversions" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionsTest()
        {
            //Arrange
            _mockLawConversionServiceClient.Setup(x => x.GetLawConversions(It.IsAny<int>(), It.IsAny<string>())).Returns(LawConversionApiResponse);

            //Act
            var actual = _target.GetLawConversions(0, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.LawConversions.Count);
            Assert.AreEqual("BWBR0027431/5/5A", actual.LawConversions.ElementAt(0).FromSearchNumber);
            Assert.AreEqual("Crisis- en herstelwet", actual.LawConversions.ElementAt(0).FromLawName);
            Assert.AreEqual("Art. 5.5a Chw", actual.LawConversions.ElementAt(0).FromLabel);
            Assert.AreEqual("BWBR0027435/5", actual.LawConversions.ElementAt(0).ToSearchNumber);
            Assert.AreEqual("Omgevingswet", actual.LawConversions.ElementAt(0).ToLawName);
            Assert.AreEqual("Art. 5", actual.LawConversions.ElementAt(0).ToLabel);
            Assert.AreEqual(1, actual.LawConversions.ElementAt(0).Id);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionById" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionByIdTest()
        {
            //Arrange
            _mockLawConversionServiceClient.Setup(x => x.GetLawConversionById(It.IsAny<int>())).Returns(new LawConversionApiResponse
            {
                NumberOfResults = 1,
                Results = new List<LawConversionApiResponseItem>
                {
                    new LawConversionApiResponseItem
                    {
                        Subject = "Overgangsrecht",
                        Comment = "Komt te vervallen",
                        FromSearchNumber = "BWBR0027431/5/5A",
                        FromLabel = "Art. 5.5a Chw",
                        FromLawName = "Crisis- en herstelwet",
                        FromType = LawConversionType.Law,
                        ToSearchNumber = "BWBR0027435/5",
                        ToLabel = "Art. 5",
                        ToLawName = "Omgevingswet",
                        ToType = LawConversionType.Law,
                        Id = 1
                    }
                }
            });

            //Act
            var actual = _target.GetLawConversionById(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("BWBR0027431", actual.FromSearchNumber);
            Assert.AreEqual("Crisis- en herstelwet", actual.FromLawName);
            Assert.AreEqual("Art. 5.5a Chw", actual.FromLabel);
            Assert.AreEqual("BWBR0027435", actual.ToSearchNumber);
            Assert.AreEqual("Omgevingswet", actual.ToLawName);
            Assert.AreEqual("Art. 5", actual.ToLabel);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual(LawConversionType.Law, actual.FromType);
            Assert.AreEqual(LawConversionType.Law, actual.ToType);
            Assert.AreEqual("Overgangsrecht", actual.Subject);
            Assert.AreEqual("Komt te vervallen", actual.Comment);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionById" method.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionByIdWhenNoDataFoundTest()
        {
            //Arrange
            _mockLawConversionServiceClient.Setup(x => x.GetLawConversionById(It.IsAny<int>())).Returns((LawConversionApiResponse)null);

            //Act
            var actual = _target.GetLawConversionById(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionTable" method when no data found.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionTableWhenNoDataFoundTest()
        {
            //Arrange
            var request = new LawConversionRequest
            {
                DocumentId = "12345",
                UserId = 111
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);
            
            //Act
            var actual = _target.GetLawConversionTable(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionTable" method when empty search number.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionTableWithoutSearchNumberTest()
        {
            //Arrange
            var request = new LawConversionRequest
            {
                DocumentId = "12345",
                UserId = 111
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SearchNumbers, new[] {""}),
                            new DocumentField(SearchIndex.Id, "53633773")
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetLawConversionTable(request);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the law conversion API response.
        /// </summary>
        /// <value>
        /// The law conversion API response.
        /// </value>
        private static LawConversionApiResponse LawConversionApiResponse => new LawConversionApiResponse
        {
            NumberOfResults = 2, Results = LawConversionApiResponseItems
        };

        /// <summary>
        /// Gets the law conversion API response items.
        /// </summary>
        /// <value>
        /// The law conversion API response items.
        /// </value>
        private static List<LawConversionApiResponseItem> LawConversionApiResponseItems => new List<LawConversionApiResponseItem>
        {
            new LawConversionApiResponseItem
            {
                Subject = "Overgangsrecht",
                Comment = "Komt te vervallen",
                FromSearchNumber = "BWBR0027431/5/5A",
                FromLabel = "Art. 5.5a Chw",
                FromLawName = "Crisis- en herstelwet",
                FromType = LawConversionType.Law,
                ToSearchNumber = "BWBR0027435/5",
                ToLabel = "Art. 5",
                ToLawName = "Omgevingswet",
                ToType = LawConversionType.Law,
                Id = 1
            },
            new LawConversionApiResponseItem
            {
                Subject = "Overgangsrecht",
                Comment = "Komt te vervallen",
                FromSearchNumber = "BWBR0027431/5/5A",
                FromLabel = "Art. 5.5a Chw",
                FromLawName = "Crisis- en herstelwet",
                FromType = LawConversionType.Law,
                ToSearchNumber = "BWBR0027437/10",
                ToLabel = "Art. 10",
                ToLawName = "Omgevingswet",
                ToType = LawConversionType.Decree,
                Id = 2
            }
        };

        #endregion
    }
}