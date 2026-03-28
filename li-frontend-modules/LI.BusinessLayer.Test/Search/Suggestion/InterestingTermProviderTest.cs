using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Suggestion;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Suggestion;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Suggestion
{
    /// <summary>
    /// Interesting term provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class InterestingTermProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInterestingTermProvider _target;
        
        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>().SetupAllProperties();
            _target = new InterestingTermProvider(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object, _mockDossierAuthorization.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test get term method when request is null.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetTermsWithNullRequestTest()
        {
            //Act
            var actual = _target.GetTerms(null);

            //Asserts
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get term method when request has invalid document identifier.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetTermWithInvalidDocumentIdTest()
        {
            //Act
            var actual = _target.GetTerms(new InterestingTermRequest { DocumentId = "  ", UserId = 114907 });

            //Asserts
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get term method when request has invalid user identifier.
        /// Expectation: It should return response with empty interesting terms.
        /// </summary>
        [TestMethod]
        public void GetTermWithInvalidUserIdTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns((int?)null);
            
            //Act
            var actual = _target.GetTerms(new InterestingTermRequest { DocumentId = "10000001", UserId = 124215 });

            //Asserts
            Assert.IsNotNull(actual);
            Assert.AreEqual("10000001", actual.DocumentId);
            Assert.AreEqual(0, actual.Terms.Count);
        }


        /// <summary>
        /// Scenario: Test get term method when user request for interesting term from dossier result page without having valid access.
        /// Expectation: It should return interesting terms with all expectation should be match.
        /// </summary>
        [TestMethod]
        public void GetTermRequestWithNotAuthorizeDossierAccessTest()
        {
            //Arrange
            var request = new InterestingTermRequest { DocumentId = "10000001", UserId = 114907, DossierId = 5555 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(false);

            //Act
            var actual = _target.GetTerms(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("10000001", actual.DocumentId);
            Assert.AreEqual(0, actual.Terms.Count);
        }

        /// <summary>
        /// Scenario: Test get term method when user request for interesting term from search page.
        /// Expectation: It should return interesting terms with all expectation should be match.
        /// </summary>
        [TestMethod]
        public void GetTermRequestFromSearchTest()
        {
            GetTermRequestTest(false);
        }

        /// <summary>
        /// Scenario: Test get term method when user request for interesting term from dossier result page with having valid access.
        /// Expectation: It should return interesting terms with all expectation should be match.
        /// </summary>
        [TestMethod]
        public void GetTermRequestFromDossierResultTest()
        {
            GetTermRequestTest(true);
        }

        /// <summary>
        /// Gets the term request test.
        /// </summary>
        /// <param name="isRequestedFromDossierResultPage">if set to <c>true</c> than request for getting interesting term is originated from search page, otherwise <c>false</c>.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void GetTermRequestTest(bool isRequestedFromDossierResultPage)
        {
            //Arrange
            var request = new InterestingTermRequest { DocumentId = "10000001", UserId = 114907, DossierId = null };
            if (isRequestedFromDossierResultPage)
            {
                request.DossierId = 1010;
                _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("(AccessCode:(\"DOSSIER_NOTE_101_PUBLIC\" OR \"DOSSIER_NOTE_101_114907\"))");
                _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(true);
            }
            else
            {
                _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            }
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSearchConfigurationManager.Setup(x => x.GetMoreLikeThisQueryConstructor(It.IsAny<string>(), It.IsAny<string>())).Returns(MoreLikeThisQueryConstructor);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);
            
            var expectedInterestingTerms = new List<string> { "Gràpes", "Pàpàyà", "Blackberry", "Mango", "Banana", "Dàte", "Custard apple", "Apple" }.OrderBy(x => x).ToList();
            const string expectedDocumentId = "10000001";

            //Act
            var actual = _target.GetTerms(request);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDocumentId, actual.DocumentId, "Interesting term response document identifire is not equal as requested.");
            Assert.AreEqual(8, actual.Terms.Count, "Interesting term doesn't have any data.");
            var actualInterestingTerms = actual.Terms.ToList();
            CollectionAssert.AreEqual(expectedInterestingTerms, actualInterestingTerms, "Interesting term items are not equal.");
            CollectionAssert.DoesNotContain(actualInterestingTerms, "recht.nl", "Interesting term has special character.");
            CollectionAssert.DoesNotContain(actualInterestingTerms, "Orange", "Interesting term is overflow.");
        }

        #endregion

        #region Test data
        
        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <value>
        /// The result with interesting term test data.
        /// </value>
        public static SolrResult ResultTestData
        {
            get
            {
                var result = new SolrResult();
                result.InterestingTerms.AddRange(new List<InterestingTerm>
                {
                    new InterestingTerm { Term = "recht.nl" },
                    new InterestingTerm { Term = "Gràpes" },
                    new InterestingTerm { Term = "Apple" },
                    new InterestingTerm { Term = "THES:LITh/11111" },
                    new InterestingTerm { Term = "Dàte" },
                    new InterestingTerm { Term = "2019/32" },
                    new InterestingTerm { Term = "Mango" },
                    new InterestingTerm { Term = "Pàpàyà" },
                    new InterestingTerm { Term = "Jan:2019" },
                    new InterestingTerm { Term = "Banana" },
                    new InterestingTerm { Term = "30-01-2019" },
                    new InterestingTerm { Term = "Custard apple" },
                    new InterestingTerm { Term = "Blackberry" },
                    new InterestingTerm { Term = "Orange" }
                });
                return result;
            }
        }
        
        /// <summary>
        /// Gets the more like this query constructor.
        /// </summary>
        /// <value>
        /// The more like this query constructor.
        /// </value>
        private static QueryConstructor MoreLikeThisQueryConstructor
        {
            get
            {
                var queryConstructor = new QueryConstructor();
                queryConstructor.MoreLikeThisParameters.AddRange(new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("mlt.fl", "Text_Text_2"),
                    new KeyValuePair<string, string>("mlt.interestingTerms", "list"),
                    new KeyValuePair<string, string>("mlt.mintf", "1"),
                    new KeyValuePair<string, string>("mlt.maxqt", "20"),
                    new KeyValuePair<string, string>("mlt.match.include", "false"),
                    new KeyValuePair<string, string>("mlt.mindf", "2"),
                    new KeyValuePair<string, string>("mlt.maxdf", "10000"),
                    new KeyValuePair<string, string>("mlt.minwl", "2"),
                    new KeyValuePair<string, string>("mlt.maxwl", "25")
                });
                return queryConstructor;
            }
        }

        #endregion
    }
}
