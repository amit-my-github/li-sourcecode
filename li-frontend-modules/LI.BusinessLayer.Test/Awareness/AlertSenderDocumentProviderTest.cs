using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert sender document provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertSenderDocumentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSenderDocumentProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock solr document parser
        /// </summary>
        private Mock<ISolrDocumentParser> _mockSolrDocumentParser;

        /// <summary>
        /// The mock dossier note display property provider
        /// </summary>
        private Mock<IDossierNoteDisplayPropertyProvider> _mockDossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The alert sender unit of work
        /// </summary>
        private IAlertSenderUnitOfWork _alertSenderUnitOfWork;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock dossier header repository
        /// </summary>
        private Mock<IDossierHeaderRepository> _mockDossierHeaderRepository;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrDocumentParser = new Mock<ISolrDocumentParser>();
            _mockDossierNoteDisplayPropertyProvider = new Mock<IDossierNoteDisplayPropertyProvider>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierHeaderRepository = new Mock<IDossierHeaderRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _alertSenderUnitOfWork = new AlertSenderUnitOfWork(_mockDossierDocRepository.Object, _mockDossierNoteRepository.Object, _mockAppUserRepository.Object, _mockDossierHeaderRepository.Object, _mockAwarenessSentRepository.Object, _mockUserPreferencesRepository.Object, _mockCompanyRepository.Object);
            _target = new AlertSenderDocumentProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockSolrDocumentParser.Object, _mockDossierNoteDisplayPropertyProvider.Object, _alertSenderUnitOfWork)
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
        /// Scenario: Test method for verifying unsent documents count from solr. 
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetUnsentDocumentCountTest()
        {
            //Arrange
            const int userId = 1001;
            const int awarenessId = 101;
            ICollection<ISolrQuery> actualFilterQueries = null;
            DateTime? finalCutoffTime = new DateTime(2016, 05, 21);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualFilterQueries = queryBuilder.FilterQueries; }).Returns(UnsentDocuments);
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });

            //Act
            var actual = _target.GetUnsentDocumentCount(userId, awarenessId, finalCutoffTime);

            //Assert
            Assert.AreEqual(4, actual);
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(3, actualFilterQueries.Count);
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualFilterQueries.ElementAt(1);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(1, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
        }

        /// <summary>
        /// Scenario: Test method for verifying documents count from solr. 
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDocumentsCountForCombinedTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var awarenessSentRequest = new AwarenessSentRequest { AlertId = 101, UserId = 1001, Source = "ABkort" };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(DocumentsCountForCombined);
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });

            //Act
            var actual = _target.GetDocumentsCountForCombined(awarenessSentRequest);

            //Assert
            Assert.AreEqual(4, actual);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
            var actualSolrJoinQuery = actualQueryBuilder.FilterQueries;
            Assert.IsNotNull(actualSolrJoinQuery);
            Assert.AreEqual(1, actualSolrJoinQuery.Count);
            var solrJoinQuery = (SolrJoinQuery)actualSolrJoinQuery.FirstOrDefault();
            Assert.IsNotNull(solrJoinQuery);
            var actualSolrMultipleCriteriaQuery = (SolrMultipleCriteriaQuery)solrJoinQuery.Query;
            Assert.IsNotNull(actualSolrMultipleCriteriaQuery);
            Assert.AreEqual(5, actualSolrMultipleCriteriaQuery.Queries.Count());
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualSolrMultipleCriteriaQuery.Queries.ElementAt(3);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(1, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
        }

        /// <summary>
        /// Scenario: Test method to get documents for dossier search type
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForAwarenessItemForDossierSearchTypeTest()
        {
            //Arrange
            var awarenessBoxRequest = new AwarenessBoxRequest
            {
                SearchType = SearchType.Dossier,
                IsCollection = false,
                UserId = 1,
                DossierId = 1,
                AlertId = 1,
                MaxResultThreshold = 3
            };
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentIds).Returns(DocumentsForAwarenessItem);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Returns(DossierDocDetail);
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNotes(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ICollection<string>>())).Returns(DetachedNotes);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(Documents);
            _mockSolrDocumentParser.SetupGet(x => x.ExpandedResults).Returns(new List<ExpandedResult>());
            _mockSolrDocumentParser.SetupGet(x => x.TopResults).Returns(new List<BusinessLayer.Search.Data.TopResult>());
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>())).Returns(AttachNotes);
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });

            //Act
            var actual = _target.GetDocumentsForAwarenessItem(awarenessBoxRequest);

            //Assert
            Assert.AreEqual(3, actual.TotalResult);
            Assert.AreEqual(3, actual.ResultDocuments.Count);
            var resultDocuments = (List<Model.BusinessModel.SearchV2.Document>)actual.ResultDocuments;
            Assert.AreEqual(ResultDocumentType.DossierNote, resultDocuments.ElementAt(0).DocumentType);
            Assert.AreEqual("Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ", resultDocuments.ElementAt(0).DisplaySubtitle);
            Assert.IsNotNull(resultDocuments.ElementAt(0).DossierSearchInformation);
            Assert.AreEqual(1, resultDocuments.ElementAt(0).DossierSearchInformation.AttachedNotes.Count);
            Assert.AreEqual("20408768", resultDocuments.ElementAt(0).DossierSearchInformation.AttachedNotes.ElementAt(0).DocumentId);
            Assert.AreEqual(5326, resultDocuments.ElementAt(0).DossierSearchInformation.AttachedNotes.ElementAt(0).Id);
            Assert.AreEqual(false, resultDocuments.ElementAt(0).DossierSearchInformation.AttachedNotes.ElementAt(0).IsPendingNote);
            Assert.AreEqual(ResultDocumentType.SubDossier, resultDocuments.ElementAt(2).ResultDocumentType);
            Assert.AreEqual("Sub Dossier Pdf test", resultDocuments.ElementAt(2).DisplayTitle);
            Assert.IsNotNull(resultDocuments.ElementAt(2).DossierSearchInformation);
            Assert.AreEqual(163661, resultDocuments.ElementAt(2).DossierSearchInformation.DossierDocumentId);
            Assert.AreEqual(3, resultDocuments.ElementAt(2).DossierSearchInformation.DossierSortingPriority);
            Assert.AreEqual(2672, resultDocuments.ElementAt(2).DossierSearchInformation.SubDossierId);
        }

        /// <summary>
        /// Scenario: Test method to get documents for basic search type when no solr document found
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForAwarenessItemForBasicSearchTypeTest()
        {
            //Arrange
            var awarenessBoxRequest = new AwarenessBoxRequest
            {
                SearchType = SearchType.Basic,
                IsCollection = false,
                UserId = 1,
                AlertId = 1,
                MaxResultThreshold = 3,
                Source = new List<string> { "NJ" },
                SortBy = TextSearchSortOrder.PublicationDateDesc
            };
            QueryBuilder actualQueryBuilder = null;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(DocumentsForAwarenessItem);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(BasicSearchDocuments);
            _mockSolrDocumentParser.SetupGet(x => x.ExpandedResults).Returns(new List<ExpandedResult>());
            _mockSolrDocumentParser.SetupGet(x => x.TopResults).Returns(new List<BusinessLayer.Search.Data.TopResult>());
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>())).Returns(AttachNotes);

            //Act
            var actual = _target.GetDocumentsForAwarenessItem(awarenessBoxRequest);

            //Assert
            Assert.AreEqual(2, actual.TotalResult);
            Assert.AreEqual(2, actual.ResultDocuments.Count);
            var resultDocuments = (List<Model.BusinessModel.SearchV2.Document>)actual.ResultDocuments;
            Assert.AreEqual("Natura 2000-gebied", resultDocuments.ElementAt(0).DisplaySubtitle);
            Assert.AreEqual("Natura 2000-gebied", resultDocuments.ElementAt(0).DisplayTitle);
            Assert.AreEqual("Rechtspraak", resultDocuments.ElementAt(0).DocumentType);
            Assert.AreEqual(ResultDocumentType.Default, resultDocuments.ElementAt(0).ResultDocumentType);
            Assert.AreEqual("documents/1?srcfrm=basic+search", resultDocuments.ElementAt(0).Url);
            Assert.AreEqual("Saldogevende veehouderijen", resultDocuments.ElementAt(1).DisplaySubtitle);
            Assert.AreEqual("JNA 2019/74 - Met noot - Meijden van der, D. - Rechtbank Oost-Brabant - 5-7-2019", resultDocuments.ElementAt(1).DisplayTitle);
            Assert.AreEqual("Rechtspraak", resultDocuments.ElementAt(1).DocumentType);
            Assert.AreEqual(ResultDocumentType.Default, resultDocuments.ElementAt(1).ResultDocumentType);
            Assert.AreEqual("documents/2?srcfrm=basic+search", resultDocuments.ElementAt(1).Url);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocumentDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetDetachedNotes(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get documents for Library search type when no solr document found
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForAwarenessItemForLibrarySearchTypeTest()
        {
            //Arrange
            var awarenessBoxRequest = new AwarenessBoxRequest
            {
                SearchType = SearchType.Library,
                IsCollection = false,
                UserId = 1,
                AlertId = 1,
                MaxResultThreshold = 3,
                Source = new List<string> { "NJ" },
                SortBy = TextSearchSortOrder.PublicationDateDesc
            };
            QueryBuilder actualQueryBuilder = null;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(DocumentsForAwarenessItem);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibrarySearchDocuments);
            _mockSolrDocumentParser.SetupGet(x => x.ExpandedResults).Returns(new List<ExpandedResult>());
            _mockSolrDocumentParser.SetupGet(x => x.TopResults).Returns(new List<BusinessLayer.Search.Data.TopResult>());
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>())).Returns(AttachNotes);

            //Act
            var actual = _target.GetDocumentsForAwarenessItem(awarenessBoxRequest);

            //Assert
            Assert.AreEqual(2, actual.TotalResult);
            Assert.AreEqual(2, actual.ResultDocuments.Count);
            var resultDocuments = (List<Model.BusinessModel.SearchV2.Document>)actual.ResultDocuments;
            Assert.AreEqual("Natura 2000-gebied", resultDocuments.ElementAt(0).DisplaySubtitle);
            Assert.AreEqual("Natura 2000-gebied", resultDocuments.ElementAt(0).DisplayTitle);
            Assert.AreEqual("Rechtspraak", resultDocuments.ElementAt(0).DocumentType);
            Assert.AreEqual(ResultDocumentType.Default, resultDocuments.ElementAt(0).ResultDocumentType);
            Assert.AreEqual("documents/1?srcfrm=Library", resultDocuments.ElementAt(0).Url);
            Assert.AreEqual("Saldogevende veehouderijen", resultDocuments.ElementAt(1).DisplaySubtitle);
            Assert.AreEqual("JNA 2019/74 - Met noot - Meijden van der, D. - Rechtbank Oost-Brabant - 5-7-2019", resultDocuments.ElementAt(1).DisplayTitle);
            Assert.AreEqual("Rechtspraak", resultDocuments.ElementAt(1).DocumentType);
            Assert.AreEqual(ResultDocumentType.Default, resultDocuments.ElementAt(1).ResultDocumentType);
            Assert.AreEqual("documents/2?srcfrm=Library", resultDocuments.ElementAt(1).Url);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocumentDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetDetachedNotes(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get documents for basic search type when no solr document found
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForAwarenessItemForBasicSearchTypeWithRevisedMechanismTest()
        {
            //Arrange
            var awarenessBoxRequest = new AwarenessBoxRequest
            {
                SearchType = SearchType.Basic,
                IsCollection = false,
                UserId = 1,
                AlertId = 1,
                MaxResultThreshold = 3,
                Source = new List<string> { "NJ" },
                SortBy = TextSearchSortOrder.PublicationDateDesc
            };
            QueryBuilder actualQueryBuilder = null;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(DocumentsForAwarenessItem);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(BasicSearchDocuments);
            _mockSolrDocumentParser.SetupGet(x => x.ExpandedResults).Returns(new List<ExpandedResult>());
            _mockSolrDocumentParser.SetupGet(x => x.TopResults).Returns(new List<BusinessLayer.Search.Data.TopResult>());
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>())).Returns(AttachNotes);

            //Act
            var actual = _target.GetDocumentsForAwarenessItem(awarenessBoxRequest);

            //Assert
            Assert.AreEqual(2, actual.TotalResult);
            Assert.AreEqual(2, actual.ResultDocuments.Count);
            var resultDocuments = (List<Model.BusinessModel.SearchV2.Document>)actual.ResultDocuments;
            Assert.AreEqual("Natura 2000-gebied", resultDocuments.ElementAt(0).DisplaySubtitle);
            Assert.AreEqual("Natura 2000-gebied", resultDocuments.ElementAt(0).DisplayTitle);
            Assert.AreEqual("Rechtspraak", resultDocuments.ElementAt(0).DocumentType);
            Assert.AreEqual(ResultDocumentType.Default, resultDocuments.ElementAt(0).ResultDocumentType);
            Assert.AreEqual("documents/1?srcfrm=basic+search", resultDocuments.ElementAt(0).Url);
            Assert.AreEqual("Saldogevende veehouderijen", resultDocuments.ElementAt(1).DisplaySubtitle);
            Assert.AreEqual("JNA 2019/74 - Met noot - Meijden van der, D. - Rechtbank Oost-Brabant - 5-7-2019", resultDocuments.ElementAt(1).DisplayTitle);
            Assert.AreEqual("Rechtspraak", resultDocuments.ElementAt(1).DocumentType);
            Assert.AreEqual(ResultDocumentType.Default, resultDocuments.ElementAt(1).ResultDocumentType);
            Assert.AreEqual("documents/2?srcfrm=basic+search", resultDocuments.ElementAt(1).Url);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
            var actualFilterQueries = actualQueryBuilder.FilterQueries;
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(1, actualFilterQueries.Count);
            var solrJoinQuery = (SolrJoinQuery)actualFilterQueries.FirstOrDefault();
            Assert.IsNotNull(solrJoinQuery);
            var solrMultipleCriteriaQuery = (SolrMultipleCriteriaQuery)solrJoinQuery.Query;
            Assert.IsNotNull(solrMultipleCriteriaQuery);
            Assert.AreEqual(6, solrMultipleCriteriaQuery.Queries.Count());
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)solrMultipleCriteriaQuery.Queries.ElementAt(4);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(1, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocumentDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetDetachedNotes(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get documents for basic search type when no solr document found
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForAwarenessItemForDossierSearchTypeWithNullSolrResultTest()
        {
            //Arrange
            var awarenessBoxRequest = new AwarenessBoxRequest
            {
                SearchType = SearchType.Dossier,
                IsCollection = false,
                UserId = 0,
                DossierId = 1,
                AlertId = 1,
                MaxResultThreshold = 3
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetDocumentsForAwarenessItem(awarenessBoxRequest);

            //Assert
            Assert.AreEqual(0, actual.TotalResult);
            Assert.AreEqual(0, actual.ResultDocuments.Count);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocumentDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetDetachedNotes(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockSolrDocumentParser.Verify(x => x.Parse(It.IsAny<ICollection<SolrDocument>>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get documents for dossier search type
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForAwarenessItemForBasicSearchTypeWithNullSolrResultTest()
        {
            //Arrange
            var awarenessBoxRequest = new AwarenessBoxRequest
            {
                SearchType = SearchType.Basic,
                IsCollection = false,
                UserId = 1,
                AlertId = 1,
                MaxResultThreshold = 3,
                Source = new List<string> { "NJ" },
                SortBy = TextSearchSortOrder.PublicationDateDesc
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetDocumentsForAwarenessItem(awarenessBoxRequest);

            //Assert
            Assert.AreEqual(0, actual.TotalResult);
            Assert.AreEqual(0, actual.ResultDocuments.Count);
            _mockSolrDocumentParser.Verify(x => x.Parse(It.IsAny<ICollection<SolrDocument>>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocumentDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetDetachedNotes(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get the dossier note uuids.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Uuids")]
        [TestMethod]
        public void GetDossierNoteUuidsTest()
        {
            //Arrange
            var noteIds = new List<long> { 1, 2 };
            _mockDossierNoteRepository.Setup(x => x.GetUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actual = _target.GetDossierNoteUuids(noteIds);

            //Assert
            Assert.AreEqual(1, actual.ElementAt(0).Key);
            Assert.AreEqual("b421793e-5e5a-4d66-9afc-84d727b883dc", actual.ElementAt(0).Value);
            Assert.AreEqual(2, actual.ElementAt(1).Key);
            Assert.AreEqual("63fbdf15-8d59-441a-b17b-a8d4976d72d7", actual.ElementAt(1).Value);
        }

        /// <summary>
        /// Scenario: Test method to get the dossier note uuids.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Uuids")]
        [TestMethod]
        public void GetDossierNoteUuidsWithNullNoteIdsTest()
        {
            //Arrange
            _mockDossierNoteRepository.Setup(x => x.GetUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actual = _target.GetDossierNoteUuids(It.IsAny<List<long>>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockDossierNoteRepository.Verify(x => x.GetUuids(It.IsAny<List<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get sub dossier name.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSubDossierNameTest()
        {
            //Arrange

            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierName(It.IsAny<long>())).Returns("Sub dossier");

            //Act
            var actual = _target.GetSubDossierName(It.IsAny<long>());

            //Assert
            Assert.AreEqual("Sub dossier", actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the unsent documents.
        /// </summary>
        /// <value>
        /// The unsent documents.
        /// </value>
        private static SolrResult UnsentDocuments => new SolrResult
        {
            NumberFound = 4,
        };

        /// <summary>
        /// Gets the documents count for combined.
        /// </summary>
        /// <value>
        /// The documents count for combined.
        /// </value>
        private static SolrResult DocumentsCountForCombined => new SolrResult
        {
            NumberFound = 4,
        };

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        private static SolrResult DocumentIds => new SolrResult
        {
            NumberFound = 3,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"1"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"2"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId,new[] {"3"})
                    }
                }
            }
        };

        /// <summary>
        /// Gets or sets the dossier document detail.
        /// </summary>
        /// <value>
        /// The dossier document detail.
        /// </value>
        private static ICollection<Data.Entity.DTO.DossierDocDTO> DossierDocDetail
        {
            get
            {
                var dossierDocDetail = new List<Data.Entity.DTO.DossierDocDTO>
                {
                    new Data.Entity.DTO.DossierDocDTO {DocumentID = "1", DossNoteDocumentId = null, SortingPrio = 1},
                    new Data.Entity.DTO.DossierDocDTO {DocumentID = null, DossNoteDocumentId = "2", SortingPrio = 2}
                };
                return dossierDocDetail;
            }
        }

        /// <summary>
        /// Gets the documents for awareness item.
        /// </summary>
        /// <value>
        /// The documents for awareness item.
        /// </value>
        private static SolrResult DocumentsForAwarenessItem => new SolrResult
        {
            NumberFound = 2,
            Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(AwarenessBoxIndex.Id, Guid.NewGuid().ToString()),
                            new DocumentField(AwarenessBoxIndex.DocumentId, new[] { 1 }),
                            new DocumentField(AwarenessBoxIndex.AwarenessId, "1"),
                            new DocumentField(AwarenessBoxIndex.UserId, "1"),
                            new DocumentField(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                        }

                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(AwarenessBoxIndex.Id, Guid.NewGuid().ToString()),
                            new DocumentField(AwarenessBoxIndex.DocumentId, new[] { 2 }),
                            new DocumentField(AwarenessBoxIndex.AwarenessId, "1"),
                            new DocumentField(AwarenessBoxIndex.UserId, "1"),
                            new DocumentField(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                        }
                    }
                },
            ExtendedResult = new ExtendedResult()
        };

        /// <summary>
        /// Gets the attach notes.
        /// </summary>
        /// <value>
        /// The attach notes.
        /// </value>
        private static DataSet DetachedNotes
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("UUID", typeof(string));
                dataTable.Columns.Add("DossierNoteID", typeof(long));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("DossierNoteDocID", typeof(string));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("Text", typeof(string));
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("SortPrio", typeof(int));
                dataTable.Columns.Add("PublicationDate", typeof(DateTime));
                dataTable.Columns.Add("Authors", typeof(string));
                dataTable.Columns.Add("Url", typeof(string));

                var row = dataTable.NewRow();
                row["ID"] = 1;
                row["UUID"] = "8d4b16dd-1179-4e9c-b623-d5adafe0b00c";
                row["DossierNoteID"] = "5179";
                row["Status"] = DossierNoteStatus.Processed;
                row["DocumentID"] = "2";
                row["DossierNoteDocID"] = "19887112";
                row["Title"] = "Test";
                row["Text"] = "";
                row["DateUpdated"] = DateTime.Now;
                row["SortPrio"] = 0;
                row["PublicationDate"] = DateTime.Now;
                row["Authors"] = "Kluwer";
                row["Url"] = "https://www.abc.com";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> Documents
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        DisplayTitle = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2442 - Rechtbank Amsterdam - 15-04-2015 ",
                        DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ",
                        Url = "documents/1?srcfrm=Dossiers",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = ResultDocumentType.DossierNote,
                        NumericDateAdded = 20180821,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DocumentVisibility = ResultDocumentType.Default,
                            DossierDocumentId = 163662,
                            DossierSortingPriority = 1,
                            DocumentAddedDate = DateTime.Now,
                            DossierNoteUrl = "http://www.dossierNote.comx"
                        }
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2",
                        DisplayTitle = "Notities: Test pdf",
                        DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ",
                        ResultDocumentType = ResultDocumentType.DossierNote,
                        DocumentType = ResultDocumentType.DossierNote,
                        Jurisdiction = "Intern",
                        Summary = "Test",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163660,
                            DossierSortingPriority = 2,
                            SubDossierId = 1662,
                            SubDossierLevelId = 1,
                            DocumentAddedDate = DateTime.Now,
                            DocumentVisibility = ResultDocumentType.Default,
                            NoteId = 5325,
                            NoteUuid = "8ee2de-78rebd-7848eed",
                            DossierNoteUrl = "http://www.dossierNote.comx"
                        }
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "-1",
                        ResultDocumentType = ResultDocumentType.SubDossier,
                        DisplayTitle = "Sub Dossier Pdf test",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163661,
                            DossierSortingPriority = 3,
                            SubDossierId = 2672,
                            SubDossierLevelId = 1
                        }
                    }
                };
                documents.ElementAt(0).DossierSearchInformation.AttachedNotes.Add(new Model.BusinessModel.Search.DossierNote
                {
                    Id = 5326,
                    DocumentId = "20408768",
                    DossierNoteUrl = "https://www.abc.com",
                    Subtitle = "Test pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                               "Test pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                               "Test pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum",
                    Title = "Test attached note",
                    IsPendingNote = false
                });
                documents.ElementAt(1).DossierSearchInformation.AttachedNotes.Add(new Model.BusinessModel.Search.DossierNote
                {
                    Id = 5328,
                    DocumentId = "20408770",
                    DossierNoteUrl = "https://www.abcdef.com",
                    Subtitle = "Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum",
                    Title = "Test attached note 1",
                    IsPendingNote = false
                });
                return documents;
            }
        }

        /// <summary>
        /// Gets the attach notes.
        /// </summary>
        /// <value>
        /// The attach notes.
        /// </value>
        private static DataSet AttachNotes
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("UUID", typeof(string));
                dataTable.Columns.Add("DossierNoteID", typeof(long));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("DossierNoteDocID", typeof(string));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("Text", typeof(string));
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("SortPrio", typeof(int));
                dataTable.Columns.Add("PublicationDate", typeof(DateTime));
                dataTable.Columns.Add("Authors", typeof(string));
                dataTable.Columns.Add("Url", typeof(string));

                var row = dataTable.NewRow();
                row["UUID"] = "8d4b16dd-1179-4e9c-b623-d5adafe0b00c";
                row["DossierNoteID"] = "5179";
                row["Status"] = DossierNoteStatus.Processed;
                row["DocumentID"] = "123456";
                row["DossierNoteDocID"] = "19887112";
                row["Title"] = "Test";
                row["Text"] = "";
                row["DateUpdated"] = DateTime.Now;
                row["SortPrio"] = 0;
                row["PublicationDate"] = DateTime.Now;
                row["Authors"] = "Kluwer";
                row["Url"] = "https://www.abc.com";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the basic search documents.
        /// </summary>
        /// <value>
        /// The basic search documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> BasicSearchDocuments
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        DisplayTitle = "Natura 2000-gebied",
                        DisplaySubtitle = "Natura 2000-gebied",
                        Url = "documents/1?srcfrm=basic+search",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180821
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2",
                        DisplayTitle = "JNA 2019/74 - Met noot - Meijden van der, D. - Rechtbank Oost-Brabant - 5-7-2019",
                        DisplaySubtitle = "Saldogevende veehouderijen",
                        Url = "documents/2?srcfrm=basic+search",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180821
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the library search documents.
        /// </summary>
        /// <value>
        /// The library search documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> LibrarySearchDocuments
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        DisplayTitle = "Natura 2000-gebied",
                        DisplaySubtitle = "Natura 2000-gebied",
                        Url = "documents/1?srcfrm=Library",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180821
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2",
                        DisplayTitle = "JNA 2019/74 - Met noot - Meijden van der, D. - Rechtbank Oost-Brabant - 5-7-2019",
                        DisplaySubtitle = "Saldogevende veehouderijen",
                        Url = "documents/2?srcfrm=Library",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180821
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the note uuids.
        /// </summary>
        /// <value>
        /// The note uuids.
        /// </value>
        private static Dictionary<long, string> NoteUuids
        {
            get
            {
                var response = new Dictionary<long, string>
                {
                    {1,"b421793e-5e5a-4d66-9afc-84d727b883dc"},
                    {2,"63fbdf15-8d59-441a-b17b-a8d4976d72d7"}
                };
                return response;
            }
        }

        #endregion
    }
}