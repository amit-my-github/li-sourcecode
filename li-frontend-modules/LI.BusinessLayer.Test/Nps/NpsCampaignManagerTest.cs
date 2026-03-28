using LI.BusinessLayer.Integrations.Jira;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Nps;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// Nps campaign manager test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsCampaignManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsCampaignManager _target;

        /// <summary>
        /// The mock Nps campaign repository
        /// </summary>
        private Mock<INpsFeedbackCampaignRepository> _mockNpsCampaignRepository;

        /// <summary>
        /// The mock jira manager
        /// </summary>
        private Mock<IJiraManager> _mockJiraManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock NPS feedback campaign drivers repository
        /// </summary>
        private Mock<INpsFeedbackCampaignDriversRepository> _mockNpsFeedbackCampaignDriversRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock Nps feedback campaign log repository
        /// </summary>
        private Mock<INpsFeedbackCampaignLogRepository> _mockNpsFeedbackCampaignLogRepository;

        /// <summary>
        /// The NPS feedback campaign unit of work
        /// </summary>
        private INpsFeedbackCampaignUnitOfWork _npsFeedbackCampaignUnitOfWork;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock NPS feedback campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsFeedbackCampaignStatisticRepository;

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
            _mockNpsFeedbackCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _mockNpsCampaignRepository = new Mock<INpsFeedbackCampaignRepository>();
            _mockNpsCampaignRepository.SetupAllProperties();
            _mockJiraManager = new Mock<IJiraManager>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockMailManager = new Mock<IMailManager>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockNpsFeedbackCampaignLogRepository = new Mock<INpsFeedbackCampaignLogRepository>();
            _mockNpsFeedbackCampaignLogRepository.SetupAllProperties();
            _mockNpsFeedbackCampaignDriversRepository = new Mock<INpsFeedbackCampaignDriversRepository>();
            _mockNpsFeedbackCampaignDriversRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _npsFeedbackCampaignUnitOfWork = new NpsFeedbackCampaignUnitOfWork(_mockAppUserRepository.Object, _mockNpsCampaignRepository.Object, _mockNpsFeedbackCampaignLogRepository.Object, _mockAppUserRoleRepository.Object, _mockAlertRepository.Object, _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockNpsFeedbackCampaignDriversRepository.Object, _mockUserPreferencesRepository.Object, _mockNpsFeedbackCampaignStatisticRepository.Object);
            _target = new NpsCampaignManager(SubSiteCode.LegalIntelligence, _mockJiraManager.Object, _mockMailManager.Object, _npsFeedbackCampaignUnitOfWork) { UiCultureCode = CultureCode.DutchNetherlands };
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
        /// Scenario: Test "DeleteFromCampaignDate" method to delete nps campaign records from campaign date.
        /// Expectation: The delete nps campaign records.
        /// </summary>
        [TestMethod]
        public void DeleteFromCampaignDateTest()
        {
            //Arrange
            var campaignDate = new DateTime(2019, 9, 6);
            _mockNpsCampaignRepository.Setup(x => x.DeleteFromCampaignDate(It.IsAny<DateTime>(), It.IsAny<int?>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.DeleteFromCampaignDate(campaignDate, 1);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.DeleteFromCampaignDate(It.IsAny<DateTime>(), It.IsAny<int?>(), It.IsAny<string>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for save Nps feedback campaign.
        /// Expectation: AddNpsCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignTest()
        {
            //Arrange
            var usageType = string.Empty;
            var request = new CampaignData
            {
                FeedbackCampaignId = 1,
                CompanyId = 748,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019, 09, 18),
                UserId = 1,
                Remarks = "Good",
                Telephone = "123456789",
                EmailAddress = "test@comx.com"
            };
            request.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverMetadata);
            _mockNpsCampaignRepository.Setup(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>())).Callback((NpsFeedbackCampaign npsFeedbackCampaign) => { npsFeedbackCampaign.UsageType = usageType; }).Returns(290);
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(new DateTime(2019, 09, 18));
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>())).Verifiable();

            //Act
            _target.AddNpsCampaign(request);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()), Times.AtLeastOnce);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>()), Times.AtLeastOnce);

        }

        /// <summary>
        /// Scenario: Test "AddNpsCampaign" method for null Request.
        /// Expectation: AddNpsCampaign method never call.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignNullRequestTest()
        {
            //Act
            _target.AddNpsCampaign(null);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()), Times.Never);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test create jira issue method.
        /// Expectation: Creates jira issue
        /// </summary>
        [TestMethod]
        public void CreateJiraIssueTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(UserDetails);
            _mockJiraManager.Setup(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>())).Returns(true).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.CreateJiraIssue(NpsCampaigns);

            //Assert
            _mockJiraManager.Verify(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>()), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(3));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test create jira issue method with survey drivers.
        /// Expectation: Creates jira issue
        /// </summary>
        [TestMethod]
        public void CreateJiraIssueWithSurveyDriversTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(UserDetails);
            _mockJiraManager.Setup(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>())).Returns(true).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.CreateJiraIssue(NpsCampaignsDetails);

            //Assert
            _mockJiraManager.Verify(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>()), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test create jira issue method.
        /// Expectation: Does not creates jira issue
        /// </summary>
        [TestMethod]
        public void CreateJiraIssueNullTestTest()
        {
            //Arrange
            _mockJiraManager.Setup(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.CreateJiraIssue(null);

            //Assert
            _mockJiraManager.Verify(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for save Nps feedback campaign for intermediate usage type.
        /// Expectation: AddNpsCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignForIntermediateUsageTypeTest()
        {
            //Arrange
            var usageType = string.Empty;
            var request = new CampaignData
            {
                FeedbackCampaignId = 1,
                CompanyId = 748,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019, 09, 18),
                UserId = 1
            };
            request.SurveyDrivers.AddRange(NpsIntermediateUsageTypeDrivers);
            _mockNpsCampaignRepository.Setup(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>())).Callback((NpsFeedbackCampaign npsFeedbackCampaign) => { npsFeedbackCampaign.UsageType = usageType; }).Returns(290);
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(new DateTime(2019, 06, 18));
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>())).Verifiable();

            //Act
            _target.AddNpsCampaign(request);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()), Times.AtLeastOnce);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for save Nps feedback campaign.
        /// Expectation: AddNpsCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignForMatureUsageTypeTest()
        {
            //Arrange
            var usageType = string.Empty;
            var request = new CampaignData
            {
                FeedbackCampaignId = 1,
                CompanyId = 748,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019, 09, 18),
                UserId = 1,
                UsageType = NpsUsageType.Mature
            };
            request.SurveyDrivers.AddRange(NpsIntermediateUsageTypeDrivers);
            _mockNpsCampaignRepository.Setup(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>())).Callback((NpsFeedbackCampaign npsFeedbackCampaign) => { npsFeedbackCampaign.UsageType = usageType; }).Returns(290);
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(new DateTime(2017, 09, 18));
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>())).Verifiable();

            //Act
            _target.AddNpsCampaign(request);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()), Times.AtLeastOnce);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.AddFeedbackCampaignDrivers(It.IsAny<ICollection<NpsFeedbackCampaignDriver>>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for save Nps feedback campaign when nps triggered manually with usage type.
        /// Expectation: AddNpsCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignWhenTriggeredManuallyWithUsageTypeTest()
        {
            //Arrange
            var request = new CampaignData
            {
                FeedbackCampaignId = 1,
                CompanyId = 748,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019, 09, 18),
                UserId = 1,
                UsageType = NpsUsageType.First
            };
            _mockNpsCampaignRepository.Setup(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()));
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(new DateTime(2019, 06, 18));

            //Act
            _target.AddNpsCampaign(request);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for save Nps feedback campaign when nps triggered manually without usage type.
        /// Expectation: AddNpsCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignWhenTriggeredManuallyWithoutUsageTypeTest()
        {
            //Arrange
            var request = new CampaignData
            {
                FeedbackCampaignId = 1,
                CompanyId = 748,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2022, 12, 01),
                UserId = 1
            };
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(new DateTime(2019, 06, 18));
            _mockNpsCampaignRepository.Setup(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()));

            //Act
            _target.AddNpsCampaign(request);

            //Assert
            _mockNpsCampaignRepository.Verify(x => x.AddCampaign(It.IsAny<NpsFeedbackCampaign>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test create jira issue method with mature type drivers.
        /// Expectation: Creates jira issue
        /// </summary>
        [TestMethod]
        public void CreateJiraIssueWithMatureTypeDriversTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(UserDetails);
            _mockJiraManager.Setup(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>())).Returns(true).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.CreateJiraIssue(NpsCampaignDetails);

            //Assert
            _mockJiraManager.Verify(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>()), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the nps campaigns.
        /// </summary>
        /// <value>
        /// The nps campaigns.
        /// </value>
        private static ICollection<CampaignData> NpsCampaigns => new List<CampaignData>
        {
            new CampaignData
            {
                CompanyId = 748,
                Url = "https://www.legalintelligence.com/search?q=Ebben%2C%20E.%20W.%20J.%20&sort=RELEVANCE_DESC",
                Score = 6,
                Comment  = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019,09,18),
                UserId = 1
            },
            new CampaignData
            {
                Url = "https://www.legalintelligence.com/search?q=JB%202001%2F52&sort=RELEVANCE_DESC",
                Score = 10,
                Comment  = "This is test comment",
                AllowContactToUser = true,
                ContactInfo = "this is test info.",
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019,09,12),
                UserId = 2
            },
            new CampaignData
            {
                CompanyId = 742,
                Url = "https://www.legalintelligence.com/search?q=%20oneerlijke%20handelspraktijken%20landbouw-%20en%20voedselvoorzieningsketen&sort=RELEVANCE_DESC",
                Score = 9,
                Country = "nl",
                Language = "nl-NL",
                AddedDate = new DateTime(2019,09,11),
                UserId = 3
            }
        };

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        private static AppUserDTO UserDetails => new AppUserDTO
        {
            FullName = "Test User",
            Email = "TestUser@li.comx",
            CompanyName = "P-company"
        };

        /// <summary>
        /// Gets the NPS feedback campaign driver metadata.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign driver metadata.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDriverMetadata> NpsFeedbackCampaignDriverMetadata => new List<NpsFeedbackCampaignDriverMetadata>
        {
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "ACTIVATION"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "ACTIVATION_OTHERS",
                Remarks = "This is test"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "HELP_OTHERS",
                Remarks = "This is test"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "HELP"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "PRODUCT_EXPERIENCE_DESIGN"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "PRODUCT_EXPERIENCE"
            }
        };

        /// <summary>
        /// NPSs the campaigns details.
        /// </summary>
        /// <returns>
        /// Returns the details of campaigns
        /// </returns>
        private static ICollection<CampaignData> NpsCampaignsDetails
        {
            get
            {
                var details = new List<CampaignData>();
                var campaignData = new CampaignData
                {
                    CompanyId = 742,
                    Url = "https://www.legalintelligence.com/search?q=%20oneerlijke%20handelspraktijken%20landbouw-%20en%20voedselvoorzieningsketen&sort=RELEVANCE_DESC",
                    Score = 9,
                    Country = "nl",
                    Language = "nl-NL",
                    AddedDate = new DateTime(2019, 09, 11),
                    UserId = 3,
                    UsageType = NpsUsageType.First
                };
                campaignData.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverMetadata);
                details.Add(campaignData);
                var data = new CampaignData
                {
                    CompanyId = 742,
                    Url = "https://www.legalintelligence.com/search?q=%20oneerlijke%20handelspraktijken%20landbouw-%20en%20voedselvoorzieningsketen&sort=RELEVANCE_DESC",
                    Score = 9,
                    Country = "nl",
                    Language = "nl-NL",
                    AddedDate = new DateTime(2019, 09, 11),
                    UserId = 3,
                    UsageType = NpsUsageType.First
                };
                data.SurveyDrivers.AddRange(new List<NpsFeedbackCampaignDriverMetadata> { new NpsFeedbackCampaignDriverMetadata { Code = "ACTIVATION" } });
                details.Add(data);
                return details;
            }
        }

        /// <summary>
        /// Gets the NPS intermediate usage type drivers.
        /// </summary>
        /// <value>
        /// The NPS intermediate usage type drivers.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDriverMetadata> NpsIntermediateUsageTypeDrivers => new List<NpsFeedbackCampaignDriverMetadata>
        {
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "PRODUCT"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "DETRACTOR_PRODUCT_EXPRESSIVE"

            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "CONTENT"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "SUPPORT"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "DETRACTOR_SUPPORT_GUIDANCE"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "OVERALL_EXPERIENCE"
            },
            new NpsFeedbackCampaignDriverMetadata
            {
                Code = "DETRACTOR_OVERALL_EXPERIENCE_EFFICIENCY"
            }
        };

        /// <summary>
        /// NPSs the campaign details.
        /// </summary>
        /// <returns>
        /// Returns the details of campaign
        /// </returns>
        private static ICollection<CampaignData> NpsCampaignDetails
        {
            get
            {
                var details = new List<CampaignData>();
                var campaignData = new CampaignData
                {
                    CompanyId = 742,
                    Url = "https://www.legalintelligence.com/search?q=%20oneerlijke%20handelspraktijken%20landbouw-%20en%20voedselvoorzieningsketen&sort=RELEVANCE_DESC",
                    Score = 9,
                    Country = "nl",
                    Language = "nl-NL",
                    AddedDate = new DateTime(2019, 09, 11),
                    UserId = 3
                };
                campaignData.SurveyDrivers.AddRange(NpsIntermediateUsageTypeDrivers);
                details.Add(campaignData);
                return details;
            }
        }

        #endregion
    }
}
