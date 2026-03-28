using LI.BusinessLayer.Company;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// Nps campaign provider test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsCampaignProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsCampaignProvider _target;

        /// <summary>
        /// The mock Nps campaign repository
        /// </summary>
        private Mock<INpsFeedbackCampaignRepository> _mockNpsCampaignRepository;

        /// <summary>
        /// The mock company list provider
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The mock feedback campaign provider
        /// </summary>
        private Mock<IFeedbackCampaignProvider> _mockFeedbackCampaignProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNpsCampaignRepository = new Mock<INpsFeedbackCampaignRepository>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockFeedbackCampaignProvider = new Mock<IFeedbackCampaignProvider>();

            _target = new NpsCampaignProvider(SubSiteCode.LegalIntelligence, _mockNpsCampaignRepository.Object, _mockCompanyListProvider.Object, _mockFeedbackCampaignProvider.Object) { UiCultureCode = CultureCode.DutchNetherlands };
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetUserNpsCampaignsNullTest()
        {
            //Act
            var actual = _target.GetUserNpsCampaigns(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetUserNpsCampaigns" method for get the user feedback details from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUserCampaignTest()
        {
            //Arrange
            var request = new NpsDashboardRequest
            {
                StartDate = new DateTime(2019, 10, 01, 10, 39, 14),
                EndDate = new DateTime(2019, 10, 19, 10, 39, 14),
                Limit = 20
            };
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignRepository.Setup(x => x.GetUserNpsFeedbackCampaigns(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<long>())).Returns(GetUserCampaignData);


            //Act
            var actual = _target.GetUserNpsCampaigns(request);

            //Assert
            Assert.IsNotNull(actual);

            Assert.AreEqual(GetUserCampaignData.Count, actual.Count);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).CampaignDate, actual.ElementAt(0).AddedDate);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).Comment, actual.ElementAt(0).Comment);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).AllowContactToUser, actual.ElementAt(0).AllowContactToUser);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).Score, actual.ElementAt(0).Score);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).Url, actual.ElementAt(0).Url);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).CompanyId, actual.ElementAt(0).CompanyId);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).UserId, actual.ElementAt(0).UserId);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).Contact, actual.ElementAt(0).ContactInfo);
            Assert.AreEqual(GetUserCampaignData.ElementAt(0).UsageType, actual.ElementAt(0).UsageType);
        }

        /// <summary>
        /// Scenario: Test "GetUserNpsCampaigns" method for get the user feedback details specific by company id from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUserCampaignWithCompanyIdTest()
        {
            //Arrange
            var request = new NpsDashboardRequest
            {
                StartDate = new DateTime(2019, 10, 01, 10, 39, 14),
                EndDate = new DateTime(2019, 10, 19, 10, 39, 14),
                CompanyId = 2,
                Limit = 20
            };
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignRepository.Setup(x => x.GetUserNpsFeedbackCampaigns(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<long>())).Returns(GetUserNpsCampaignWithCompany);

            //Act
            var actual = _target.GetUserNpsCampaigns(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.Count, actual.Count);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).CampaignDate, actual.ElementAt(0).AddedDate);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Comment, actual.ElementAt(0).Comment);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).AllowContactToUser, actual.ElementAt(0).AllowContactToUser);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Score, actual.ElementAt(0).Score);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Url, actual.ElementAt(0).Url);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).CompanyId, actual.ElementAt(0).CompanyId);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Contact, actual.ElementAt(0).ContactInfo);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).UserId, actual.ElementAt(0).UserId);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).UsageType, actual.ElementAt(0).UsageType);
        }

        /// <summary>
        /// Scenario: Test "GetUserNpsCampaigns" method for get the user feedback details specific by customer segment id from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUserCampaignWithCustomerSegmentIdTest()
        {
            //Arrange
            var request = new NpsDashboardRequest
            {
                StartDate = new DateTime(2019, 10, 01, 10, 39, 14),
                EndDate = new DateTime(2019, 10, 19, 10, 39, 14),
                CustomerSegmentId = 2,
                Limit = 20
            };
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int> { 1 });
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignRepository.Setup(x => x.GetUserNpsFeedbackCampaigns(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<long>())).Returns(GetUserNpsCampaignWithCompany);

            //Act
            var actual = _target.GetUserNpsCampaigns(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.Count, actual.Count);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).CampaignDate, actual.ElementAt(0).AddedDate);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Comment, actual.ElementAt(0).Comment);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).AllowContactToUser, actual.ElementAt(0).AllowContactToUser);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Score, actual.ElementAt(0).Score);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Url, actual.ElementAt(0).Url);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).CompanyId, actual.ElementAt(0).CompanyId);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).Contact, actual.ElementAt(0).ContactInfo);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).UserId, actual.ElementAt(0).UserId);
            Assert.AreEqual(GetUserNpsCampaignWithCompany.ElementAt(0).UsageType, actual.ElementAt(0).UsageType);
        }

        /// <summary>
        /// Scenario: Test "GetUserNpsCampaigns" method when user has selected segment for data but there are not companies in selected customer segment.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetUserNpsCampaignsWithSelectedCustomerSegmentHaveNoDataTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int>());

            //Act
            var actual = _target.GetUserNpsCampaigns(new NpsDashboardRequest { CustomerSegmentId = 12, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14), Limit = 20 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get user campaign data.
        /// </summary>
        /// <value>
        /// The get user campaign data.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDTO> GetUserCampaignData => new List<NpsFeedbackCampaignDTO>
        {
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 18, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 10,
                Url = "https://www.legalintelligence.com/search?q=Invordering%20dwangsom&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 18, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=richtlijn%202019%2F770&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.Intermediate
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 18, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=euthanasie&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.Mature
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 18, 17, 39, 14),
                Comment = "1",
                CompanyId = 1,
                CompanyName = "Test company",
                AllowContactToUser = false,
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 9,
                Url = "https://www.legalintelligence.com/search?q=kinderopvangtoeslag%20terugvordering&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 17, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=fonogrammenproducentendeel&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 17, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "en-US",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=overschrijding%20redelijke%20termijn&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 16, 17, 39, 14),
                Comment = ".",
                CompanyId = 1,
                CompanyName = "Test company",
                AllowContactToUser = false,
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 5,
                Url = "https://www.legalintelligence.com/search?q=Pfas&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 16, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=TAP%202017&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 16, 17, 39, 14),
                Comment = "l",
                CompanyId = 1,
                CompanyName = "Test company",
				AllowContactToUser = false,
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 5,
                Url = "https://www.legalintelligence.com/search?q=Contracting&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 15, 17, 39, 14),
                Comment = "Ideale zoekmachine voor alle juridische vragen.",
                CompanyId = 1,
                CompanyName = "Test company",
                AllowContactToUser = false,
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=verhuiskosten%20letselschade&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 15, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=voorvraag%20voorwaardelijk%20290&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 14, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 10,
                Url = "https://www.legalintelligence.com/search?q=maurik%2C%20aa%202018&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 14, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 0,
                Url = "https://www.legalintelligence.com/search?q=HR%2026%20februari%202016%2C%20ECLI%3ANL%3AHR%3A2016%3A340%2C%20NJ%202017%2F214%2C%20m.nt.%20HBK&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 14, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=asser%207-I&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 13, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=wet%20oneerlijke%20handelspraktijken%20landbouw%20en%20voedselvoorzieningen&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 12, 17, 39, 14),
                Comment = "overzichtelijk",
                CompanyId = 1,
                CompanyName = "Test company",
                AllowContactToUser = false,
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 10,
                Url = "https://www.legalintelligence.com/search?q=woonbond&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 11, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-nl",
                Score = 10,
                Url = "https://www.legalintelligence.com/search?q=ORAC&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 09, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-nl",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=DSM%20richtlijn&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 09, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "be",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "en-US",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=Merkenrecht&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            }
            ,
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 09, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=datumstempel%20vergeten%20beschikking%20%20&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            }
        };

        /// <summary>
        /// Gets the get user NPS campaign with company.
        /// </summary>
        /// <value>
        /// The get user NPS campaign with company.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDTO> GetUserNpsCampaignWithCompany => new List<NpsFeedbackCampaignDTO>
        {
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 16, 17, 39, 14),
                Comment = "l",
                CompanyId = 1,
                AllowContactToUser = false,
                Contact= "test@test.com",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 5,
                Url = "https://www.legalintelligence.com/search?q=Contracting&sort=RELEVANCE_DESC",
                CompanyName = "Test company",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 14, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 10,
                Url = "https://www.legalintelligence.com/search?q=maurik%2C%20aa%202018&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 14, 17, 39, 14),
                CompanyId = 1,
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language  = "nl-NL",
                Score = 0,
                Url ="https://www.legalintelligence.com/search?q=HR%2026%20februari%202016%2C%20ECLI%3ANL%3AHR%3A2016%3A340%2C%20NJ%202017%2F214%2C%20m.nt.%20HBK&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 14, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=asser%207-I&sort=RELEVANCE_DESC",
                UserId = 1,
                UserName = "test User",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 13, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 7,
                Url = "https://www.legalintelligence.com/search?q=wet%20oneerlijke%20handelspraktijken%20landbouw%20en%20voedselvoorzieningen&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 11, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-nl",
                Score = 10,
                Url = "https://www.legalintelligence.com/search?q=ORAC&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 8, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 6,
                Url = "https://www.legalintelligence.com/search?q=Stichting%20bevordering%20kwaliteit%20leefomgeving%20Schiphol&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            },
            new NpsFeedbackCampaignDTO
            {
                CampaignDate = new DateTime(2019, 10, 3, 17, 39, 14),
                CompanyId = 1,
                CompanyName = "Test company",
                Country = "nl",
                DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
                Language = "nl-NL",
                Score = 8,
                Url = "https://www.legalintelligence.com/search?q=de%20ondernemingsraad&sort=RELEVANCE_DESC",
                UsageType = NpsUsageType.First
            }
        };

        #endregion
    }
}
