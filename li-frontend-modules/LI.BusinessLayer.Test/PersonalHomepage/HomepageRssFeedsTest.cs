using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using RssToolkit.Rss;
using System;
using System.Collections.Generic;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Class for Home page RSS feed test
    /// </summary>
    [TestClass]
    public class HomepageRssFeedsTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target of IHomepageRssFeeds
        /// </summary>
        private IHomepageRssFeedsManager _target;

        /// <summary>
        /// The mock homepage rss feed repository
        /// </summary>
        private Mock<IHomepageRssFeedRepository> _mockHomepagerssFeedRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock log
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock RSS feed downloader
        /// </summary>
        private Mock<IRssFeedDownloader> _mockRssFeedDownloader;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepagerssFeedRepository = new Mock<IHomepageRssFeedRepository>();
            _mockHomepagerssFeedRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockRssFeedDownloader = new Mock<IRssFeedDownloader>();
            _mockLog = new Mock<ILogger>();
            _target = new HomepageRssFeedsManager(SubSiteCode.LegalIntelligence, _mockHomepagerssFeedRepository.Object, _mockSubSiteInformation.Object, _mockLog.Object, _mockRssFeedDownloader.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: User clicks on delete button for rss feed delete in personal home page.
        /// Expectation: Rss feed must be deleted
        /// </summary>
        [TestMethod]
        public void DeleteRssFeedTest()
        {
            // Arrange
            var expectedStatus = ResponseStatus.Success;
            var homepageRssFeedDelete = new HomepageRssFeedDeleteRequest { HomepageRssFeedId = 1, UserId = 1, CompanyId = 1, Department = "New", FunctionArea = "AA" };
            _mockHomepagerssFeedRepository.Setup(x => x.DeleteRssFeedById(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.Delete(homepageRssFeedDelete);

            //Assert
            Assert.AreEqual(actual, expectedStatus, "Status are equal");
        }

        /// <summary>
        /// Scenario: When personal home page load
        /// Expectation: Result should not be null and return list of all rss feed should be loaded
        /// </summary>
        [TestMethod]
        public void GetRssFeedTest()
        {
            //Arrange
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeed(It.IsAny<int>())).Returns(HomepageRssList);
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);

            //Act
            var actual = _target.GetRssFeed(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count());
            Assert.AreEqual(ResponseStatus.Success, actual.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.Success, actual.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: When personal home page load
        /// Expectation: Result should not be null and return disabled message for unavailable rss feeds
        /// </summary>
        [TestMethod]
        public void GetRssFeedDisabledTest()
        {
            //Arrange
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeed(It.IsAny<int>())).Returns(HomepageRssFeedList);

            //Act
            var actual = _target.GetRssFeed(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count());
            Assert.AreEqual(ResponseStatus.RssFeedUnavailable, actual.ElementAt(0).Status);
        }

        /// <summary>
        /// Scenario: When personal home page load
        /// Expectation: Result should not be null and return exception if any error occur while loading
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetRssFeedExceptionTest()
        {
            //Arrange
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeed(It.IsAny<int>())).Returns(HomepageRssList);
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Throws(new Exception());

            //Act
            var actual = _target.GetRssFeed(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count());
            Assert.AreEqual(ResponseStatus.InError, actual.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.InError, actual.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: When personal home page load
        /// Expectation: Result should not be null and return disabled message for unavailable rss feeds
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetRssFeedUnavailableTest()
        {
            //Arrange
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeed(It.IsAny<int>())).Returns(HomepageRssList);
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Throws(new Exception());
            _mockHomepagerssFeedRepository.Setup(x => x.GetFailureCount(It.IsAny<int>())).Returns(3);

            //Act
            var actual = _target.GetRssFeed(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count());
            Assert.AreEqual(ResponseStatus.RssFeedUnavailable, actual.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.RssFeedUnavailable, actual.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: When user enter URL to add new Rss feed
        /// Expectation: Result should not be null and return success after saving
        /// </summary>
        [TestMethod]
        public void SaveRssFeedTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedRequest { CompanyId = 1, Department = "New", FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", FunctionArea = "AA", MaxFeed = 5, UserId = 1, Id = 0 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepagerssFeedRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HomepageRssFeed>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user enter URL to add new Rss feed and the same URL already exist
        /// Expectation: Result should not be null and return RSS feed URL already exist
        /// </summary>
        [TestMethod]
        public void SaveRssFeedIsUrlExistTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedRequest { CompanyId = 1, Department = "New", FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", FunctionArea = "AA", MaxFeed = 5, UserId = 1, Id = 0 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.RssFeedUrlAlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: When user enter URL to add new Rss feed and maximum limit of RSS already reached
        /// Expectation: Result sholud not be null and return RSS feed Maximum limit reached
        /// </summary>
        [TestMethod]
        public void SaveRssFeedReachMaxLimitTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedRequest { CompanyId = 1, Department = "New", FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", FunctionArea = "AA", MaxFeed = 5, UserId = 1, Id = 0 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(10);

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.RssMaximumLimitReached, actual);
        }

        /// <summary>
        /// Scenario: When loading Rss feeds document and exception occur
        /// Expectation: Result should not be null and return Error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SaveRssFeedDocumentExceptionTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedRequest { CompanyId = 1, Department = "New", FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", FunctionArea = "AA", MaxFeed = 5, UserId = 1, Id = 0 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Throws(new Exception());

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InError, actual);
        }

        /// <summary>
        /// Scenario: When user want to edit the RSS feed
        /// Expectation: Result should not be null and returns success after saving/updating
        /// </summary>
        [TestMethod]
        public void EditRssFeedTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedRequest { CompanyId = 1, Department = "New", FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", FunctionArea = "AA", MaxFeed = 15, UserId = 1, Id = 289 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepagerssFeedRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HomepageRssFeed>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user wants to edit RSS feed and want to update already exist FeedUrl
        /// Expectation: Result should not be null and returns RSS feed URL already exist
        /// </summary>
        [TestMethod]
        public void EditRssFeedIsUrlExistTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedRequest { CompanyId = 1, Department = "New", FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", FunctionArea = "AA", MaxFeed = 5, UserId = 1, Id = 289 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.RssFeedUrlAlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: When user wants to edit RSS feed 
        /// Expectation: Result should not be null and user get detail of RSS feed w.r.t userId and rssId passed
        /// </summary>
        [TestMethod]
        public void GetRssFeedDetailTest()
        {
            //Arrange
            const int userId = 114754;
            const int rssFeedId = 138;
            var rssFeedDetail = new HomepageRssFeedDTO { FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", MaxFeed = 5, Name = "Test" };
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeedDetail(It.IsAny<int>(), It.IsAny<int>())).Returns(rssFeedDetail);
            
            //Act
            var actual = _target.GetRssFeedDetail(userId, rssFeedId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(rssFeedDetail.FeedUrl, actual.FeedUrl);
            Assert.AreEqual(rssFeedDetail.MaxFeed, actual.MaxFeeds);
            Assert.AreEqual(rssFeedDetail.Name, actual.Name);
        }

        /// <summary>
        /// Scenario: When user wants to edit RSS feed and no rssId or userId is given 
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetRssFeedDetailNullTest()
        {
            //Act
            var actual = _target.GetRssFeedDetail(0, 0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetRssFeed" method when custom name is there in DB.
        /// Expectation: Returns name.
        /// </summary>
        [TestMethod]
        public void GetRssFeedWithNameTest()
        {
            //Arrange
            const string name = "24*7 TechSupport";
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeed(It.IsAny<int>())).Returns(HomepageRssFeeds);
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.UpdateRssLastCheckOnDate(It.IsAny<int>()));

            //Act
            var actual = _target.GetRssFeed(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count());
            Assert.AreEqual(ResponseStatus.Success, actual.ElementAt(0).Status);
            Assert.AreEqual(name, actual.ElementAt(0).Title);
        }

        /// <summary>
        /// Scenario: Test "GetRssFeed" method when custom name is there in DB.
        /// Expectation: Returns title.
        /// </summary>
        [TestMethod]
        public void GetRssFeedWithoutNameTest()
        {
            //Arrange
            const string title = "C-Sharpcorner Latest Content";
            _mockHomepagerssFeedRepository.Setup(x => x.GetRssFeed(It.IsAny<int>())).Returns(HomepageRssTitle);
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepagerssFeedRepository.Setup(x => x.UpdateRssLastCheckOnDate(It.IsAny<int>()));

            //Act
            var actual = _target.GetRssFeed(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count());
            Assert.AreEqual(ResponseStatus.Success, actual.ElementAt(0).Status);
            Assert.AreEqual(title, actual.ElementAt(0).Title);
        }

        #endregion region

        #region Test Data

        /// <summary>
        /// Gets the homepage RSS list.
        /// </summary>
        /// <value>
        /// The homepage RSS list.
        /// </value>
        private static List<HomepageRssFeedDTO> HomepageRssList
        {
            get
            {
                return new List<HomepageRssFeedDTO>
                {
                    new HomepageRssFeedDTO {Id = 1, UserId = 1, FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", LastCheckOn = DateTime.Now.AddDays(-1), MaxFeed = 2, IsEnabled = true},
                    new HomepageRssFeedDTO {Id = 2, UserId = 1, FeedUrl = "feed://www.abc1.com/rss/latestcontentall.aspx", MaxFeed = 2, IsEnabled = true}
                };
            }
        }

        /// <summary>
        /// Gets the homepage RSS feed list.
        /// </summary>
        /// <value>
        /// The homepage RSS feed list.
        /// </value>
        private static List<HomepageRssFeedDTO> HomepageRssFeedList
        {
            get
            {
                return new List<HomepageRssFeedDTO>
                {
                    new HomepageRssFeedDTO {Id = 1, UserId = 1, FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", LastCheckOn = DateTime.Now.AddDays(-1), MaxFeed = 2},
                };
            }
        }

        /// <summary>
        /// Gets the homepage RSS.
        /// </summary>
        /// <value>
        /// The homepage RSS.
        /// </value>
        private static List<HomepageRssFeedDTO> HomepageRssFeeds => new List<HomepageRssFeedDTO>
        {
            new HomepageRssFeedDTO {Id = 3, UserId = 1, FeedUrl = "feed://www.tech247support.com/rss/latestcontentall.aspx", LastCheckOn = DateTime.Now.AddDays(-2), MaxFeed = 2,Name = "24*7 TechSupport", IsEnabled = true}
        };

        /// <summary>
        /// Gets the homepage RSS title.
        /// </summary>
        /// <value>
        /// The homepage RSS title.
        /// </value>
        private static List<HomepageRssFeedDTO> HomepageRssTitle => new List<HomepageRssFeedDTO>
        {
            new HomepageRssFeedDTO {Id = 1, UserId = 1, FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", LastCheckOn = DateTime.Now.AddDays(-1), MaxFeed = 2, Name = null, IsEnabled = true}
        };

        /// <summary>
        /// Gets the RSS document.
        /// </summary>
        /// <value>
        /// The RSS document.
        /// </value>
        private static RssDocument RssDocument
        {
            get
            {
                return new RssDocument
                {
                    Version = "2.0",
                    Channel = new RssChannel
                    {
                        Title = "C-Sharpcorner Latest Content",
                        Description = "Watch latest content from C# Corner",
                        Link = "",
                        PubDate = DateTime.Now.ToShortDateString(),
                        Items = new List<RssItem>
                        {
                            new RssItem {Description = "PowerShell To Replace The Old Content Type With New One", Title = "PowerShell To Replace The Old Content Type With New One", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc1.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "WebPart Creation Using SharePoint Framework", Title = "WebPart Creation Using SharePoint Framework", PubDate = DateTime.Now.AddDays(-1).ToShortDateString(), Link = "http://www.abc2.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Concept Of Factories In Object Oriented Programming", Title = "Concept Of Factories In Object Oriented Programming", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc3.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Web Services Using Query String Parameter ", Title = "Web Services Using Query String Parameter ", PubDate = DateTime.Now.AddDays(1).ToShortDateString(), Link = "http://www.abc4.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Apple Announces Machine Learning API - Core ML", Title = ">Apple Announces Machine Learning API - Core ML", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc5.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Look At NuGet Packages In VS 2017", Title = "Look At NuGet Packages In VS 2017", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc6.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"}
                        }
                    }
                };
            }
        }

        #endregion
    }
}