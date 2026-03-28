using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Dossier search executor test class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DossierSearchExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchExecutor _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock document searcher
        /// </summary>
        private Mock<IDocumentSearcher> _mockDocumentSearcher;

        /// <summary>
        /// The mock dossier information provider
        /// </summary>
        private Mock<IDossierInformationProvider> _mockDossierInformationProvider;

        /// <summary>
        /// The mock dossier document parser
        /// </summary>
        private Mock<IDossierDocumentParser> _mockDossierDocumentParser;

        /// <summary>
        /// The mock document criteria provider
        /// </summary>
        private Mock<IDocumentCriteriaProvider> _mockDocumentCriteriaProvider;

        /// <summary>
        /// The mock dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

        /// <summary>
        /// The mock dossier search logger
        /// </summary>
        private Mock<IDossierSearchLogger> _mockDossierSearchLogger;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        /// <summary>
        /// The mock dossier widget manager
        /// </summary>
        private Mock<IDossierWidgetManager> _mockDossierWidgetManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock dossier search unit of work
        /// </summary>
        private Mock<IDossierSearchUnitOfWork> _mockDossierSearchUnitOfWork;

        /// <summary>
        /// The mock ecli primary document finder
        /// </summary>
        private Mock<IEcliPrimaryDocumentFinder> _mockEcliPrimaryDocumentFinder;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = "LI";
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDocumentSearcher = new Mock<IDocumentSearcher>();
            _mockDossierInformationProvider = new Mock<IDossierInformationProvider>();
            _mockDossierDocumentParser = new Mock<IDossierDocumentParser>();
            _mockDocumentCriteriaProvider = new Mock<IDocumentCriteriaProvider>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _mockDossierSearchLogger = new Mock<IDossierSearchLogger>();
            _mockTextSearcher = new Mock<ITextSearcher>();
            _mockDossierWidgetManager = new Mock<IDossierWidgetManager>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockDossierSearchUnitOfWork = new Mock<IDossierSearchUnitOfWork>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _target = new DossierSearchExecutor(subSiteCode, _mockDossierAuthorization.Object, _mockDocumentSearcher.Object, _mockDossierInformationProvider.Object, _mockDossierDocumentParser.Object, _mockDocumentCriteriaProvider.Object, _mockDossierTagNavigationProvider.Object, _mockDossierSearchLogger.Object, _mockTextSearcher.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, new NavigationParser(subSiteCode, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, new PowerFilterGenerator(subSiteCode)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockDossierWidgetManager.Object, new StructureDossier(subSiteCode, new DossierRepository(), new DossierDocRepository(), new DossierAuthorization(subSiteCode, new DossierRepository()))
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockDossierSearchUnitOfWork.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockTextSearcher.SetupGet(x => x.AppliedCustomFilters).Returns(new List<CustomFilterDetail>());
            _mockTextSearcher.SetupGet(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockTextSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.ExtraParams).Returns(new List<KeyValuePair<string, string>>());
            _mockTextSearcher.SetupGet(x => x.FacetQueries).Returns(new List<SolrFacetQuery>());
            _mockTextSearcher.SetupGet(x => x.DossierDocuments).Returns(new List<DossierDocument>());
            _mockTextSearcher.SetupGet(x => x.DocumentHavingAttachedNotes).Returns(new List<DossierDocument>());
            _mockDossierSearchLogger.SetupGet(x => x.NavigationFilters).Returns(new List<string>());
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
        /// Scenario: To execute the dossier search with null request.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void ExecuteNullTest()
        {
            //Act
            var actual = _target.Execute(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: To execute the dossier search with dossier which have no authorization.
        /// Expectation: Result should not be null and returns NoAccess.
        ///</summary>
        [TestMethod]
        public void ExecuteWithNoAuthorizationTest()
        {
            //Arrange
            var searchRequest = new SearchRequest { DossierId = 4796, UserId = 47965 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Status);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: To execute the dossier search test.
        /// Expectation: Result should not be null.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 7184,
                DossierId = 7895,
                SubDossierId = 7894,
                SearchType = Core.Common.Constants.SearchType.Dossier,
                SearchOption = new SearchOption { PreventNavigation = false, IsExportDossierCall = false },
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search, InitiatedFrom = RequestInitiator.PersonalHomepage }
            };
            _mockDossierSearchUnitOfWork.Setup(x => x.AppUserRepository.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 7184,
                FunctionArea = "Development",
                Department = "Software"
            });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.UpdateDossierLastSearchDate(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MaximumSortingPriority = 20, MinimumSortingPriority = 17 });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDossierSearchLogger.Setup(x => x.LogUsage()).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossiers).Returns(SubDossiers);
            _mockDocumentSearcher.Setup(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Verifiable();
            _mockDossierSearchUnitOfWork.Setup(x => x.UserPreferencesRepository.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.GetTotalPendingNotes(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long?>())).Returns(1);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(TagNavigation);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Documents.Count);
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(2, actual.AutoFilters.Count);
            Assert.IsNotNull(actual.DossierData);
            Assert.IsNotNull(actual.SubDossierData);
            Assert.AreEqual(3, actual.SubDossiers.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when auto filter has zero result.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWhenAutoFilterHasZeroResultTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 7184,
                DossierId = 7895,
                SubDossierId = 7894,
                SearchType = Core.Common.Constants.SearchType.Dossier,
                SearchOption = new SearchOption { PreventNavigation = false, IsExportDossierCall = false },
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search, InitiatedFrom = RequestInitiator.PersonalHomepage },
                StartOffset = 0
            };
            _mockDossierSearchUnitOfWork.Setup(x => x.AppUserRepository.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 7184,
                FunctionArea = "Development",
                Department = "Software"
            });
            var newsLetterData = DossierData;
            newsLetterData.DossierType = DossierType.Dossier;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.UpdateDossierLastSearchDate(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MaximumSortingPriority = 20, MinimumSortingPriority = 17 });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(ZeroResultWithAutoFilterTestData()).Returns(ResultTestData());
            _mockDossierSearchLogger.Setup(x => x.LogUsage()).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(newsLetterData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossiers).Returns(SubDossiers);
            _mockDocumentSearcher.Setup(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Verifiable();
            _mockDossierSearchUnitOfWork.Setup(x => x.UserPreferencesRepository.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(TagNavigation);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Documents.Count);
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(2, actual.AutoFilters.Count);
            Assert.IsNotNull(actual.DossierData);
            Assert.IsNotNull(actual.SubDossierData);
            Assert.AreEqual(3, actual.SubDossiers.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when dossier have no documents.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteAndNoDossierDocumentFound()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 7184,
                DossierId = 7895,
                SubDossierId = 7894,
                SearchType = Core.Common.Constants.SearchType.Dossier,
                SearchOption = new SearchOption { PreventNavigation = false, IsExportDossierCall = false },
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search, InitiatedFrom = RequestInitiator.PersonalHomepage },
                StartOffset = 0
            };
            _mockDossierSearchUnitOfWork.Setup(x => x.AppUserRepository.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 7184,
                FunctionArea = "Development",
                Department = "Software"
            });
            var newsLetterData = DossierData;
            newsLetterData.DossierType = DossierType.Dossier;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.UpdateDossierLastSearchDate(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MaximumSortingPriority = 20, MinimumSortingPriority = 17 });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(new List<DossierDocument>());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(new SolrResult());
            _mockDossierSearchLogger.Setup(x => x.LogUsage()).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(newsLetterData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossiers).Returns(SubDossiers);
            _mockDossierSearchUnitOfWork.Setup(x => x.UserPreferencesRepository.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(TagNavigation);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.AutoFilters.Count);
            Assert.IsNotNull(actual.DossierData);
            Assert.IsNotNull(actual.SubDossierData);
            Assert.AreEqual(3, actual.SubDossiers.Count);
        }

        /// <summary>
        /// Scenario: To execute the dossier search test with null search option.
        /// Expectation: Result should not be null.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithNullSearchOptionTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 7184,
                Sort = TextSearchSortOrder.RelevanceDesc,
                DossierId = 7895,
                SubDossierId = 7894,
                StartOffset = 10,
                SearchType = Core.Common.Constants.SearchType.Dossier,
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search, InitiatedFrom = RequestInitiator.PersonalHomepage }
            };
            _mockDossierSearchUnitOfWork.Setup(x => x.AppUserRepository.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 7184,
                FunctionArea = "Development",
                Department = "Software"
            });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.UpdateDossierLastSearchDate(It.IsAny<HomepageDossier>())).Verifiable();
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Verifiable();
            _mockDossierSearchUnitOfWork.Setup(x => x.UserPreferencesRepository.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.GetTotalPendingNotes(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long?>())).Returns(1);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(2, actual.AutoFilters.Count);
            Assert.IsNull(actual.DossierData);
            Assert.IsNull(actual.SubDossierData);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierDocument> DossierDocuments => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
            new DossierDocument {DocumentId = "17897224", SortingPriority = 20}
        };

        /// <summary>
        /// Gets the documents having attach notes.
        /// </summary>
        /// <value>
        /// The documents having attach notes.
        /// </value>
        private static ICollection<DossierDocument> DocumentsHavingAttachNotes => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
        };

        /// <summary>
        /// Gets or sets the document solr result.
        /// </summary>
        /// <value>
        /// The document solr result.
        /// </value>
        private static SolrResult DocumentSolrResult
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 3,
                    Header = new ResponseHeader
                    {
                        QueryTime = 100
                    },
                    Documents = GetDocuments(),
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Uitspraak", Count = 6},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Verstek", Count = 4}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_AM Magazine (PDF)", Count = 5},
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_Aansprakelijkheid", Count = 5}
                                }
                            }
                        }
                    }
                    },
                    ExtendedResult = new ExtendedResult()
                };
                result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "NJ", Filter = "Source:NJ" }, new SolrClient.Results.AutoFilter { Id = "Source/50", Value = "AB", Filter = "Source:AB" } });
                return result;
            }
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>Returns documents</returns>
        private static List<SolrDocument> GetDocuments()
        {
            return new List<SolrDocument>
                {
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "14340721"),
                                    new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                                    new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                                    new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                                    new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                                    new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                                    new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                                    new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?))
                                }
                        },
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "13651982"),
                                    new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                    new DocumentField(SearchIndex.Publisher, "SDU"),
                                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                                }
                        },
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "13745137"),
                                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|020_Wet- en regelgeving"}),
                                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                                    new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                                    new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                                    new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                                    new DocumentField(SearchIndex.TitleText, "Grondwet"),
                                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                                }
                        }
                };
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierMetadata DossierData => new DossierMetadata
        {
            Id = 7895,
            Access = "FULL",
            DossierType = DossierType.Dossier,
            Name = "Dossier 1",
            IsPublicDossier = false,
            SharingInfo = "Niet gedeeld"
        };

        /// <summary>
        /// Gets or sets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        public static SubDossierMetadata SubDossierData => new SubDossierMetadata
        {
            Id = 14789,
            SubDossierDocumentId = 7894,
            SubDossierTitle = "Sub Dossier"
        };

        /// <summary>
        /// Gets the sub dossiers.
        /// </summary>
        /// <value>
        /// The sub dossiers.
        /// </value>
        private static ICollection<SubDossierMetadata> SubDossiers => new List<SubDossierMetadata>
        {
            new SubDossierMetadata { Id = 1478,SubDossierDocumentId = 7895,SubDossierLevel = 1,SubDossierTitle = "Sub Dossier 1"},
            new SubDossierMetadata { Id = 1479,SubDossierDocumentId = 7896,SubDossierLevel = 1,SubDossierTitle = "Sub Dossier 2"},
            new SubDossierMetadata { Id = 1480,SubDossierDocumentId = 7897,SubDossierLevel = 1,SubDossierTitle = "Sub Dossier 3"}
        };

        /// <summary>
        /// Gets or sets the dossier headers.
        /// </summary>
        /// <value>
        /// The dossier headers.
        /// </value>
        private static DataSet DossierHeaders
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var dataTable = new DataTable())
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Columns.Add("ID", typeof(long));
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("Level", typeof(int));
                    dataTable.Columns.Add("SortingPrio", typeof(int));
                    dataTable.Columns.Add("DID", typeof(long));
                    dataTable.Columns.Add("dossierHeaderId", typeof(long));
                    dataTable.Columns.Add("LinkedAlertCount", typeof(int));
                    dataTable.Columns.Add("NewResults", typeof(int));

                    var row = dataTable.NewRow();
                    row["ID"] = 2641;
                    row["Name"] = "Sub dossier 1";
                    row["Level"] = 1;
                    row["SortingPrio"] = 1;
                    row["DID"] = 162985;
                    row["dossierHeaderId"] = 2641;
                    row["LinkedAlertCount"] = 0;
                    row["NewResults"] = 0;
                    dataTable.Rows.Add(row);

                    row = dataTable.NewRow();
                    row["ID"] = 2640;
                    row["Name"] = "Sub dossier 1";
                    row["Level"] = 1;
                    row["SortingPrio"] = 4;
                    row["DID"] = 162984;
                    row["dossierHeaderId"] = 2640;
                    row["LinkedAlertCount"] = 0;
                    row["NewResults"] = 0;
                    dataTable.Rows.Add(row);

                    dataSet.Tables.Add(dataTable);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets or sets the tag navigation.
        /// </summary>
        /// <value>
        /// The tag navigation.
        /// </value>
        public static NavigationGroup TagNavigation => new NavigationGroup
        {
            DisplayText = CustomNavigations.DossierTags,
            Field = CustomNavigations.DossierTags,
            SortingPriority = -1,
            NavigationItems = new List<NavigationItem>
                    {
                        new NavigationItem
                        {
                            DisplayText = "Tag1", Count = 2, SortingPriority = 1, Value = "789"
                        },
                        new NavigationItem
                        {
                            DisplayText = "Tag2", Count = 1, SortingPriority = 2, Value = "790"
                        }
                    }
        };

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 10,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocuments(),
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Uitspraak", Count = 6},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Verstek", Count = 4}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_AM Magazine (PDF)", Count = 5},
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_Aansprakelijkheid", Count = 5}
                                }
                            }
                        }
                    }
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "NJ", Filter = "Source:NJ" }, new SolrClient.Results.AutoFilter { Id = "Source/50", Value = "AB", Filter = "Source:AB" } });
            return result;
        }

        /// <summary>
        /// Test data for zero result with automatic filter.
        /// </summary>
        /// <returns>Returns Solr result</returns>
        private static SolrResult ZeroResultWithAutoFilterTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 0,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "DD", Filter = "Source:DD" } });
            return result;
        }

        #endregion
    }
}
